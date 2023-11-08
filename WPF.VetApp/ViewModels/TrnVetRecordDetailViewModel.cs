using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WPF.VetApp.DataAccess;
using WPF.VetApp.Models;
using WPF.VetApp.Views;

namespace WPF.VetApp.ViewModels
{
    public class TrnVetRecordDetailViewModel : ViewModelBase
    {
        private bool canSave;
        private bool canEdit;
        private bool enableInputs;
        private string createdBy;
        private string updatedBy;
        private string companyName;
        private string programVersion;
        public int _id;
        private TrnVetRecordRepository vetRecordRepository;
        private MstCustomerRepository customerRepository;
        private MstCustomerPetRepository petRepository;
        private MstDoctorRepository doctorRepository;
        private SysCurrentRepository sysCurrentRepository;
        public TrnVetRecordModel VetRecordModel { get; set; }
        private ICommand editCommand;
        private ICommand saveCommand;
        private ICommand customerSelectectionChangeCommand;
        private ICommand viewPrescriptionCommand;
        private ICommand viewServiceCommand;
        private ICommand viewAttachmentCommand;
        public TrnVetRecordDetailViewModel(int id)
        {
            _id = id;
            vetRecordRepository = new TrnVetRecordRepository();
            customerRepository = new MstCustomerRepository();
            petRepository = new MstCustomerPetRepository();
            doctorRepository = new MstDoctorRepository();
            sysCurrentRepository = new SysCurrentRepository();
            VetRecordModel = new TrnVetRecordModel();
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
            SetCurrent();
        }
        public bool CanSave
        {
            get
            {
                return canSave;
            }
            set
            {
                canSave = value;
                OnPropertyChanged("CanSave");
            }
        }
        public bool CanEdit
        {
            get
            {
                return canEdit;
            }
            set
            {
                canEdit = value;
                OnPropertyChanged("CanEdit");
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
        public ICommand EditCommand
        {
            get
            {
                if (editCommand == null)
                    editCommand = new RelayCommand(param => Unlock(), null);

                return editCommand;
            }
        }
        public ICommand SaveCommand
        {
            get
            {
                if (saveCommand == null)
                    saveCommand = new RelayCommand(param => Lock(), null);

                return saveCommand;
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
        public ICommand ViewPrescriptionCommand
        {
            get
            {
                if (viewPrescriptionCommand == null)
                    viewPrescriptionCommand = new RelayCommand(param => ViewPrescriptionList(), null);

                return viewPrescriptionCommand;
            }
        }
        public ICommand ViewServiceCommand
        {
            get
            {
                if (viewServiceCommand == null)
                    viewServiceCommand = new RelayCommand(param => ViewServiceList(), null);

                return viewServiceCommand;
            }
        }
        public ICommand ViewAttachmentCommand
        {
            get
            {
                if (viewAttachmentCommand == null)
                    viewAttachmentCommand = new RelayCommand(param => ViewAttachmentList(), null);

                return viewAttachmentCommand;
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
                CanSave = false;
                CanEdit = true;
                EnableInputs = false;
            }
            else
            {
                CanSave = true;
                CanEdit = false;
                EnableInputs = true;
            }
        }
        private void Unlock()
        {
            VetRecordModel.IsPrinted = false;
            VetRecordModel.IsLocked = false;
            VetRecordModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
            VetRecordModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
            VetRecordModel.UpdatedDateTime = DateTime.Now;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();
            vetRecordRepository.UpdateIsLocked(VetRecordModel.Id);
            LockControls();
        }
        private void Lock()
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
                        vetRecordRepository.AddRecord(VetRecordModel);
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
        public string SetCreatedBy()
        {
            return "Created by :  " + VetRecordModel.CreatedByUsername + "  " + VetRecordModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + VetRecordModel.UpdatedByUsername + "  " + VetRecordModel.UpdatedDateTime;
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().companyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().programVersion;
        }
        private void ViewPrescriptionList()
        {
            if (VetRecordModel.Id != 0)
            {
                TrnVetRecordPrescriptionListView trnVetRecordPrescriptionListView = new TrnVetRecordPrescriptionListView(VetRecordModel.Id);
                trnVetRecordPrescriptionListView.Show();
            }
        }
        private void ViewServiceList()
        {
            if (VetRecordModel.Id != 0)
            {
                TrnVetRecordServiceListView trnVetRecordServiceListView = new TrnVetRecordServiceListView(VetRecordModel.Id);
                trnVetRecordServiceListView.Show();
            }
        }
        private void ViewAttachmentList()
        {
            if (VetRecordModel.Id != 0)
            {
                TrnVetRecordAttachmentListView trnVetRecordAttachmentListView = new TrnVetRecordAttachmentListView(VetRecordModel.Id);
                trnVetRecordAttachmentListView.Show();
            }
        }
    }
}
