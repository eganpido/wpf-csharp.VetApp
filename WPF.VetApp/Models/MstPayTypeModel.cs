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
    public class MstPayTypeModel : ViewModelBase
    {
		private int id;
		private string payType;
		private int accountId;
		private string account;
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
		public string PayType
		{
			get
			{
				return payType;
			}
			set
			{
				payType = value;
				OnPropertyChanged("PayType");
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
		private MstPayTypeModel selectedPayType;
		public MstPayTypeModel SelectedPayType
		{
			get
			{
				return selectedPayType;
			}
			set
			{
				selectedPayType = value;
				OnPropertyChanged("SelectedPayType");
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
		private ObservableCollection<MstPayTypeModel> payTypes;
		public ObservableCollection<MstPayTypeModel> PayTypes
		{
			get
			{
				return payTypes;
			}
			set
			{
				payTypes = value;
				OnPropertyChanged("PayTypes");
			}
		}

		private void PayTypeModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("PayTypes");
		}
	}
}
