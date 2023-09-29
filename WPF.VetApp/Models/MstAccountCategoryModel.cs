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
    public class MstAccountCategoryModel : ViewModelBase
    {
		private int id;
		private string accountCategoryCode;
		private string accountCategory;
		private bool isLocked;
		private int createdById;
		private string createdByUsername;
		private DateTime createdDateTime;
		private int updatedById;
		private string updatedByUsername;
		private DateTime updateDateTime;
		private MstAccountCategoryModel selectedAccountCategory;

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
		public string AccountCategoryCode
		{
			get
			{
				return accountCategoryCode;
			}
			set
			{
				accountCategoryCode = value;
				OnPropertyChanged("AccountCategoryCode");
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
		public MstAccountCategoryModel SelectedAccountCategory
		{
			get
			{
				return selectedAccountCategory;
			}
			set
			{
				selectedAccountCategory = value;
				OnPropertyChanged("SelectedAccountCategory");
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
		private void AccountCategoryModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("AccountCategories");
		}	
	}
}
