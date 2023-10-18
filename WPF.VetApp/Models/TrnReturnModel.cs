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
    public class TrnReturnModel : ViewModelBase
    {
		private int id;
		private int vrId;
		private string vetRecordNumber;
		private int branchId;
		private string branchName;
		private string returnNumber;
		private string returnDate;
		private int customerId;
		private string customer;
		private string particulars;
		private string amount;
		private bool isLocked;
		private int createdById;
		private string createdByUsername;
		private DateTime createdDateTime;
		private int updatedById;
		private string updatedByUsername;
		private DateTime updateDateTime;
		private TrnReturnModel selectedReturn;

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
		public string ReturnNumber
		{
			get
			{
				return returnNumber;
			}
			set
			{
				returnNumber = value;
				OnPropertyChanged("ReturnNumber");
			}
		}
		public string ReturnDate
		{
			get
			{
				return returnDate;
			}
			set
			{
				returnDate = value;
				OnPropertyChanged("ReturnDate");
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
		public TrnReturnModel SelectedReturn
		{
			get
			{
				return selectedReturn;
			}
			set
			{
				selectedReturn = value;
				OnPropertyChanged("SelectedReturn");
			}
		}
		private ObservableCollection<TrnReturnModel> returns;
		public ObservableCollection<TrnReturnModel> Returns
		{
			get
			{
				return returns;
			}
			set
			{
				returns = value;
				OnPropertyChanged("Returns");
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
		private void ReturnModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("Returns");
		}
	}
}
