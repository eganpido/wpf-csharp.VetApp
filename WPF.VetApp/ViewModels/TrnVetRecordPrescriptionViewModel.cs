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
using WPF.VetApp.Reports;
using WPF.VetApp.Views;

namespace WPF.VetApp.ViewModels
{
    public class TrnVetRecordPrescriptionViewModel : ViewModelBase
    {
        public int formId;
        public bool proceed;
        public UserRights userRights;
        public int _vrId;
        private TrnVetRecordPrescriptionRepository prescriptionRepository;
        private TrnVetRecordRepository vetRecordRepository;
        private SysCurrentRepository sysCurrentRepository;
        private ICommand selectionChangedCommand;
        private ICommand editCommand;
        private ICommand addCommand;
        private ICommand deleteCommand;
        private ICommand selectReturnDateDoctorCommand;
        private ICommand previewCommand;
        AuditTrail auditTrail;
        public TrnVetRecordPrescriptionModel PrescriptionModel { get; set; }
        public TrnVetRecordModel VetRecordModel { get; set; }
        public TrnVetRecordPrescriptionViewModel(int vrId)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("TrnVetRecordPrescriptionListView");
            _vrId = vrId;
            auditTrail = new AuditTrail();
            prescriptionRepository = new TrnVetRecordPrescriptionRepository();
            vetRecordRepository = new TrnVetRecordRepository();
            sysCurrentRepository = new SysCurrentRepository();
            PrescriptionModel = new TrnVetRecordPrescriptionModel();
            VetRecordModel = new TrnVetRecordModel();
            YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
            GetPrescriptionList(_vrId);
            GetVetRecord(_vrId);
            ReturnOn = VetRecordModel.ReturnOn;
            Doctor = VetRecordModel.Doctor;
        }
        public ICommand SelectionChangedCommand
        {
            get
            {
                if (selectionChangedCommand == null)
                    selectionChangedCommand = new RelayCommand(param => GetSelectedPrescription((int)param), null);

                return selectionChangedCommand;
            }
        }
        public ICommand EditCommand
        {
            get
            {
                if (editCommand == null)
                    editCommand = new RelayCommand(param => ViewSelectedPrescription((int)param), null);

                return editCommand;
            }
        }
        public ICommand DeleteCommand
        {
            get
            {
                if (deleteCommand == null)
                    deleteCommand = new RelayCommand(param => DeleteSelectedPrescription((int)param), null);

                return deleteCommand;
            }
        }
        public ICommand AddCommand
        {
            get
            {
                if (addCommand == null)
                    addCommand = new RelayCommand(param => ViewAddPrescription(), null);

                return addCommand;
            }
        }
        public ICommand SelectReturnDateDoctorCommand
        {
            get
            {
                if (selectReturnDateDoctorCommand == null)
                    selectReturnDateDoctorCommand = new RelayCommand(param => ViewSelectReturnDateDoctor(), null);

                return selectReturnDateDoctorCommand;
            }
        }
        public ICommand PreviewCommand
        {
            get
            {
                if (previewCommand == null)
                    previewCommand = new RelayCommand(param => Print(), null);

                return previewCommand;
            }
        }
        public DateTime? returnOn;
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
        public string doctor;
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
        public void GetVetRecord(int vrId)
        {
            VetRecordModel = new TrnVetRecordModel();
            var data = vetRecordRepository.Get(vrId);
            VetRecordModel.ReturnOn = data.ReturnOn;
            VetRecordModel.Doctor = data.Doctor;
        }
        public void GetPrescriptionList(int vrId)
        {
            PrescriptionModel.VetRecordPrescriptions = new ObservableCollection<TrnVetRecordPrescriptionModel>();
            prescriptionRepository.GetAll(vrId).ForEach(data => PrescriptionModel.VetRecordPrescriptions.Add(new TrnVetRecordPrescriptionModel()
            {
                Id = data.Id,
                ItemId = data.ItemId,
                Item = data.Item,
                Quantity = data.Quantity,
                Price = data.Price,
                Remarks = data.Remarks,
                CreatedById = data.CreatedById,
                CreatedDateTime = data.CreatedDateTime,
                UpdatedById = data.UpdatedById,
                UpdatedDateTime = data.UpdatedDateTime,
                PrescriptionDate = data.PrescriptionDate,
                SortNumber = data.SortNumber
            }));
        }
        public void GetSelectedPrescription(int id)
        {
            var selected = prescriptionRepository.Get(id);
            PrescriptionModel.SelectedVetRecordPrescription = new TrnVetRecordPrescriptionModel();
            PrescriptionModel.SelectedVetRecordPrescription.Id = selected.Id;
            PrescriptionModel.SelectedVetRecordPrescription.ItemId = selected.ItemId;
            PrescriptionModel.SelectedVetRecordPrescription.Item = selected.Item;
            PrescriptionModel.SelectedVetRecordPrescription.Quantity = selected.Quantity;
            PrescriptionModel.SelectedVetRecordPrescription.Price = selected.Price;
            PrescriptionModel.SelectedVetRecordPrescription.Remarks = selected.Remarks;
            PrescriptionModel.SelectedVetRecordPrescription.CreatedById = selected.CreatedById;
            PrescriptionModel.SelectedVetRecordPrescription.CreatedByUsername = selected.CreatedByUsername;
            PrescriptionModel.SelectedVetRecordPrescription.CreatedDateTime = selected.CreatedDateTime;
            PrescriptionModel.SelectedVetRecordPrescription.UpdatedById = selected.UpdatedById;
            PrescriptionModel.SelectedVetRecordPrescription.UpdatedByUsername = selected.UpdatedByUsername;
            PrescriptionModel.SelectedVetRecordPrescription.UpdatedDateTime = selected.UpdatedDateTime;
            PrescriptionModel.SelectedVetRecordPrescription.PrescriptionDate = selected.PrescriptionDate;
            PrescriptionModel.SelectedVetRecordPrescription.SortNumber = selected.SortNumber;
        }
        private void ViewSelectReturnDateDoctor()
        {
            proceed = userRights.CanEdit(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                TrnVetRecordPrescriptionListSelectReturnDateDoctorView trnVetRecordPrescriptionListSelectReturnDateDoctorView = new TrnVetRecordPrescriptionListSelectReturnDateDoctorView(_vrId, this);
                trnVetRecordPrescriptionListSelectReturnDateDoctorView.Closed += (ss, ee) =>
                {
                    PrescriptionModel.SelectedVetRecordPrescription = null;
                };
                trnVetRecordPrescriptionListSelectReturnDateDoctorView.ShowDialog();
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ViewSelectedPrescription(int id)
        {
            proceed = userRights.CanEdit(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                TrnVetRecordPrescriptionDetailView trnVetRecordPrescriptionDetailView = new TrnVetRecordPrescriptionDetailView(id, _vrId);
                trnVetRecordPrescriptionDetailView.Closed += (ss, ee) =>
                {
                    GetPrescriptionList(_vrId);
                    PrescriptionModel.SelectedVetRecordPrescription = null;
                };
                trnVetRecordPrescriptionDetailView.ShowDialog();
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void DeleteSelectedPrescription(int id)
        {
            proceed = userRights.CanDelete(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                if (YesNoDialog("Delete record?", "Delete"))
                {
                    prescriptionRepository.DeleteRecord(id);
                    GetPrescriptionList(_vrId);

                    string oldRecord = auditTrail.GetObjectString(PrescriptionModel.SelectedVetRecordPrescription);
                    SysAuditTrailModel auditEntity = new SysAuditTrailModel
                    {
                        UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                        Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                        AuditDateTime = DateTime.Now,
                        TableInformation = "TrnVetRecordPrescription",
                        FormInformation = "TrnVetRecordPrescriptionListView",
                        ActionInformation = "Delete Prescription",
                        PreviousRecordInformation = oldRecord,
                        NewRecordInformation = "NA",
                    };
                    auditTrail.AddRecord(auditEntity);

                    PrescriptionModel.SelectedVetRecordPrescription = null;
                }
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ViewAddPrescription()
        {
            proceed = userRights.CanAdd(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                TrnVetRecordPrescriptionDetailView trnVetRecordPrescriptionDetailView = new TrnVetRecordPrescriptionDetailView(0, _vrId);
                trnVetRecordPrescriptionDetailView.Closed += (ss, ee) =>
                {
                    GetPrescriptionList(_vrId);
                    PrescriptionModel.SelectedVetRecordPrescription = null;
                };
                trnVetRecordPrescriptionDetailView.ShowDialog();

                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "TrnVetRecordPrescription",
                    FormInformation = "TrnVetRecordPrescriptionListView",
                    ActionInformation = "Delete Prescription",
                    PreviousRecordInformation = "NA",
                    NewRecordInformation = "NA",
                };
                auditTrail.AddRecord(auditEntity);
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void Print()
        {
            proceed = userRights.CanPrint(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                new RepPrescriptionPrintOut(_vrId);

                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "TrnVetRecordPrescription",
                    FormInformation = "TrnVetRecordPrescriptionListView",
                    ActionInformation = "Print Prescription",
                    PreviousRecordInformation = "NA",
                    NewRecordInformation = "NA",
                };
                auditTrail.AddRecord(auditEntity);
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
