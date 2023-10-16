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
    public class TrnSalesInvoiceModel : ViewModelBase
    {
		private int id;
		private int vrId;
		private string vetRecordNumber;
		private int branchId;
		private string branchName;
		private string siNumber;
		private string siDate;
		private int customerId;
		private string customer;
		private int termId;
		private string documentReference;
		private string manualSINumber;
		private string remarks;
		private string amount;
		private bool isLocked;
		private int createdById;
		private string createdByUsername;
		private DateTime createdDateTime;
		private int updatedById;
		private string updatedByUsername;
		private DateTime updateDateTime;
		private TrnSalesInvoiceModel selectedInvoiceRecord;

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
		public string SINumber
		{
			get
			{
				return siNumber;
			}
			set
			{
				siNumber = value;
				OnPropertyChanged("SINumber");
			}
		}
		public string SIDate
		{
			get
			{
				return siDate;
			}
			set
			{
				siDate = value;
				OnPropertyChanged("SIDate");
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
		public int TermId
		{
			get
			{
				return termId;
			}
			set
			{
				termId = value;
				OnPropertyChanged("TermId");
			}
		}
		public string DocumentReference
		{
			get
			{
				return documentReference;
			}
			set
			{
				documentReference = value;
				OnPropertyChanged("DocumentReference");
			}
		}
		public string ManualSINumber
		{
			get
			{
				return manualSINumber;
			}
			set
			{
				manualSINumber = value;
				OnPropertyChanged("ManualSINumber");
			}
		}
		public string Remarks
		{
			get
			{
				return remarks;
			}
			set
			{
				remarks = value;
				OnPropertyChanged("Remarks");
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
		public TrnSalesInvoiceModel SelectedInvoiceRecord
		{
			get
			{
				return selectedInvoiceRecord;
			}
			set
			{
				selectedInvoiceRecord = value;
				OnPropertyChanged("SelectedInvoiceRecord");
			}
		}
		private ObservableCollection<TrnSalesInvoiceModel> invoices;
		public ObservableCollection<TrnSalesInvoiceModel> Invoices
		{
			get
			{
				return invoices;
			}
			set
			{
				invoices = value;
				OnPropertyChanged("Invoices");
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
		private void SalesInvoiceModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("Invoices");
		}
	}
}
