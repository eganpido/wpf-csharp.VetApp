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
		private string returnDate;
		private string prescriptionDate;
		private string prescription;
		private bool isLocked;
		private int createdById;
		private string createdByUsername;
		private DateTime createdDateTime;
		private int updatedById;
		private string updatedByUsername;
		private DateTime updateDateTime;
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
		public string PrescriptionDate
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
		public string Prescription
		{
			get
			{
				return prescription;
			}
			set
			{
				prescription = value;
				OnPropertyChanged("Prescription");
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
		private void VetRecordPrescriptionModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("VetRecordPrescriptions");
		}
	}
}
