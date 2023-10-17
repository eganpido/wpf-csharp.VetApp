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
    public class TrnCollectionModel : ViewModelBase
    {
		private int id;
		private int branchId;
		private string branchName;
		private int vrId;
		private string vetRecordNumber;
		private string orNumber;
		private string orDate;
		private int customerId;
		private string customer;
		private string manualORNumber;
		private string particulars;
		private string balanceAmount;
		private string amount;
		private bool isLocked;
		private int createdById;
		private string createdByUsername;
		private DateTime createdDateTime;
		private int updatedById;
		private string updatedByUsername;
		private DateTime updateDateTime;
		private TrnCollectionModel selectedCollection;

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
		public int BranchId
		{
			get
			{
				return branchId;
			}
			set
			{
				branchId = value;
				OnPropertyChanged("BranchId");
			}
		}
		public string BranchName
		{
			get
			{
				return branchName;
			}
			set
			{
				branchName = value;
				OnPropertyChanged("BranchName");
			}
		}
		public int VRId
		{
			get
			{
				return vrId;
			}
			set
			{
				vrId = value;
				OnPropertyChanged("VRId");
			}
		}
		public string VetRecordNumber
		{
			get
			{
				return vetRecordNumber;
			}
			set
			{
				vetRecordNumber = value;
				OnPropertyChanged("VetRecordNumber");
			}
		}
		public string ORNumber
		{
			get
			{
				return orNumber;
			}
			set
			{
				orNumber = value;
				OnPropertyChanged("ORNumber");
			}
		}
		public string ORDate
		{
			get
			{
				return orDate;
			}
			set
			{
				orDate = value;
				OnPropertyChanged("ORDate");
			}
		}
		public int CustomerId
		{
			get
			{
				return customerId;
			}
			set
			{
				customerId = value;
				OnPropertyChanged("CustomerId");
			}
		}
		public string Customer
		{
			get
			{
				return customer;
			}
			set
			{
				customer = value;
				OnPropertyChanged("Customer");
			}
		}
		public string ManualORNumber
		{
			get
			{
				return manualORNumber;
			}
			set
			{
				manualORNumber = value;
				OnPropertyChanged("ManualORNumber");
			}
		}
		public string Particulars
		{
			get
			{
				return particulars;
			}
			set
			{
				particulars = value;
				OnPropertyChanged("Particulars");
			}
		}
		public string BalanceAmount
		{
			get
			{
				return balanceAmount;
			}
			set
			{
				balanceAmount = value;
				OnPropertyChanged("BalanceAmount");
			}
		}
		public string Amount
		{
			get
			{
				return amount;
			}
			set
			{
				amount = value;
				OnPropertyChanged("Amount");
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
		public TrnCollectionModel SelectedCollection
		{
			get
			{
				return selectedCollection;
			}
			set
			{
				selectedCollection = value;
				OnPropertyChanged("SelectedCollection");
			}
		}
		private ObservableCollection<TrnCollectionModel> collections;
		public ObservableCollection<TrnCollectionModel> Collections
		{
			get
			{
				return collections;
			}
			set
			{
				collections = value;
				OnPropertyChanged("Collections");
			}
		}
		private ObservableCollection<MstArticleModel> customers;
		public ObservableCollection<MstArticleModel> Customers
		{
			get
			{
				return customers;
			}
			set
			{
				customers = value;
				OnPropertyChanged("Customers");
			}
		}
		private void CollectionModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("Collections");
		}
	}
}
