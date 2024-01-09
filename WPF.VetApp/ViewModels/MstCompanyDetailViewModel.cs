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

namespace WPF.VetApp.ViewModels
{
    public class MstCompanyDetailViewModel : ViewModelBase
    {
        public int formId;
        public bool proceed;
        public UserRights userRights;
        private ICommand unlockCommand;
        private ICommand lockCommand;
        private MstCompanyRepository companyRepository;
        private SysCurrentRepository syscurrentrepository;
        public MstCompanyModel CompanyModel { get; set; }
        private bool canLock;
        private bool canUnlock;
        private bool enableInputs;
        private string createdBy;
        private string updatedBy;
        private string companyName;
        private string programVersion;
        public int _id;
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

        public MstCompanyDetailViewModel(int id)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("MstCompanyDetailView");
            _id = id;
            companyRepository = new MstCompanyRepository();
            syscurrentrepository = new SysCurrentRepository();
            CompanyModel = new MstCompanyModel();
            auditTrail = new AuditTrail();
            if (_id != 0)
            {
                GetCompany(_id);
            }
            else
            {
                CompanyModel.Company = "NA";
                CompanyModel.Address = "NA";
                CompanyModel.ContactNumber = "NA";
                CompanyModel.TaxNumber = "NA";
            }
            LockControls();
            SetCurrent();
        }
        public void GetCompany(int id)
        {
            var edit = companyRepository.Get(id);
            CompanyModel = new MstCompanyModel();
            CompanyModel.Id = edit.Id;
            CompanyModel.Company = edit.Company;
            CompanyModel.Address = edit.Address;
            CompanyModel.ContactNumber = edit.ContactNumber;
            CompanyModel.TaxNumber = edit.TaxNumber;
            CompanyModel.IsLocked = edit.IsLocked;
            CompanyModel.CreatedById = edit.CreatedById;
            CompanyModel.CreatedByUsername = edit.CreatedByUsername;
            CompanyModel.CreatedDateTime = edit.CreatedDateTime;
            CompanyModel.UpdatedById = edit.UpdatedById;
            CompanyModel.UpdatedByUsername = edit.UpdatedByUsername;
            CompanyModel.UpdatedDateTime = edit.UpdatedDateTime;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();

            oldRecord = auditTrail.GetObjectString(CompanyModel);
        }
        public void LockControls()
        {
            if (CompanyModel.IsLocked == true)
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
                oldRecord = auditTrail.GetObjectString(CompanyModel);

                CompanyModel.IsLocked = false;
                CompanyModel.UpdatedById = syscurrentrepository.GetCurrentSettings().CurrentUserId;
                CompanyModel.UpdatedByUsername = syscurrentrepository.GetCurrentSettings().CurrentUserName;
                CompanyModel.UpdatedDateTime = DateTime.Now;
                CreatedBy = SetCreatedBy();
                UpdatedBy = SetUpdatedBy();
                companyRepository.UpdateIsLocked(CompanyModel.Id);

                string newRecord = auditTrail.GetObjectString(CompanyModel);
                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = syscurrentrepository.GetCurrentSettings().CurrentUserId,
                    Username = syscurrentrepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "MstCompany",
                    FormInformation = "MstCompanyDetailView",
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
            proceed = userRights.CanLock(syscurrentrepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                if (_id != 0)
                {
                    if (CompanyModel.Company != null
                      && CompanyModel.Address != null
                      && CompanyModel.ContactNumber != null
                      && CompanyModel.TaxNumber != null)
                    {
                        CompanyModel.IsLocked = true;
                        CompanyModel.UpdatedById = syscurrentrepository.GetCurrentSettings().CurrentUserId;
                        CompanyModel.UpdatedByUsername = syscurrentrepository.GetCurrentSettings().CurrentUserName;
                        CompanyModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        companyRepository.UpdateRecord(CompanyModel);

                        string newRecord = auditTrail.GetObjectString(CompanyModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = syscurrentrepository.GetCurrentSettings().CurrentUserId,
                            Username = syscurrentrepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "MstCompany",
                            FormInformation = "MstCompanyDetailView",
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
                    if (CompanyModel.Company != null
                      && CompanyModel.Address != null
                      && CompanyModel.ContactNumber != null
                      && CompanyModel.TaxNumber != null)
                    {
                        CompanyModel.IsLocked = true;
                        CompanyModel.CreatedById = syscurrentrepository.GetCurrentSettings().CurrentUserId;
                        CompanyModel.CreatedByUsername = syscurrentrepository.GetCurrentSettings().CurrentUserName;
                        CompanyModel.CreatedDateTime = DateTime.Now;
                        CompanyModel.UpdatedById = syscurrentrepository.GetCurrentSettings().CurrentUserId;
                        CompanyModel.UpdatedByUsername = syscurrentrepository.GetCurrentSettings().CurrentUserName;
                        CompanyModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        _id = companyRepository.AddRecord(CompanyModel);
                        CompanyModel.Id = _id;

                        string newRecord = auditTrail.GetObjectString(CompanyModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = syscurrentrepository.GetCurrentSettings().CurrentUserId,
                            Username = syscurrentrepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "MstCompany",
                            FormInformation = "MstCompanyDetailView",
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
        public string SetCreatedBy()
        {
            return "Created by :  " + CompanyModel.CreatedByUsername + "  " + CompanyModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + CompanyModel.UpdatedByUsername + "  " + CompanyModel.UpdatedDateTime;
        }
        public void SetCurrent()
        {
            CompanyName = syscurrentrepository.GetCurrentSettings().CompanyName;
            ProgramVersion = syscurrentrepository.GetCurrentSettings().ProgramVersion;
        }
    }
}
