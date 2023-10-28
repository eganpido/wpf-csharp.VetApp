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
    public class TrnVetRecordServiceModel : ViewModelBase
    {
		private int id;
		private int vrId;
		private string vetRecordNumber;
		private string customer;
		private string contactNumber;
		private string petName;
		private string serviceDate;
		private string activity;
		private string scheduleDate;
		private int createdById;
		private string createdByUsername;
		private DateTime createdDateTime;
		private int updatedById;
		private string updatedByUsername;
		private DateTime updateDateTime;
		private TrnVetRecordServiceModel selectedVetRecordService;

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
		public string ContactNumber
		{
			get
			{
				return contactNumber;
			}
			set
			{
				contactNumber = value;
				OnPropertyChanged("ContactNumber");
			}
		}
		public string PetName
		{
			get
			{
				return petName;
			}
			set
			{
				petName = value;
				OnPropertyChanged("PetName");
			}
		}
		public string ServiceDate
		{
			get
			{
				return serviceDate;
			}
			set
			{
				serviceDate = value;
				OnPropertyChanged("ServiceDate");
			}
		}
		public string Activity
		{
			get
			{
				return activity;
			}
			set
			{
				activity = value;
				OnPropertyChanged("Activity");
			}
		}
		public string ScheduleDate
		{
			get
			{
				return scheduleDate;
			}
			set
			{
				scheduleDate = value;
				OnPropertyChanged("ScheduleDate");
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
		public TrnVetRecordServiceModel SelectedVetRecordService
		{
			get
			{
				return selectedVetRecordService;
			}
			set
			{
				selectedVetRecordService = value;
				OnPropertyChanged("SelectedVetRecordService");
			}
		}
		private ObservableCollection<TrnVetRecordServiceModel> vetRecordServices;
		public ObservableCollection<TrnVetRecordServiceModel> VetRecordServices
		{
			get
			{
				return vetRecordServices;
			}
			set
			{
				vetRecordServices = value;
				OnPropertyChanged("VetRecordServices");
			}
		}
		private void VetRecordServiceModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("VetRecordServices");
		}
	}
}
