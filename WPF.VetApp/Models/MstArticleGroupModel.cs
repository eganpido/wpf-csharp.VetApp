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
    public class MstArticleGroupModel : ViewModelBase
    {
		private int id;
		private string articleGroup;
		private int articleTypeId;
		private string articleType;
		private int accountId;
		private string account;
		private int salesAccountId;
		private string salesAccount;
		private int costAccountId;
		private string costAccount;
		private int assetAccountId;
		private string assetAccount;
		private int expenseAccountId;
		private string expenseAccount;
		private bool isLocked;
		private int createdById;
		private string createdByUsername;
		private DateTime createdDateTime;
		private int updatedById;
		private string updatedByUsername;
		private DateTime updateDateTime;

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
		public string ArticleGroup
		{
			get
			{
				return articleGroup;
			}
			set
			{
				articleGroup = value;
				OnPropertyChanged("ArticleGroup");
			}
		}
		public int ArticleTypeId
		{
			get
			{
				return articleTypeId;
			}
			set
			{
				articleTypeId = value;
				OnPropertyChanged("ArticleTypeId");
			}
		}
		public string ArticleType
		{
			get
			{
				return articleType;
			}
			set
			{
				articleType = value;
				OnPropertyChanged("ArticleType");
			}
		}
		public int AccountId
		{
			get
			{
				return accountId;
			}
			set
			{
				accountId = value;
				OnPropertyChanged("AccountId");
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
		public int SalesAccountId
		{
			get
			{
				return salesAccountId;
			}
			set
			{
				salesAccountId = value;
				OnPropertyChanged("SalesAccountId");
			}
		}
		public string SalesAccount
		{
			get
			{
				return salesAccount;
			}
			set
			{
				salesAccount = value;
				OnPropertyChanged("SalesAccount");
			}
		}
		public int CostAccountId
		{
			get
			{
				return costAccountId;
			}
			set
			{
				costAccountId = value;
				OnPropertyChanged("CostAccountId");
			}
		}
		public string CostAccount
		{
			get
			{
				return costAccount;
			}
			set
			{
				costAccount = value;
				OnPropertyChanged("CostAccount");
			}
		}
		public int AssetAccountId
		{
			get
			{
				return assetAccountId;
			}
			set
			{
				assetAccountId = value;
				OnPropertyChanged("AssetAccountId");
			}
		}
		public string AssetAccount
		{
			get
			{
				return assetAccount;
			}
			set
			{
				assetAccount = value;
				OnPropertyChanged("AssetAccount");
			}
		}
		public int ExpenseAccountId
		{
			get
			{
				return expenseAccountId;
			}
			set
			{
				expenseAccountId = value;
				OnPropertyChanged("ExpenseAccountId");
			}
		}
		public string ExpenseAccount
		{
			get
			{
				return expenseAccount;
			}
			set
			{
				expenseAccount = value;
				OnPropertyChanged("ExpenseAccount");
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
		private MstArticleGroupModel selectedArticleGroup;
		public MstArticleGroupModel SelectedArticleGroup
		{
			get
			{
				return selectedArticleGroup;
			}
			set
			{
				selectedArticleGroup = value;
				OnPropertyChanged("SelectedArticleGroup");
			}
		}
		private ObservableCollection<MstArticleTypeModel> articleTypes;
		public ObservableCollection<MstArticleTypeModel> ArticleTypes
		{
			get
			{
				return articleTypes;
			}
			set
			{
				articleTypes = value;
				OnPropertyChanged("ArticleTypes");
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
		private ObservableCollection<MstArticleGroupModel> articleGroups;
		public ObservableCollection<MstArticleGroupModel> ArticleGroups
		{
			get
			{
				return articleGroups;
			}
			set
			{
				articleGroups = value;
				OnPropertyChanged("ArticleGroups");
			}
		}

		private void ArticleGroupModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("ArticleGroups");
		}
	}
}
