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
    public class MstAccountCategoryViewModel: ViewModelBase
    {
		public int formId;
		public bool proceed;
		public UserRights userRights;
		private string currentUser;
		private string currentBranch;
		private string textfilter;
		private MstAccountCategoryRepository accountCategoryRepository;
		private SysCurrentRepository sysCurrentRepository;
		private ICommand selectionChangedCommand;
		private ICommand editCommand;
		private ICommand addCommand;
		private ICommand deleteCommand;
		AuditTrail auditTrail;
		public MstAccountCategoryModel AccountCategoryModel { get; set; }
		public MstAccountCategoryViewModel()
		{
			userRights = new UserRights();
			formId = userRights.GetFormId("MstAccountCategoryListView");
			accountCategoryRepository = new MstAccountCategoryRepository();
			sysCurrentRepository = new SysCurrentRepository();
			AccountCategoryModel = new MstAccountCategoryModel();
			YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
			GetAccountCategoryList(TextFilter);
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
				GetAccountCategoryList(TextFilter);
			}
		}
		public ICommand SelectionChangedCommand
		{
			get
			{
				if (selectionChangedCommand == null)
					selectionChangedCommand = new RelayCommand(param => GetSelectedAccountCategory((int)param), null);

				return selectionChangedCommand;
			}
		}
		public ICommand EditCommand
		{
			get
			{
				if (editCommand == null)
					editCommand = new RelayCommand(param => ViewSelectedAccountCategory((int)param), null);

				return editCommand;
			}
		}
		public ICommand DeleteCommand
		{
			get
			{
				if (deleteCommand == null)
					deleteCommand = new RelayCommand(param => DeleteSelectedAccountCategory((int)param), null);

				return deleteCommand;
			}
		}
		public ICommand AddCommand
		{
			get
			{
				if (addCommand == null)
					addCommand = new RelayCommand(param => ViewAddAccountCategory(), null);

				return addCommand;
			}
		}
		public void GetAccountCategoryList(string filter)
		{
			AccountCategoryModel.AccountCategories = new ObservableCollection<MstAccountCategoryModel>();
			if (filter != null)
			{
				accountCategoryRepository.GetAllFilter(filter).ForEach(data => AccountCategoryModel.AccountCategories.Add(new MstAccountCategoryModel()
				{
					Id = data.Id,
					AccountCategoryCode = data.AccountCategoryCode,
					AccountCategory = data.AccountCategory,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
					CreatedDateTime = data.CreatedDateTime,
					UpdatedById = data.UpdatedById,
					UpdatedDateTime = data.UpdatedDateTime
				}));
			}
			else
			{
				accountCategoryRepository.GetAll().ForEach(data => AccountCategoryModel.AccountCategories.Add(new MstAccountCategoryModel()
				{
					Id = data.Id,
					AccountCategoryCode = data.AccountCategoryCode,
					AccountCategory = data.AccountCategory,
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
		public void GetSelectedAccountCategory(int id)
		{
			var selected = accountCategoryRepository.Get(id);
			AccountCategoryModel.SelectedAccountCategory = new MstAccountCategoryModel();
			AccountCategoryModel.SelectedAccountCategory.Id = selected.Id;
			AccountCategoryModel.SelectedAccountCategory.AccountCategoryCode = selected.AccountCategoryCode;
			AccountCategoryModel.SelectedAccountCategory.AccountCategory = selected.AccountCategory;
			AccountCategoryModel.SelectedAccountCategory.IsLocked = selected.IsLocked;
			AccountCategoryModel.SelectedAccountCategory.CreatedById = selected.CreatedById;
			AccountCategoryModel.SelectedAccountCategory.CreatedByUsername = selected.CreatedByUsername;
			AccountCategoryModel.SelectedAccountCategory.CreatedDateTime = selected.CreatedDateTime;
			AccountCategoryModel.SelectedAccountCategory.UpdatedById = selected.UpdatedById;
			AccountCategoryModel.SelectedAccountCategory.UpdatedByUsername = selected.UpdatedByUsername;
			AccountCategoryModel.SelectedAccountCategory.UpdatedDateTime = selected.UpdatedDateTime;
		}
		private void ViewSelectedAccountCategory(int id)
		{
			proceed = userRights.CanEdit(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstAccountCategoryDetailView mstAccountCategoryDetailView = new MstAccountCategoryDetailView(id);
				mstAccountCategoryDetailView.Closed += (ss, ee) =>
				{
					GetAccountCategoryList(TextFilter);
					AccountCategoryModel.SelectedAccountCategory = null;
				};
				mstAccountCategoryDetailView.ShowDialog();
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void DeleteSelectedAccountCategory(int id)
		{
			proceed = userRights.CanDelete(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				if (YesNoDialog("Delete record?", "Delete"))
				{
					if (AccountCategoryModel.SelectedAccountCategory.IsLocked == false)
					{
						accountCategoryRepository.DeleteRecord(id);
						GetAccountCategoryList(TextFilter);

						string oldRecord = auditTrail.GetObjectString(AccountCategoryModel.SelectedAccountCategory);
						SysAuditTrailModel auditEntity = new SysAuditTrailModel
						{
							UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
							Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
							AuditDateTime = DateTime.Now,
							TableInformation = "MstAccountCategory",
							FormInformation = "MstAccountCategoryListView",
							ActionInformation = "Delete Account Category",
							PreviousRecordInformation = oldRecord,
							NewRecordInformation = "NA",
						};
						auditTrail.AddRecord(auditEntity);

						AccountCategoryModel.SelectedAccountCategory = null;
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
		private void ViewAddAccountCategory()
		{
			proceed = userRights.CanAdd(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstAccountCategoryDetailView mstAccountCategoryDetailView = new MstAccountCategoryDetailView(0);
				mstAccountCategoryDetailView.Closed += (ss, ee) =>
				{
					GetAccountCategoryList(TextFilter);
					AccountCategoryModel.SelectedAccountCategory = null;
				};
				mstAccountCategoryDetailView.ShowDialog();

				SysAuditTrailModel auditEntity = new SysAuditTrailModel
				{
					UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
					AuditDateTime = DateTime.Now,
					TableInformation = "MstAccountCategory",
					FormInformation = "MstAccountCategoryListView",
					ActionInformation = "Add Account Category",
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
