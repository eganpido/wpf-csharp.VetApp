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
    public class TrnStockOutModel : ViewModelBase
    {
		private int id;
		private int branchId;
		private string branchName;
		private string otNumber;
		private string otDate;
		private string manualOTNumber;
		private string particulars;
		private string amount;
		private bool isLocked;
		private int createdById;
		private string createdByUsername;
		private DateTime createdDateTime;
		private int updatedById;
		private string updatedByUsername;
		private DateTime updateDateTime;
		private TrnStockOutModel selectedStockOut;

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
		public string OTNumber
		{
			get
			{
				return otNumber;
			}
			set
			{
				otNumber = value;
				OnPropertyChanged("OTNumber");
			}
		}
		public string OTDate
		{
			get
			{
				return otDate;
			}
			set
			{
				otDate = value;
				OnPropertyChanged("OTDate");
			}
		}
		public string ManualOTNumber
		{
			get
			{
				return manualOTNumber;
			}
			set
			{
				manualOTNumber = value;
				OnPropertyChanged("ManualOTNumber");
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
		public TrnStockOutModel SelectedStockOut
		{
			get
			{
				return selectedStockOut;
			}
			set
			{
				selectedStockOut = value;
				OnPropertyChanged("SelectedStockOut");
			}
		}
		private ObservableCollection<TrnStockOutModel> stockOuts;
		public ObservableCollection<TrnStockOutModel> StockOuts
		{
			get
			{
				return stockOuts;
			}
			set
			{
				stockOuts = value;
				OnPropertyChanged("StockOuts");
			}
		}
		private void StockOutModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("StockOuts");
		}
	}
}
