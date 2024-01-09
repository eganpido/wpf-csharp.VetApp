using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WPF.VetApp.Business;
using WPF.VetApp.DataAccess;
using WPF.VetApp.Models;
using WPF.VetApp.Views;

namespace WPF.VetApp.ViewModels
{
    public class MstCustomerPetDetailViewModel : ViewModelBase
    {
		public int formId;
		public bool proceed;
		public UserRights userRights;
		private ICommand unlockCommand;
        private ICommand lockCommand;
        private MstCustomerPetRepository petrepository;
        private SysCurrentRepository syscurrentrepository;
		private MstCustomerPetDetailView customerPetDetailView;
		public MstArticlePetModel ArticlePetModel { get; set; }
		private bool canLock;
		private bool canUnlock;
		private bool enableInputs;
		private string createdBy;
		private string updatedBy;
		private string companyName;
		private string programVersion;
		public int _id;
		public int _customerId;
		public DateTime DefaulDate = DateTime.Now;
		AuditTrail auditTrail;
		private string oldRecord;
		public bool CanLock
		{
			get
			{
				return canLock;
			}
			set
			{
				canLock = value;
				OnPropertyChanged("CanLock");
			}
		}
		public bool CanUnlock
		{
			get
			{
				return canUnlock;
			}
			set
			{
				canUnlock = value;
				OnPropertyChanged("CanUnlock");
			}
		}
		public bool EnableInputs
		{
			get
			{
				return enableInputs;
			}
			set
			{
				enableInputs = value;
				OnPropertyChanged("EnableInputs");
			}
		}
		public string CreatedBy
		{
			get
			{
				return createdBy;
			}
			set
			{
				createdBy = value;
				OnPropertyChanged("CreatedBy");
			}
		}
		public string UpdatedBy
		{
			get
			{
				return updatedBy;
			}
			set
			{
				updatedBy = value;
				OnPropertyChanged("UpdatedBy");
			}
		}
		public string CompanyName
		{
			get
			{
				return companyName;
			}
			set
			{
				companyName = value;
				OnPropertyChanged("CompanyName");
			}
		}
		public string ProgramVersion
		{
			get
			{
				return programVersion;
			}
			set
			{
				programVersion = value;
				OnPropertyChanged("ProgramVersion");
			}
		}
		public ICommand UnlockCommand
		{
			get
			{
				if (unlockCommand == null)
					unlockCommand = new RelayCommand(param => Unlock(), null);

				return unlockCommand;
			}
		}
		public ICommand LockCommand
		{
			get
			{
				if (lockCommand == null)
					lockCommand = new RelayCommand(param => Lock(), null);

				return lockCommand;
			}
		}

