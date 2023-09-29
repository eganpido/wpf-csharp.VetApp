using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.ViewModels;

namespace WPF.VetApp.Models
{
    public class MstAccountModel : ViewModelBase
    {
		private int id;
		private string accountCode;
		private string account;
		private int accountTypeId;
		private string accountType;
		private int? accountCashFlowId;
		private string accountCashFlow;
		private bool isLocked;
		private int createdById;
		private string createdByUsername;
		private DateTime createdDateTime;
		private int updatedById;
		private string updatedByUsername;
		private DateTime updateDateTime;
		private MstAccountModel selectedAccount;

		public int Id
		{
			get
			{
				return id;
			}
			set
			{
				id = value;
				OnPropertyChanged("Id");
			}
		}
		public string AccountCode
		{
			get
			{
				return accountCode;
			}
			set
			{
				accountCode = value;
				OnPropertyChanged("AccountCode");
			}
		}
		public string Account
		{
			get
			{
				return account;
			}
			set
			{
				account = value;
				OnPropertyChanged("Account");
			}
		}
		public int AccountTypeId
		{
			get
			{
				return accountTypeId;
			}
			set
			{
				accountTypeId = value;
				OnPropertyChanged("AccountTypeId");
			}
		}
		public string AccountType
		{
			get
			{
				return accountType;
			}
			set
			{
				accountType = value;
				OnPropertyChanged("AccountType");
			}
		}
		public int? AccountCashFlowId
		{
			get
			{
				return accountCashFlowId;
			}
			set
			{
				accountCashFlowId = value;
				OnPropertyChanged("AccountCashFlowId");
			}
		}
		public string AccountCashFlow
		{
			get
			{
				return accountCashFlow;
			}
			set
			{
				accountCashFlow = value;
				OnPropertyChanged("AccountCashFlow");
			}
		}
		public bool IsLocked
		{
			get
			{
				return isLocked;
			}
			set
			{
				isLocked = value;
				OnPropertyChanged("IsLocked");
			}
		}
		public int CreatedById
		{
			get
			{
				return createdById;
			}
			set
			{
				createdById = value;
				OnPropertyChanged("CreatedById");
			}
		}
		public string CreatedByUsername
		{
			get
			{
				return createdByUsername;
			}
			set
			{
				createdByUsername = value;
				OnPropertyChanged("CreatedByUsername");
			}
		}
		public DateTime CreatedDateTime
		{
			get
			{
				return createdDateTime;
			}
			set
			{
				createdDateTime = value;
				OnPropertyChanged("CreatedDateTime");
			}
		}
		public int UpdatedById
		{
			get
			{
				return updatedById;
			}
			set
			{
				updatedById = value;
				OnPropertyChanged("UpdatedById");
			}
		}
		public string UpdatedByUsername
		{
			get
			{
				return updatedByUsername;
			}
			set
			{
				updatedByUsername = value;
				OnPropertyChanged("UpdatedByUsername");
			}
		}
		public DateTime UpdatedDateTime
		{
			get
			{
				return updateDateTime;
			}
			set
			{
				updateDateTime = value;
				OnPropertyChanged("UpdatedDateTime");
			}
		}
		public MstAccountModel SelectedAccount
		{
			get
			{
				return selectedAccount;
			}
			set
			{
				selectedAccount = value;
				OnPropertyChanged("SelectedAccount");
			}
		}
		private ObservableCollection<MstAccountModel> accounts;
		public ObservableCollection<MstAccountModel> Accounts
		{
			get
			{
				return accounts;
			}
			set
			{
				accounts = value;
				OnPropertyChanged("Accounts");
			}
		}
		private ObservableCollection<MstAccountTypeModel> accountTypes;
		public ObservableCollection<MstAccountTypeModel> AccountTypes
		{
			get
			{
				return accountTypes;
			}
			set
			{
				accountTypes = value;
				OnPropertyChanged("AccountTypes");
			}
		}
		private ObservableCollection<MstAccountCashFlowModel> accountCashFlows;
		public ObservableCollection<MstAccountCashFlowModel> AccountCashFlows
		{
			get
			{
				return accountCashFlows;
			}
			set
			{
				accountCashFlows = value;
				OnPropertyChanged("AccountCashFlows");
			}
		}
		private void AccountModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("Accounts");
		}
	}
}
