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
    public class TrnVetRecordDetailViewModel : ViewModelBase
    {
        public int formId;
        public bool proceed;
        public UserRights userRights;
        private bool canLock;
        private bool canUnlock;
        private bool enableInputs;
        private string createdBy;
        private string updatedBy;
        public int _id;
        public int _customerId;
        AuditTrail auditTrail;
        private string oldRecord;
        private TrnVetRecordRepository vetRecordRepository;
        private MstCustomerRepository customerRepository;
        private MstCustomerPetRepository petRepository;
        private MstDoctorRepository doctorRepository;
        private SysCurrentRepository sysCurrentRepository;
        private TrnVetRecordDetailView trnVetRecordDetailView;
        private TrnVetRecordDetailInformationView trnVetRecordDetailInformationView;
        public TrnVetRecordModel VetRecordModel { get; set; }
        private ICommand unlockCommand;
        private ICommand lockCommand;
        private ICommand customerSelectectionChangeCommand;
        public TrnVetRecordDetailViewModel(int id, TrnVetRecordDetailView vetRecordDetailView, TrnVetRecordDetailInformationView vetRecordDetailInformationView)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("TrnVetRecordDetailView");
            _id = id;
            vetRecordRepository = new TrnVetRecordRepository();
            customerRepository = new MstCustomerRepository();
            petRepository = new MstCustomerPetRepository();
            doctorRepository = new MstDoctorRepository();
            sysCurrentRepository = new SysCurrentRepository();
            VetRecordModel = new TrnVetRecordModel();
            trnVetRecordDetailView = vetRecordDetailView;
            trnVetRecordDetailInformationView = vetRecordDetailInformationView;
            auditTrail = new AuditTrail();
            if (_id != 0)
            {
                GetVetRecord(_id);
            }
            else
            {
                decimal weight = 0;
                decimal temperature = 0;
                VetRecordModel.VetRecordNumber = vetRecordRepository.VetRecordNumber();
                VetRecordModel.VetRecordDate = DateTime.Now.ToShortDateString();
                VetRecordModel.Weight = string.Format("{0:0}", weight);
                VetRecordModel.Temperature = string.Format("{0:0}", temperature);
                VetRecordModel.Note = "NA";
                VetRecordModel.DoctorNotes = "NA";
                VetRecordModel.Diagnosis = "NA";
                VetRecordModel.IsPrinted = false;
            }
            SetDropdown();
            LockControls();
        }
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
        public ICommand CustomerSelectectionChangeCommand
        {
            get
            {
                if (customerSelectectionChangeCommand == null)
                    customerSelectectionChangeCommand = new RelayCommand(param => GetPetList(), null);

                return customerSelectectionChangeCommand;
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
        public void GetVetRecord(int id)
        {
            var edit = vetRecordRepository.Get(id);
            VetRecordModel = new TrnVetRecordModel();
            VetRecordModel.Id = edit.Id;
            VetRecordModel.VetRecordNumber = edit.VetRecordNumber;
            VetRecordModel.VetRecordDate = edit.VetRecordDate;
            VetRecordModel.CustomerId = edit.CustomerId;
            VetRecordModel.PetId = edit.PetId;
            VetRecordModel.Weight = edit.Weight;
            VetRecordModel.Temperature = edit.Temperature;
            VetRecordModel.Note = edit.Note;
            VetRecordModel.DoctorId = edit.DoctorId;
            VetRecordModel.DoctorNotes = edit.DoctorNotes;
            VetRecordModel.Diagnosis = edit.Diagnosis;
            VetRecordModel.IsPrinted = edit.IsPrinted;
            VetRecordModel.IsLocked = edit.IsLocked;
            VetRecordModel.CreatedById = edit.CreatedById;
            VetRecordModel.CreatedByUsername = edit.CreatedByUsername;
            VetRecordModel.CreatedDateTime = edit.CreatedDateTime;
            VetRecordModel.UpdatedById = edit.UpdatedById;
            VetRecordModel.UpdatedByUsername = edit.UpdatedByUsername;
            VetRecordModel.UpdatedDateTime = edit.UpdatedDateTime;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();

            oldRecord = auditTrail.GetObjectString(VetRecordModel);
        }
        public void GetCustomerList()
        {
            VetRecordModel.Customers = new ObservableCollection<MstArticleModel>();
            customerRepository.GetAll().ForEach(data => VetRecordModel.Customers.Add(new MstArticleModel()
            {
                Id = data.Id,
                Article = data.Article
            }));
        }
        public void GetPetList()
        {
            VetRecordModel.Pets = new ObservableCollection<MstArticlePetModel>();
            petRepository.GetAll(VetRecordModel.CustomerId).ForEach(data => VetRecordModel.Pets.Add(new MstArticlePetModel()
            {
                Id = data.Id,
                PetName = data.PetName
            }));
        }
        public void GetDoctorList()
        {
            VetRecordModel.Doctors = new ObservableCollection<MstDoctorModel>();
            doctorRepository.GetAll().ForEach(data => VetRecordModel.Doctors.Add(new MstDoctorModel()
            {
                Id = data.Id,
                DoctorName = data.DoctorName
            }));
        }
        public void SetDropdown()
        {
            GetCustomerList();
            GetPetList();
            GetDoctorList();
        }
        public void LockControls()
        {
            if (VetRecordModel.IsLocked == true)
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
            proceed = userRights.CanUnlock(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                oldRecord = auditTrail.GetObjectString(VetRecordModel);

                VetRecordModel.IsPrinted = false;
                VetRecordModel.IsLocked = false;
                VetRecordModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                VetRecordModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                VetRecordModel.UpdatedDateTime = DateTime.Now;
                CreatedBy = SetCreatedBy();
                UpdatedBy = SetUpdatedBy();
                vetRecordRepository.UpdateIsLocked(VetRecordModel.Id);

                string newRecord = auditTrail.GetObjectString(VetRecordModel);
                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "TrnVetRecord",
                    FormInformation = "TrnVetRecordDetailView",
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
            if (string.IsNullOrEmpty(trnVetRecordDetailInformationView.cbCustomer.Text)
                || string.IsNullOrEmpty(trnVetRecordDetailInformationView.cbPet.Text)
                || string.IsNullOrEmpty(trnVetRecordDetailInformationView.cbDoctor.Text))
            {
                MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                proceed = userRights.CanLock(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
                if (proceed)
                {
                    if (_id != 0)
                    {
                        if (VetRecordModel.VetRecordDate != ""
                          && VetRecordModel.CustomerId != 0
                          && VetRecordModel.PetId != 0
                          && VetRecordModel.Weight != ""
                          && VetRecordModel.Temperature != ""
                          && VetRecordModel.Note != ""
                          && VetRecordModel.DoctorId != 0
                          && VetRecordModel.DoctorNotes != ""
                          && VetRecordModel.Diagnosis != "")
                        {
                            bool itemIsLocked = vetRecordRepository.CheckCustomerIsLocked(VetRecordModel.CustomerId);
                            if (itemIsLocked)
                            {
                                VetRecordModel.IsLocked = true;
                                VetRecordModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                                VetRecordModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                                VetRecordModel.UpdatedDateTime = DateTime.Now;
                                CreatedBy = SetCreatedBy();
                                UpdatedBy = SetUpdatedBy();
                                vetRecordRepository.UpdateRecord(VetRecordModel);

                                string newRecord = auditTrail.GetObjectString(VetRecordModel);
                                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                                {
                                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                                    AuditDateTime = DateTime.Now,
                                    TableInformation = "TrnVetRecord",
                                    FormInformation = "TrnVetRecordDetailView",
                                    ActionInformation = "Lock",
                                    PreviousRecordInformation = oldRecord,
                                    NewRecordInformation = newRecord,
                                };
                                auditTrail.AddRecord(auditEntity);

                                LockControls();
                            }
                            else
                            {
                                MessageBox.Show("This item is already not active/saved!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    else
                    {
                        int newId;
                        if (VetRecordModel.VetRecordDate != ""
                          && VetRecordModel.CustomerId != 0
                          && VetRecordModel.PetId != 0
                          && VetRecordModel.Weight != ""
                          && VetRecordModel.Temperature != ""
                          && VetRecordModel.Note != ""
                          && VetRecordModel.DoctorId != 0
                          && VetRecordModel.DoctorNotes != ""
                          && VetRecordModel.Diagnosis != "")
                        {
                            bool itemIsLocked = vetRecordRepository.CheckCustomerIsLocked(VetRecordModel.CustomerId);
                            if (itemIsLocked)
                            {
                                VetRecordModel.IsLocked = true;
                                VetRecordModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                                VetRecordModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                                VetRecordModel.CreatedDateTime = DateTime.Now;
                                VetRecordModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                                VetRecordModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                                VetRecordModel.UpdatedDateTime = DateTime.Now;
                                CreatedBy = SetCreatedBy();
                                UpdatedBy = SetUpdatedBy();
                                newId = vetRecordRepository.AddRecord(VetRecordModel);
                                VetRecordModel.Id = newId;
                                trnVetRecordDetailView._id = newId;
                                trnVetRecordDetailView._customerId = VetRecordModel.CustomerId;

                                string newRecord = auditTrail.GetObjectString(VetRecordModel);
                                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                                {
                                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                                    AuditDateTime = DateTime.Now,
                                    TableInformation = "TrnVetRecord",
                                    FormInformation = "TrnVetRecordDetailView",
                                    ActionInformation = "Lock",
                                    PreviousRecordInformation = "NA",
                                    NewRecordInformation = newRecord,
                                };
                                auditTrail.AddRecord(auditEntity);

                                LockControls();
                            }
                            else
                            {
                                MessageBox.Show("This item is already not active/saved!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            }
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
            return "Created by :  " + VetRecordModel.CreatedByUsername + "  " + VetRecordModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + VetRecordModel.UpdatedByUsername + "  " + VetRecordModel.UpdatedDateTime;
        }
    }
}
