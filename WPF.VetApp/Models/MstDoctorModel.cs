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
    public class MstDoctorModel : ViewModelBase
    {
		private int id;
		private string doctorName;
		private string contactNumber;
		private string address;
		private bool isLocked;
		private int createdById;
		private string createdByUsername;
		private DateTime createdDateTime;
		private int updatedById;
		private string updatedByUsername;
		private DateTime updateDateTime;
		private string signatureAttachmentFilePath;
		private string signatureAttachmentFileName;
		private MstDoctorModel selectedDoctor;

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
		public string DoctorName
		{
			get
			{
				return doctorName;
			}
			set
			{
				doctorName = value;
				OnPropertyChanged("DoctorName");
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
		public string Address
		{
			get
			{
				return address;
			}
			set
			{
				address = value;
				OnPropertyChanged("Address");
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
		public string SignatureAttachmentFilePath
		{
			get
			{
				return signatureAttachmentFilePath;
			}
			set
			{
				signatureAttachmentFilePath = value;
				OnPropertyChanged("SignatureAttachmentFilePath");
			}
		}
		public string SignatureAttachmentFileName
		{
			get
			{
				return signatureAttachmentFileName;
			}
			set
			{
				signatureAttachmentFileName = value;
				OnPropertyChanged("SignatureAttachmentFileName");
			}
		}
		public MstDoctorModel SelectedDoctor
		{
			get
			{
				return selectedDoctor;
			}
			set
			{
				selectedDoctor = value;
				OnPropertyChanged("SelectedDoctor");
			}
		}
		private ObservableCollection<MstDoctorModel> doctors;
		public ObservableCollection<MstDoctorModel> Doctors
		{
			get
			{
				return doctors;
			}
			set
			{
				doctors = value;
				OnPropertyChanged("Doctors");
			}
		}
		private void DoctorModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("Doctors");
		}
	}
}
