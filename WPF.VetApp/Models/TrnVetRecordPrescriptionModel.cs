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
    public class TrnVetRecordPrescriptionModel : ViewModelBase
    {
		private int id;
		private int vrId;
		private int itemId;
		private string item;
		private string quantity;
		private string price;
		private string remarks;
		private int createdById;
		private string createdByUsername;
		private DateTime createdDateTime;
		private int updatedById;
		private string updatedByUsername;
		private DateTime updateDateTime;
		private DateTime prescriptionDate;
		private int sortNumber;

		private TrnVetRecordPrescriptionModel selectedVetRecordPrescription;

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
		public int ItemId
		{
			get
			{
				return itemId;
			}
			set
			{
				itemId = value;
				OnPropertyChanged("ItemId");
			}
		}
		public string Item
		{
			get
			{
				return item;
			}
			set
			{
				item = value;
				OnPropertyChanged("Item");
			}
		}
		public string Quantity
		{
			get
			{
				return quantity;
			}
			set
			{
				quantity = value;
				OnPropertyChanged("Quantity");
			}
		}
		public string Price
		{
			get
			{
				return price;
			}
			set
			{
				price = value;
				OnPropertyChanged("Price");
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
		public DateTime PrescriptionDate
		{
			get
			{
				return prescriptionDate;
			}
			set
			{
				prescriptionDate = value;
				OnPropertyChanged("PrescriptionDate");
			}
		}
		public int SortNumber
		{
			get
			{
				return sortNumber;
			}
			set
			{
				sortNumber = value;
				OnPropertyChanged("SortNumber");
			}
		}
		public TrnVetRecordPrescriptionModel SelectedVetRecordPrescription
		{
			get
			{
				return selectedVetRecordPrescription;
			}
			set
			{
				selectedVetRecordPrescription = value;
				OnPropertyChanged("SelectedVetRecordPrescription");
			}
		}
		private ObservableCollection<TrnVetRecordPrescriptionModel> vetRecordPrescriptions;
		public ObservableCollection<TrnVetRecordPrescriptionModel> VetRecordPrescriptions
		{
			get
			{
				return vetRecordPrescriptions;
			}
			set
			{
				vetRecordPrescriptions = value;
				OnPropertyChanged("VetRecordPrescriptions");
			}
		}
		private ObservableCollection<MstArticleModel> items;
		public ObservableCollection<MstArticleModel> Items
		{
			get
			{
				return items;
			}
			set
			{
				items = value;
				OnPropertyChanged("Items");
			}
		}
		private void VetRecordPrescriptionModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("VetRecordPrescriptions");
		}
	}
}
