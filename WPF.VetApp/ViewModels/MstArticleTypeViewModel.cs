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
    public class MstArticleTypeViewModel: ViewModelBase
    {
		public int formId;
		public bool proceed;
		public UserRights userRights;
		private string currentUser;
		private string currentBranch;
		private string textfilter;
		private MstArticleTypeRepository articleTypeRepository;
		private SysCurrentRepository sysCurrentRepository;
		private ICommand selectionChangedCommand;
		private ICommand editCommand;
		private ICommand addCommand;
		private ICommand deleteCommand;
		AuditTrail auditTrail;
		public MstArticleTypeModel ArticleTypeModel { get; set; }
		public MstArticleTypeViewModel()
		{
			userRights = new UserRights();
			formId = userRights.GetFormId("MstArticleTypeListView");
			articleTypeRepository = new MstArticleTypeRepository();
			sysCurrentRepository = new SysCurrentRepository();
			ArticleTypeModel = new MstArticleTypeModel();
			YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
			GetArticleTypeList(TextFilter);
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
				GetArticleTypeList(TextFilter);
			}
		}
		public ICommand SelectionChangedCommand
		{
			get
			{
				if (selectionChangedCommand == null)
					selectionChangedCommand = new RelayCommand(param => GetSelectedArticleType((int)param), null);

				return selectionChangedCommand;
			}
		}
		public ICommand EditCommand
		{
			get
			{
				if (editCommand == null)
					editCommand = new RelayCommand(param => ViewSelectedArticleType((int)param), null);

				return editCommand;
			}
		}
		public ICommand DeleteCommand
		{
			get
			{
				if (deleteCommand == null)
					deleteCommand = new RelayCommand(param => DeleteSelectedArticleType((int)param), null);

				return deleteCommand;
			}
		}
		public ICommand AddCommand
		{
			get
			{
				if (addCommand == null)
					addCommand = new RelayCommand(param => ViewAddArticleType(), null);

				return addCommand;
			}
		}
		public void GetArticleTypeList(string filter)
		{
			ArticleTypeModel.ArticleTypes = new ObservableCollection<MstArticleTypeModel>();
			if (filter != null)
			{
				articleTypeRepository.GetAllFilter(filter).ForEach(data => ArticleTypeModel.ArticleTypes.Add(new MstArticleTypeModel()
				{
					Id = data.Id,
					ArticleType = data.ArticleType,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
					CreatedDateTime = data.CreatedDateTime,
					UpdatedById = data.UpdatedById,
					UpdatedDateTime = data.UpdatedDateTime
				}));
			}
			else
			{
				articleTypeRepository.GetAll().ForEach(data => ArticleTypeModel.ArticleTypes.Add(new MstArticleTypeModel()
				{
					Id = data.Id,
					ArticleType = data.ArticleType,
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
		public void GetSelectedArticleType(int id)
		{
			var selected = articleTypeRepository.Get(id);
			ArticleTypeModel.SelectedArticleType = new MstArticleTypeModel();
			ArticleTypeModel.SelectedArticleType.Id = selected.Id;
			ArticleTypeModel.SelectedArticleType.ArticleType = selected.ArticleType;
			ArticleTypeModel.SelectedArticleType.IsLocked = selected.IsLocked;
			ArticleTypeModel.SelectedArticleType.CreatedById = selected.CreatedById;
			ArticleTypeModel.SelectedArticleType.CreatedByUsername = selected.CreatedByUsername;
			ArticleTypeModel.SelectedArticleType.CreatedDateTime = selected.CreatedDateTime;
			ArticleTypeModel.SelectedArticleType.UpdatedById = selected.UpdatedById;
			ArticleTypeModel.SelectedArticleType.UpdatedByUsername = selected.UpdatedByUsername;
			ArticleTypeModel.SelectedArticleType.UpdatedDateTime = selected.UpdatedDateTime;
		}
		private void ViewSelectedArticleType(int id)
		{
			proceed = userRights.CanEdit(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstArticleTypeDetailView mstArticleTypeDetailView = new MstArticleTypeDetailView(id);
				mstArticleTypeDetailView.Closed += (ss, ee) =>
				{
					GetArticleTypeList(TextFilter);
					ArticleTypeModel.SelectedArticleType = null;
				};
				mstArticleTypeDetailView.ShowDialog();
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void DeleteSelectedArticleType(int id)
		{
			proceed = userRights.CanDelete(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				if (YesNoDialog("Delete record?", "Delete"))
				{
					if (ArticleTypeModel.SelectedArticleType.IsLocked == false)
					{
						articleTypeRepository.DeleteRecord(id);
						GetArticleTypeList(TextFilter);

						string oldRecord = auditTrail.GetObjectString(ArticleTypeModel.SelectedArticleType);
						SysAuditTrailModel auditEntity = new SysAuditTrailModel
						{
							UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
							Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
							AuditDateTime = DateTime.Now,
							TableInformation = "MstArticleType",
							FormInformation = "MstArticleTypeListView",
							ActionInformation = "Delete Article Type",
							PreviousRecordInformation = oldRecord,
							NewRecordInformation = "NA",
						};
						auditTrail.AddRecord(auditEntity);

						ArticleTypeModel.SelectedArticleType = null;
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
		private void ViewAddArticleType()
		{
			proceed = userRights.CanAdd(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstArticleTypeDetailView mstArticleTypeDetailView = new MstArticleTypeDetailView(0);
				mstArticleTypeDetailView.Closed += (ss, ee) =>
				{
					GetArticleTypeList(TextFilter);
					ArticleTypeModel.SelectedArticleType = null;
				};
				mstArticleTypeDetailView.ShowDialog();

				SysAuditTrailModel auditEntity = new SysAuditTrailModel
				{
					UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
					AuditDateTime = DateTime.Now,
					TableInformation = "MstArticleType",
					FormInformation = "MstArticleTypeListView",
					ActionInformation = "Add Article Type",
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
