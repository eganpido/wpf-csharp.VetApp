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
    public class MstAccountTypeViewModel : ViewModelBase
    {
		public int formId;
		public bool proceed;
		public UserRights userRights;
		private string currentUser;
		private string currentBranch;
		private string textfilter;
		private MstAccountTypeRepository accountTypeRepository;
		private SysCurrentRepository sysCurrentRepository;
		private ICommand selectionChangedCommand;
		private ICommand editCommand;
		private ICommand addCommand;
		private ICommand deleteCommand;
		AuditTrail auditTrail;
		public MstAccountTypeModel AccountTypeModel { get; set; }
		public MstAccountTypeViewModel()
		{
			userRights = new UserRights();
			formId = userRights.GetFormId("MstAccountTypeListView");
			accountTypeRepository = new MstAccountTypeRepository();
			sysCurrentRepository = new SysCurrentRepository();
			AccountTypeModel = new MstAccountTypeModel();
			YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
			GetAccountTypeList(TextFilter);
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
				GetAccountTypeList(TextFilter);
			}
		}
		public ICommand SelectionChangedCommand
		{
			get
			{
				if (selectionChangedCommand == null)
					selectionChangedCommand = new RelayCommand(param => GetSelectedAccountType((int)param), null);

				return selectionChangedCommand;
			}
		}
		public ICommand EditCommand
		{
			get
			{
				if (editCommand == null)
					editCommand = new RelayCommand(param => ViewSelectedAccountType((int)param), null);

				return editCommand;
			}
		}
		public ICommand DeleteCommand
		{
			get
			{
				if (deleteCommand == null)
					deleteCommand = new RelayCommand(param => DeleteSelectedAccountType((int)param), null);

				return deleteCommand;
			}
		}
		public ICommand AddCommand
		{
			get
			{
				if (addCommand == null)
					addCommand = new RelayCommand(param => ViewAddAccountType(), null);

				return addCommand;
			}
		}
		public void GetAccountTypeList(string filter)
		{
			AccountTypeModel.AccountTypes = new ObservableCollection<MstAccountTypeModel>();
			if (filter != null)
			{
				accountTypeRepository.GetAllFilter(filter).ForEach(data => AccountTypeModel.AccountTypes.Add(new MstAccountTypeModel()
				{
					Id = data.Id,
					AccountTypeCode = data.AccountTypeCode,
					AccountType = data.AccountType,
					AccountCategory = data.AccountCategory,
					AccountCategoryId = data.AccountCategoryId,
					SubCategoryDescription = data.SubCategoryDescription,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
					CreatedDateTime = data.CreatedDateTime,
					UpdatedById = data.UpdatedById,
					UpdatedDateTime = data.UpdatedDateTime
				}));
			}
			else
			{
				accountTypeRepository.GetAll().ForEach(data => AccountTypeModel.AccountTypes.Add(new MstAccountTypeModel()
				{
					Id = data.Id,
					AccountTypeCode = data.AccountTypeCode,
					AccountType = data.AccountType,
					AccountCategory = data.AccountCategory,
					AccountCategoryId = data.AccountCategoryId,
					SubCategoryDescription = data.SubCategoryDescription,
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
		public void GetSelectedAccountType(int id)
		{
			var selected = accountTypeRepository.Get(id);
			AccountTypeModel.SelectedAccountType = new MstAccountTypeModel();
			AccountTypeModel.SelectedAccountType.Id = selected.Id;
			AccountTypeModel.SelectedAccountType.AccountTypeCode = selected.AccountTypeCode;
			AccountTypeModel.SelectedAccountType.AccountType = selected.AccountType;
			AccountTypeModel.SelectedAccountType.AccountCategoryId = selected.AccountCategoryId;
			AccountTypeModel.SelectedAccountType.AccountCategory = selected.AccountCategory;
			AccountTypeModel.SelectedAccountType.SubCategoryDescription = selected.SubCategoryDescription;
			AccountTypeModel.SelectedAccountType.IsLocked = selected.IsLocked;
			AccountTypeModel.SelectedAccountType.CreatedById = selected.CreatedById;
			AccountTypeModel.SelectedAccountType.CreatedByUsername = selected.CreatedByUsername;
			AccountTypeModel.SelectedAccountType.CreatedDateTime = selected.CreatedDateTime;
			AccountTypeModel.SelectedAccountType.UpdatedById = selected.UpdatedById;
			AccountTypeModel.SelectedAccountType.UpdatedByUsername = selected.UpdatedByUsername;
			AccountTypeModel.SelectedAccountType.UpdatedDateTime = selected.UpdatedDateTime;
		}
		private void ViewSelectedAccountType(int id)
		{
			proceed = userRights.CanEdit(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstAccountTypeDetailView mstAccountTypeDetailView = new MstAccountTypeDetailView(id);
				mstAccountTypeDetailView.Closed += (ss, ee) =>
				{
					GetAccountTypeList(TextFilter);
					AccountTypeModel.SelectedAccountType = null;
				};
				mstAccountTypeDetailView.ShowDialog();
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void DeleteSelectedAccountType(int id)
		{
			proceed = userRights.CanDelete(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				if (YesNoDialog("Delete record?", "Delete"))
				{
					if (AccountTypeModel.SelectedAccountType.IsLocked == false)
					{
						accountTypeRepository.DeleteRecord(id);
						GetAccountTypeList(TextFilter);

						string oldRecord = auditTrail.GetObjectString(AccountTypeModel.SelectedAccountType);
						SysAuditTrailModel auditEntity = new SysAuditTrailModel
						{
							UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
							Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
							AuditDateTime = DateTime.Now,
							TableInformation = "MstAccountType",
							FormInformation = "MstAccountTypeListView",
							ActionInformation = "Delete Account Type",
							PreviousRecordInformation = oldRecord,
							NewRecordInformation = "NA",
						};
						auditTrail.AddRecord(auditEntity);

						AccountTypeModel.SelectedAccountType = null;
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
		private void ViewAddAccountType()
		{
			proceed = userRights.CanAdd(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstAccountTypeDetailView mstAccountTypeDetailView = new MstAccountTypeDetailView(0);
				mstAccountTypeDetailView.Closed += (ss, ee) =>
				{
					GetAccountTypeList(TextFilter);
					AccountTypeModel.SelectedAccountType = null;
				};
				mstAccountTypeDetailView.ShowDialog();

				SysAuditTrailModel auditEntity = new SysAuditTrailModel
				{
					UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
					AuditDateTime = DateTime.Now,
					TableInformation = "MstAccountType",
					FormInformation = "MstAccountTypeListView",
					ActionInformation = "Add Account Type",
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
