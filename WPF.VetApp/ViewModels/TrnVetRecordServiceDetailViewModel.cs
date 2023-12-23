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
    public class TrnVetRecordServiceDetailViewModel : ViewModelBase
    {
        public int formId;
        public bool proceed;
        public UserRights userRights;
        private string createdBy;
        private string updatedBy;
        private string companyName;
        private string programVersion;
        public int _id;
        public int _vrId;
        public TrnVetRecordServiceDetailView trnVetRecordServiceDetailView;
        private TrnVetRecordServiceRepository serviceRepository;
        private SysCurrentRepository sysCurrentRepository;
        AuditTrail auditTrail;
        private string oldRecord;
        public TrnVetRecordServiceModel ServiceModel { get; set; }
        private ICommand saveCommand;
        public TrnVetRecordServiceDetailViewModel(int id, int vrId, TrnVetRecordServiceDetailView serviceDetailView)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("TrnVetRecordServiceDetailView");
            _id = id;
            _vrId = vrId;
            trnVetRecordServiceDetailView = serviceDetailView;
            serviceRepository = new TrnVetRecordServiceRepository();
            sysCurrentRepository = new SysCurrentRepository();
            ServiceModel = new TrnVetRecordServiceModel();
            auditTrail = new AuditTrail();
            if (_id != 0)
            {
                GetService(_id);
            }
            else
            {
                ServiceModel.ServiceDate = DateTime.Now.ToShortDateString();
                ServiceModel.Activity = "NA";
                ServiceModel.ScheduleDate = DateTime.Now.ToShortDateString();
            }
            SetCurrent();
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
        public ICommand SaveCommand
        {
            get
            {
                if (saveCommand == null)
                    saveCommand = new RelayCommand(param => Save(), null);

                return saveCommand;
            }
        }
        public void GetService(int id)
        {
            var edit = serviceRepository.Get(id);
            ServiceModel = new TrnVetRecordServiceModel();
            ServiceModel.Id = edit.Id;
            ServiceModel.VRId = edit.VRId;
            ServiceModel.ServiceDate = edit.ServiceDate;
            ServiceModel.Activity = edit.Activity;
            ServiceModel.ScheduleDate = edit.ScheduleDate;
            ServiceModel.CreatedById = edit.CreatedById;
            ServiceModel.CreatedByUsername = edit.CreatedByUsername;
            ServiceModel.CreatedDateTime = edit.CreatedDateTime;
            ServiceModel.UpdatedById = edit.UpdatedById;
            ServiceModel.UpdatedByUsername = edit.UpdatedByUsername;
            ServiceModel.UpdatedDateTime = edit.UpdatedDateTime;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();

            oldRecord = auditTrail.GetObjectString(ServiceModel);
        }
        private void Save()
        {
            proceed = userRights.CanSave(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                if (_id != 0)
                {
                    if (ServiceModel.ServiceDate != null
                      && ServiceModel.Activity != ""
                      && ServiceModel.ScheduleDate != null)
                    {
                        ServiceModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        ServiceModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        ServiceModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        serviceRepository.UpdateRecord(ServiceModel);

                        trnVetRecordServiceDetailView.Close();

                        string newRecord = auditTrail.GetObjectString(ServiceModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "TrnVetRecordService",
                            FormInformation = "TrnVetRecordServiceDetailView",
                            ActionInformation = "Save",
                            PreviousRecordInformation = oldRecord,
                            NewRecordInformation = newRecord,
                        };
                        auditTrail.AddRecord(auditEntity);
                    }
                    else
                    {
                        MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    if (ServiceModel.ServiceDate != null
                      && ServiceModel.Activity != ""
                      && ServiceModel.ScheduleDate != null)
                    {
                        ServiceModel.VRId = _vrId;
                        ServiceModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        ServiceModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        ServiceModel.CreatedDateTime = DateTime.Now;
                        ServiceModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        ServiceModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        ServiceModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        serviceRepository.AddRecord(ServiceModel);

                        trnVetRecordServiceDetailView.Close();

                        string newRecord = auditTrail.GetObjectString(ServiceModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "TrnVetRecordService",
                            FormInformation = "TrnVetRecordServiceDetailView",
                            ActionInformation = "Save",
                            PreviousRecordInformation = "NA",
                            NewRecordInformation = newRecord,
                        };
                        auditTrail.AddRecord(auditEntity);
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
        public string SetCreatedBy()
        {
            return "Created by :  " + ServiceModel.CreatedByUsername + "  " + ServiceModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + ServiceModel.UpdatedByUsername + "  " + ServiceModel.UpdatedDateTime;
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().companyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().programVersion;
        }
    }
}
