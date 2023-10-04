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
    public class MstAccountTypeModel : ViewModelBase
    {
		private int id;
		private string accountTypeCode;
		private string accountType;
		private int accountCategoryId;
		private string accountCategory;
		private string subCategoryDescription;
		private bool isLocked;
		private int createdById;
		private string createdByUsername;
		private DateTime createdDateTime;
		private int updatedById;
		private string updatedByUsername;
		private DateTime updateDateTime;
		private MstAccountTypeModel selectedAccountType;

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
		public string AccountTypeCode
		{
			get
			{
				return accountTypeCode;
			}
			set
			{
				accountTypeCode = value;
				OnPropertyChanged("AccountTypeCode");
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
		public int AccountCategoryId
		{
			get
			{
				return accountCategoryId;
			}
			set
			{
				accountCategoryId = value;
				OnPropertyChanged("AccountCategoryId");
			}
		}
		public string AccountCategory
		{
			get
			{
				return accountCategory;
			}
			set
			{
				accountCategory = value;
				OnPropertyChanged("AccountCategory");
			}
		}
		public string SubCategoryDescription
		{
			get
			{
				return subCategoryDescription;
			}
			set
			{
				subCategoryDescription = value;
				OnPropertyChanged("SubCategoryDescription");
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
		public MstAccountTypeModel SelectedAccountType
		{
			get
			{
				return selectedAccountType;
			}
			set
			{
				selectedAccountType = value;
				OnPropertyChanged("SelectedAccountType");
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
		private ObservableCollection<MstAccountCategoryModel> accountCategories;
		public ObservableCollection<MstAccountCategoryModel> AccountCategories
		{
			get
			{
				return accountCategories;
			}
			set
			{
				accountCategories = value;
				OnPropertyChanged("AccountCategories");
			}
		}
		private void AccountTypeModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("AccountTypes");
		}
	}
}
