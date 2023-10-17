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
    public class TrnStockInModel : ViewModelBase
    {
		private int id;
		private int branchId;
		private string branchName;
		private string inNumber;
		private string inDate;
		private string manualINNumber;
		private string particulars;
		private bool isLocked;
		private int createdById;
		private string createdByUsername;
		private DateTime createdDateTime;
		private int updatedById;
		private string updatedByUsername;
		private DateTime updateDateTime;
		private TrnStockInModel selectedStockIn;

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
		public string INNumber
		{
			get
			{
				return inNumber;
			}
			set
			{
				inNumber = value;
				OnPropertyChanged("INNumber");
			}
		}
		public string INDate
		{
			get
			{
				return inDate;
			}
			set
			{
				inDate = value;
				OnPropertyChanged("INDate");
			}
		}
		public string ManualINNumber
		{
			get
			{
				return manualINNumber;
			}
			set
			{
				manualINNumber = value;
				OnPropertyChanged("ManualINNumber");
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
		public TrnStockInModel SelectedStockIn
		{
			get
			{
				return selectedStockIn;
			}
			set
			{
				selectedStockIn = value;
				OnPropertyChanged("SelectedStockIn");
			}
		}
		private ObservableCollection<TrnStockInModel> stockIns;
		public ObservableCollection<TrnStockInModel> StockIns
		{
			get
			{
				return stockIns;
			}
			set
			{
				stockIns = value;
				OnPropertyChanged("StockIns");
			}
		}
		private void StockInModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("StockIns");
		}
	}
}
