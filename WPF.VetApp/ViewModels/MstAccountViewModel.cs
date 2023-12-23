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
    public class MstAccountViewModel : ViewModelBase
    {
		public int formId;
		public bool proceed;
		public UserRights userRights;
		private string currentUser;
        private string currentBranch;
        private string textfilter;
        private MstAccountRepository accountRepository;
        private SysCurrentRepository sysCurrentRepository;
        private ICommand selectionChangedCommand;
        private ICommand editCommand;
        private ICommand addCommand;
        private ICommand deleteCommand;
		AuditTrail auditTrail;
		public MstAccountModel AccountModel { get; set; }
        public MstAccountViewModel()
        {
			userRights = new UserRights();
			formId = userRights.GetFormId("MstAccountListView");
			accountRepository = new MstAccountRepository();
            sysCurrentRepository = new SysCurrentRepository();
            AccountModel = new MstAccountModel();
            YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
            GetAccountList(TextFilter);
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
				GetAccountList(TextFilter);
			}
		}
		public ICommand SelectionChangedCommand
		{
			get
			{
				if (selectionChangedCommand == null)
					selectionChangedCommand = new RelayCommand(param => GetSelectedAccount((int)param), null);

				return selectionChangedCommand;
			}
		}
		public ICommand EditCommand
		{
			get
			{
				if (editCommand == null)
					editCommand = new RelayCommand(param => ViewSelectedAccount((int)param), null);

				return editCommand;
			}
		}
		public ICommand DeleteCommand
		{
			get
			{
				if (deleteCommand == null)
					deleteCommand = new RelayCommand(param => DeleteSelectedAccount((int)param), null);

				return deleteCommand;
			}
		}
		public ICommand AddCommand
		{
			get
			{
				if (addCommand == null)
					addCommand = new RelayCommand(param => ViewAddAccount(), null);

				return addCommand;
			}
		}
		public void GetAccountList(string filter)
		{
			AccountModel.Accounts = new ObservableCollection<MstAccountModel>();
			if (filter != null)
			{
				accountRepository.GetAllFilter(filter).ForEach(data => AccountModel.Accounts.Add(new MstAccountModel()
				{
					Id = data.Id,
					AccountCode = data.AccountCode,
					Account = data.Account,
					AccountTypeId = data.AccountTypeId,
					AccountType = data.AccountType,
					AccountCashFlowId = data.AccountCashFlowId,
					AccountCashFlow = data.AccountCashFlow,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
					CreatedDateTime = data.CreatedDateTime,
					UpdatedById = data.UpdatedById,
					UpdatedDateTime = data.UpdatedDateTime
				}));
			}
			else
			{
				accountRepository.GetAll().ForEach(data => AccountModel.Accounts.Add(new MstAccountModel()
				{
					Id = data.Id,
					AccountCode = data.AccountCode,
					Account = data.Account,
					AccountTypeId = data.AccountTypeId,
					AccountType = data.AccountType,
					AccountCashFlowId = data.AccountCashFlowId,
					AccountCashFlow = data.AccountCashFlow,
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
		public void GetSelectedAccount(int id)
		{
			var selected = accountRepository.Get(id);
			AccountModel.SelectedAccount = new MstAccountModel();
			AccountModel.SelectedAccount.Id = selected.Id;
			AccountModel.SelectedAccount.AccountCode = selected.AccountCode;
			AccountModel.SelectedAccount.Account = selected.Account;
			AccountModel.SelectedAccount.AccountTypeId = selected.AccountTypeId;
			AccountModel.SelectedAccount.AccountType = selected.AccountType;
			AccountModel.SelectedAccount.AccountCashFlowId = selected.AccountCashFlowId;
			AccountModel.SelectedAccount.AccountCashFlow = selected.AccountCashFlow;
			AccountModel.SelectedAccount.IsLocked = selected.IsLocked;
			AccountModel.SelectedAccount.CreatedById = selected.CreatedById;
			AccountModel.SelectedAccount.CreatedByUsername = selected.CreatedByUsername;
			AccountModel.SelectedAccount.CreatedDateTime = selected.CreatedDateTime;
			AccountModel.SelectedAccount.UpdatedById = selected.UpdatedById;
			AccountModel.SelectedAccount.UpdatedByUsername = selected.UpdatedByUsername;
			AccountModel.SelectedAccount.UpdatedDateTime = selected.UpdatedDateTime;
		}
		private void ViewSelectedAccount(int id)
		{
			proceed = userRights.CanEdit(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstAccountDetailView mstAccountDetailView = new MstAccountDetailView(id);
				mstAccountDetailView.Closed += (ss, ee) =>
				{
					GetAccountList(TextFilter);
					AccountModel.SelectedAccount = null;
				};
				mstAccountDetailView.ShowDialog();
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
        }
        private void DeleteSelectedAccount(int id)
        {
			proceed = userRights.CanDelete(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				if (YesNoDialog("Delete record?", "Delete"))
				{
					if (AccountModel.SelectedAccount.IsLocked == false)
					{
						accountRepository.DeleteRecord(id);
						GetAccountList(TextFilter);

						string oldRecord = auditTrail.GetObjectString(AccountModel.SelectedAccount);
						SysAuditTrailModel auditEntity = new SysAuditTrailModel
						{
							UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
							Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
							AuditDateTime = DateTime.Now,
							TableInformation = "MstAccount",
							FormInformation = "MstAccountListView",
							ActionInformation = "Delete Account",
							PreviousRecordInformation = oldRecord,
							NewRecordInformation = "NA",
						};
						auditTrail.AddRecord(auditEntity);

						AccountModel.SelectedAccount = null;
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
		private void ViewAddAccount()
		{
			proceed = userRights.CanAdd(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstAccountDetailView mstAccountDetailView = new MstAccountDetailView(0);
				mstAccountDetailView.Closed += (ss, ee) =>
				{
					GetAccountList(TextFilter);
					AccountModel.SelectedAccount = null;
				};
				mstAccountDetailView.ShowDialog();

				SysAuditTrailModel auditEntity = new SysAuditTrailModel
				{
					UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
					AuditDateTime = DateTime.Now,
					TableInformation = "MstAccount",
					FormInformation = "MstAccountListView",
					ActionInformation = "Add Account",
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