		public MstCustomerPetDetailViewModel(int id, int customerId, MstCustomerPetDetailView mstCustomerPetDetailView)
		{
			userRights = new UserRights();
			formId = userRights.GetFormId("MstCustomerPetDetailView");
			_id = id;
			_customerId = customerId;
			petrepository = new MstCustomerPetRepository();
			syscurrentrepository = new SysCurrentRepository();
			customerPetDetailView = mstCustomerPetDetailView;
			ArticlePetModel = new MstArticlePetModel();
			auditTrail = new AuditTrail();
			if (_id != 0)
			{
				GetArticlePet(_id);
			}
			GetGenderList();
			LockControls();
			SetCurrent();
		}
		public void GetArticlePet(int id)
		{
			var edit = petrepository.Get(id);
			ArticlePetModel = new MstArticlePetModel();
			ArticlePetModel.Id = edit.Id;
			ArticlePetModel.CustomerId = edit.CustomerId;
			ArticlePetModel.PetName = edit.PetName;
			ArticlePetModel.Species = edit.Species;
			ArticlePetModel.Breed = edit.Breed;
			ArticlePetModel.DateOfBirth = edit.DateOfBirth;
			ArticlePetModel.Gender = edit.Gender;
			ArticlePetModel.IsLocked = edit.IsLocked;
			ArticlePetModel.CreatedById = edit.CreatedById;
			ArticlePetModel.CreatedByUsername = edit.CreatedByUsername;
			ArticlePetModel.CreatedDateTime = edit.CreatedDateTime;
			ArticlePetModel.UpdatedById = edit.UpdatedById;
			ArticlePetModel.UpdatedByUsername = edit.UpdatedByUsername;
			ArticlePetModel.UpdatedDateTime = edit.UpdatedDateTime;
			CreatedBy = SetCreatedBy();
			UpdatedBy = SetUpdatedBy();

			oldRecord = auditTrail.GetObjectString(ArticlePetModel);
		}
		public void GetGenderList()
        {
			ArticlePetModel.Genders = new ObservableCollection<MstGenderModel>();
			ArticlePetModel.Genders.Add(new MstGenderModel() { Gender = "Male"});
			ArticlePetModel.Genders.Add(new MstGenderModel() { Gender = "Female"});
        }
		public void LockControls()
		{
			if (ArticlePetModel.IsLocked == true)
			{
				CanLock = false;
				CanUnlock = true;
				EnableInputs = false;
			}
			else
			{
				CanLock = true;
				CanUnlock = false;
				EnableInputs = true;
			}
		}
		private void Unlock()
		{
			proceed = userRights.CanUnlock(syscurrentrepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
            {
				oldRecord = auditTrail.GetObjectString(ArticlePetModel);

				ArticlePetModel.IsLocked = false;
				ArticlePetModel.UpdatedById = syscurrentrepository.GetCurrentSettings().CurrentUserId;
				ArticlePetModel.UpdatedByUsername = syscurrentrepository.GetCurrentSettings().CurrentUserName;
				ArticlePetModel.UpdatedDateTime = DateTime.Now;
				CreatedBy = SetCreatedBy();
				UpdatedBy = SetUpdatedBy();
				petrepository.UpdateIsLocked(ArticlePetModel.Id);

				string newRecord = auditTrail.GetObjectString(ArticlePetModel);
				SysAuditTrailModel auditEntity = new SysAuditTrailModel
				{
					UserId = syscurrentrepository.GetCurrentSettings().CurrentUserId,
					Username = syscurrentrepository.GetCurrentSettings().CurrentUserName,
					AuditDateTime = DateTime.Now,
					TableInformation = "MstArticlePet",
					FormInformation = "MstCustomerPetDetailView",
					ActionInformation = "Unlock",
					PreviousRecordInformation = oldRecord,
					NewRecordInformation = newRecord,
				};
				auditTrail.AddRecord(auditEntity);

				LockControls();
			}
            else
            {
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void Lock()
		{
			if (string.IsNullOrEmpty(customerPetDetailView.cbGender.Text))
            {
				MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
            else
            {
				proceed = userRights.CanLock(syscurrentrepository.GetCurrentSettings().CurrentUserId, formId);
				if (proceed)
				{
					if (_id != 0)
					{
						if (ArticlePetModel.PetName != null
						  && ArticlePetModel.Species != null
						  && ArticlePetModel.Breed != null
						  && ArticlePetModel.Gender != null)
						{
							ArticlePetModel.IsLocked = true;
							ArticlePetModel.UpdatedById = syscurrentrepository.GetCurrentSettings().CurrentUserId;
							ArticlePetModel.UpdatedByUsername = syscurrentrepository.GetCurrentSettings().CurrentUserName;
							ArticlePetModel.UpdatedDateTime = DateTime.Now;
							CreatedBy = SetCreatedBy();
							UpdatedBy = SetUpdatedBy();
							petrepository.UpdateRecord(ArticlePetModel);

							string newRecord = auditTrail.GetObjectString(ArticlePetModel);
							SysAuditTrailModel auditEntity = new SysAuditTrailModel
							{
								UserId = syscurrentrepository.GetCurrentSettings().CurrentUserId,
								Username = syscurrentrepository.GetCurrentSettings().CurrentUserName,
								AuditDateTime = DateTime.Now,
								TableInformation = "MstArticlePet",
								FormInformation = "MstCustomerPetDetailView",
								ActionInformation = "Lock",
								PreviousRecordInformation = oldRecord,
								NewRecordInformation = newRecord,
							};
							auditTrail.AddRecord(auditEntity);

							LockControls();
						}
						else
						{
							MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
						}
					}
					else
					{
						if (ArticlePetModel.PetName != null
						  && ArticlePetModel.Species != null
						  && ArticlePetModel.Breed != null
						  && ArticlePetModel.Gender != null)
						{
							ArticlePetModel.CustomerId = _customerId;
							ArticlePetModel.IsLocked = true;
							ArticlePetModel.CreatedById = syscurrentrepository.GetCurrentSettings().CurrentUserId;
							ArticlePetModel.CreatedByUsername = syscurrentrepository.GetCurrentSettings().CurrentUserName;
							ArticlePetModel.CreatedDateTime = DateTime.Now;
							ArticlePetModel.UpdatedById = syscurrentrepository.GetCurrentSettings().CurrentUserId;
							ArticlePetModel.UpdatedByUsername = syscurrentrepository.GetCurrentSettings().CurrentUserName;
							ArticlePetModel.UpdatedDateTime = DateTime.Now;
							CreatedBy = SetCreatedBy();
							UpdatedBy = SetUpdatedBy();
							_id = petrepository.AddRecord(ArticlePetModel);
							ArticlePetModel.Id = _id;

							string newRecord = auditTrail.GetObjectString(ArticlePetModel);
							SysAuditTrailModel auditEntity = new SysAuditTrailModel
							{
								UserId = syscurrentrepository.GetCurrentSettings().CurrentUserId,
								Username = syscurrentrepository.GetCurrentSettings().CurrentUserName,
								AuditDateTime = DateTime.Now,
								TableInformation = "MstArticlePet",
								FormInformation = "MstCustomerPetDetailView",
								ActionInformation = "Lock",
								PreviousRecordInformation = "NA",
								NewRecordInformation = newRecord,
							};
							auditTrail.AddRecord(auditEntity);

							LockControls();
						}
						else
						{
							MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
						}
					}
				}
				else
				{
					MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
				}
			}
		}
		public string SetCreatedBy()
		{
			return "Created by :  " + ArticlePetModel.CreatedByUsername + "  " + ArticlePetModel.CreatedDateTime;
		}
		public string SetUpdatedBy()
		{
			return "Updated by :  " + ArticlePetModel.UpdatedByUsername + "  " + ArticlePetModel.UpdatedDateTime;
		}
		public void SetCurrent()
		{
			CompanyName = syscurrentrepository.GetCurrentSettings().CompanyName;
			ProgramVersion = syscurrentrepository.GetCurrentSettings().ProgramVersion;
		}
	}
}
