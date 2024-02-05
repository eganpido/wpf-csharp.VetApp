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
    public class TrnVetRecordPrescriptionListSelectReturnDateDoctorViewModel : ViewModelBase
    {
        public int formId;
        public bool proceed;
        public UserRights userRights;
        private string companyName;
        private string programVersion;
        public int _vrId;
        private MstDoctorRepository doctorRepository;
        private TrnVetRecordRepository vetRecordRepository;
        private SysCurrentRepository sysCurrentRepository;
        AuditTrail auditTrail;
        public TrnVetRecordPrescriptionListSelectReturnDateDoctorView trnVetRecordPrescriptionListSelectReturnDateDoctorView;
        public TrnVetRecordPrescriptionViewModel trnVetRecordPrescriptionViewModel;
        private string oldRecord;
        public TrnVetRecordModel VetRecordModel { get; set; }
        private ICommand saveCommand;
        public TrnVetRecordPrescriptionListSelectReturnDateDoctorViewModel(int vrId, TrnVetRecordPrescriptionListSelectReturnDateDoctorView vetRecordPrescriptionListSelectReturnDateDoctorView, TrnVetRecordPrescriptionViewModel vetRecordPrescriptionViewModel)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("TrnVetRecordPrescriptionListSelectReturnDateDoctorView");
            _vrId = vrId;
            doctorRepository = new MstDoctorRepository();
            vetRecordRepository = new TrnVetRecordRepository();
            sysCurrentRepository = new SysCurrentRepository();
            VetRecordModel = new TrnVetRecordModel();
            trnVetRecordPrescriptionListSelectReturnDateDoctorView = vetRecordPrescriptionListSelectReturnDateDoctorView;
            trnVetRecordPrescriptionViewModel = vetRecordPrescriptionViewModel;
            auditTrail = new AuditTrail();
            GetVetRecord(_vrId);
            GetDoctorList();
            SetCurrent();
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
        public ICommand SaveCommand
        {
            get
            {
                if (saveCommand == null)
                    saveCommand = new RelayCommand(param => Save(), null);

                return saveCommand;
            }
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
        public void GetVetRecord(int id)
        {
            var edit = vetRecordRepository.Get(id);
            VetRecordModel = new TrnVetRecordModel();
            VetRecordModel.Id = edit.Id;
            VetRecordModel.ReturnOn = edit.ReturnOn;
            VetRecordModel.DoctorId = edit.DoctorId;
            VetRecordModel.Doctor = edit.Doctor;

            oldRecord = auditTrail.GetObjectString(VetRecordModel);
        }
        private void Save()
        {
            proceed = userRights.CanSave(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                vetRecordRepository.UpdateRecordReturnDateDoctor(VetRecordModel);

                trnVetRecordPrescriptionViewModel.ReturnOn = VetRecordModel.ReturnOn;
                string doctor = vetRecordRepository.Get(VetRecordModel.Id).Doctor;
                trnVetRecordPrescriptionViewModel.Doctor = doctor;
                trnVetRecordPrescriptionListSelectReturnDateDoctorView.Close();

                string newRecord = auditTrail.GetObjectString(VetRecordModel);
                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "TrnVetRecord",
                    FormInformation = "TrnVetRecordPrescriptionListSelectReturnDateDoctorView",
                    ActionInformation = "Save Return Date / Doctor",
                    PreviousRecordInformation = oldRecord,
                    NewRecordInformation = newRecord,
                };
                auditTrail.AddRecord(auditEntity);
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().companyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().programVersion;
        }
    }
}
