using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WPF.VetApp.Business;
using WPF.VetApp.DataAccess;
using WPF.VetApp.Models;
using WPF.VetApp.Views;

namespace WPF.VetApp.ViewModels
{
    public class MstArticleCategoryViewModel: ViewModelBase
    {
		public int formId;
		public bool proceed;
		public UserRights userRights;
		private string currentUser;
		private string currentBranch;
		private string textfilter;
		private MstArticleCategoryRepository categoryRepository;
		private SysCurrentRepository sysCurrentRepository;
		private ICommand selectionChangedCommand;
		private ICommand editCommand;
		private ICommand addCommand;
		private ICommand deleteCommand;
		AuditTrail auditTrail;
		public MstArticleCategoryModel CategoryModel { get; set; }
		public MstArticleCategoryViewModel()
		{
			userRights = new UserRights();
			formId = userRights.GetFormId("MstArticleCategoryListView");
			categoryRepository = new MstArticleCategoryRepository();
			sysCurrentRepository = new SysCurrentRepository();
			CategoryModel = new MstArticleCategoryModel();
			YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
			GetCategoryList(TextFilter);
			SetCurrent();
			auditTrail = new AuditTrail();
		}
		public string CurrentUser
		{
			get
			{
				return currentUser;
			}
			set
			{
				currentUser = value;
				OnPropertyChanged("CurrentUser");
			}
		}
		public string CurrentBranch
		{
			get
			{
				return currentBranch;
			}
			set
			{
				currentBranch = value;
				OnPropertyChanged("CurrentBranch");
			}
		}
		public string TextFilter
		{
			get
			{
				return textfilter;
			}
			set
			{
				textfilter = value;
				OnPropertyChanged("TextFilter");
				GetCategoryList(TextFilter);
			}
		}
		public ICommand SelectionChangedCommand
		{
			get
			{
				if (selectionChangedCommand == null)
					selectionChangedCommand = new RelayCommand(param => GetSelectedCategory((int)param), null);

				return selectionChangedCommand;
			}
		}
		public ICommand EditCommand
		{
			get
			{
				if (editCommand == null)
					editCommand = new RelayCommand(param => ViewSelectedCategory((int)param), null);

				return editCommand;
			}
		}
		public ICommand DeleteCommand
		{
			get
			{
				if (deleteCommand == null)
					deleteCommand = new RelayCommand(param => DeleteSelectedCategory((int)param), null);

				return deleteCommand;
			}
		}
		public ICommand AddCommand
		{
			get
			{
				if (addCommand == null)
					addCommand = new RelayCommand(param => ViewAddCategory(), null);

				return addCommand;
			}
		}
		public void GetCategoryList(string filter)
		{
			CategoryModel.Categories = new ObservableCollection<MstArticleCategoryModel>();
			if (filter != null)
			{
				categoryRepository.GetAllFilter(filter).ForEach(data => CategoryModel.Categories.Add(new MstArticleCategoryModel()
				{
					Id = data.Id,
					Category = data.Category,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
					CreatedDateTime = data.CreatedDateTime,
					UpdatedById = data.UpdatedById,
					UpdatedDateTime = data.UpdatedDateTime
				}));
			}
			else
			{
				categoryRepository.GetAll().ForEach(data => CategoryModel.Categories.Add(new MstArticleCategoryModel()
				{
					Id = data.Id,
					Category = data.Category,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
					CreatedDateTime = data.CreatedDateTime,
					UpdatedById = data.UpdatedById,
					UpdatedDateTime = data.UpdatedDateTime
				}));
			}
		}
		public void SetCurrent()
		{
			CurrentUser = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
			CurrentBranch = sysCurrentRepository.GetCurrentSettings().CurrentBranchName;
		}
		public void GetSelectedCategory(int id)
		{
			var selected = categoryRepository.Get(id);
			CategoryModel.SelectedCategory = new MstArticleCategoryModel();
			CategoryModel.SelectedCategory.Id = selected.Id;
			CategoryModel.SelectedCategory.Category = selected.Category;
			CategoryModel.SelectedCategory.IsLocked = selected.IsLocked;
			CategoryModel.SelectedCategory.CreatedById = selected.CreatedById;
			CategoryModel.SelectedCategory.CreatedByUsername = selected.CreatedByUsername;
			CategoryModel.SelectedCategory.CreatedDateTime = selected.CreatedDateTime;
			CategoryModel.SelectedCategory.UpdatedById = selected.UpdatedById;
			CategoryModel.SelectedCategory.UpdatedByUsername = selected.UpdatedByUsername;
			CategoryModel.SelectedCategory.UpdatedDateTime = selected.UpdatedDateTime;
		}
		private void ViewSelectedCategory(int id)
		{
			proceed = userRights.CanEdit(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstArticleCategoryDetailView mstArticleCategoryDetailView = new MstArticleCategoryDetailView(id);
				mstArticleCategoryDetailView.Closed += (ss, ee) =>
				{
					GetCategoryList(TextFilter);
					CategoryModel.SelectedCategory = null;
				};
				mstArticleCategoryDetailView.ShowDialog();
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void DeleteSelectedCategory(int id)
		{
			proceed = userRights.CanDelete(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				if (YesNoDialog("Delete record?", "Delete"))
				{
					if (CategoryModel.SelectedCategory.IsLocked == false)
					{
						categoryRepository.DeleteRecord(id);
						GetCategoryList(TextFilter);

						string oldRecord = auditTrail.GetObjectString(CategoryModel.SelectedCategory);
						SysAuditTrailModel auditEntity = new SysAuditTrailModel
						{
							UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
							Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
							AuditDateTime = DateTime.Now,
							TableInformation = "MstArticleCategory",
							FormInformation = "MstArticleCategoryListView",
							ActionInformation = "Delete Category",
							PreviousRecordInformation = oldRecord,
							NewRecordInformation = "NA",
						};
						auditTrail.AddRecord(auditEntity);

						CategoryModel.SelectedCategory = null;
					}
					else
					{
						MessageBox.Show("Cannot proceed! Please unlock first before deleting.", "Delete", MessageBoxButton.OK, MessageBoxImage.Error);
					}
				}
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void ViewAddCategory()
		{
			proceed = userRights.CanAdd(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstArticleCategoryDetailView mstArticleCategoryDetailView = new MstArticleCategoryDetailView(0);
				mstArticleCategoryDetailView.Closed += (ss, ee) =>
				{
					GetCategoryList(TextFilter);
					CategoryModel.SelectedCategory = null;
				};
				mstArticleCategoryDetailView.ShowDialog();

				SysAuditTrailModel auditEntity = new SysAuditTrailModel
				{
					UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
					AuditDateTime = DateTime.Now,
					TableInformation = "MstArticleCategory",
					FormInformation = "MstArticleCategoryListView",
					ActionInformation = "Add Category",
					PreviousRecordInformation = "NA",
					NewRecordInformation = "NA",
				};
				auditTrail.AddRecord(auditEntity);
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
	}
}
