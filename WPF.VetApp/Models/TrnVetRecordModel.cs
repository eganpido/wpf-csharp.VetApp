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
    public class TrnVetRecordModel : ViewModelBase
    {
		private int id;
		private int branchId;
		private string branchName;
		private string vetRecordNumber;
		private string vetRecordDate;
		private int customerId;
		private string customer;
		private string address;
		private string contactNumber;
		private int petId;
		private string petName;
		private string weight;
		private string temperature;
		private string note;
		private string doctorNotes;
		private string diagnosis;
		private int assignedVetId;
		private string assignedVet;
		private bool isPrinted;
		private bool isLocked;
		private int createdById;
		private string createdByUsername;
		private DateTime createdDateTime;
		private int updatedById;
		private string updatedByUsername;
		private DateTime updateDateTime;
		private string billedAmount;
		private string paidAmount;
		private string returnAmount;
		private string balanceAmount;
		private int? doctorId;
		private string doctor;
		private DateTime? returnOn;
		private TrnVetRecordModel selectedVetRecord;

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
		public string VetRecordDate
		{
			get
			{
				return vetRecordDate;
			}
			set
			{
				vetRecordDate = value;
				OnPropertyChanged("VetRecordDate");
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
		public int PetId
		{
			get
			{
				return petId;
			}
			set
			{
				petId = value;
				OnPropertyChanged("PetId");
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
		public string Weight
		{
			get
			{
				return weight;
			}
			set
			{
				weight = value;
				OnPropertyChanged("Weight");
			}
		}
		public string Temperature
		{
			get
			{
				return temperature;
			}
			set
			{
				temperature = value;
				OnPropertyChanged("Temperature");
			}
		}
		public string Note
		{
			get
			{
				return note;
			}
			set
			{
				note = value;
				OnPropertyChanged("Note");
			}
		}
		public string DoctorNotes
		{
			get
			{
				return doctorNotes;
			}
			set
			{
				doctorNotes = value;
				OnPropertyChanged("DoctorNotes");
			}
		}
		public string Diagnosis
		{
			get
			{
				return diagnosis;
			}
			set
			{
				diagnosis = value;
				OnPropertyChanged("Diagnosis");
			}
		}
		public int AssignedVetId
		{
			get
			{
				return assignedVetId;
			}
			set
			{
				assignedVetId = value;
				OnPropertyChanged("AssignedVetId");
			}
		}
		public string AssignedVet
		{
			get
			{
				return assignedVet;
			}
			set
			{
				assignedVet = value;
				OnPropertyChanged("AssignedVet");
			}
		}
		public bool IsPrinted
		{
			get
			{
				return isPrinted;
			}
			set
			{
				isPrinted = value;
				OnPropertyChanged("IsPrinted");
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
		public string BilledAmount
		{
			get
			{
				return billedAmount;
			}
			set
			{
				billedAmount = value;
				OnPropertyChanged("BilledAmount");
			}
		}
		public string PaidAmount
		{
			get
			{
				return paidAmount;
			}
			set
			{
				paidAmount = value;
				OnPropertyChanged("PaidAmount");
			}
		}
		public string ReturnAmount
		{
			get
			{
				return returnAmount;
			}
			set
			{
				returnAmount = value;
				OnPropertyChanged("ReturnAmount");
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

		public int? DoctorId
		{
			get
			{
				return doctorId;
			}
			set
			{
				doctorId = value;
				OnPropertyChanged("DoctorId");
			}
		}
		public string Doctor
		{
			get
			{
				return doctor;
			}
			set
			{
				doctor = value;
				OnPropertyChanged("Doctor");
			}
		}
		public DateTime? ReturnOn
		{
			get
			{
				return returnOn;
			}
			set
			{
				returnOn = value;
				OnPropertyChanged("ReturnOn");
			}
		}
		public TrnVetRecordModel SelectedVetRecord
		{
			get
			{
				return selectedVetRecord;
			}
			set
			{
				selectedVetRecord = value;
				OnPropertyChanged("SelectedVetRecord");
			}
		}
		private ObservableCollection<TrnVetRecordModel> vetRecords;
		public ObservableCollection<TrnVetRecordModel> VetRecords
		{
			get
			{
				return vetRecords;
			}
			set
			{
				vetRecords = value;
				OnPropertyChanged("VetRecords");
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
		private ObservableCollection<MstArticlePetModel> pets;
		public ObservableCollection<MstArticlePetModel> Pets
		{
			get
			{
				return pets;
			}
			set
			{
				pets = value;
				OnPropertyChanged("Pets");
			}
		}
		private ObservableCollection<MstUserModel> users;
		public ObservableCollection<MstUserModel> Users
		{
			get
			{
				return users;
			}
			set
			{
				users = value;
				OnPropertyChanged("Users");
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
		private void VetRecordModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("VetRecords");
		}
	}
}
