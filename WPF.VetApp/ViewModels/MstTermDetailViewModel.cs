using System;
using System.Collections.Generic;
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
    public class MstTermDetailViewModel : ViewModelBase
    {
        public int formId;
        public bool proceed;
        public UserRights userRights;
        private bool canLock;
        private bool canUnlock;
        private bool enableInputs;
        private string createdBy;
        private string updatedBy;
        private string companyName;
        private string programVersion;
        public int _id;
        private MstTermRepository termRepository;
        private SysCurrentRepository sysCurrentRepository;
        public MstTermModel TermModel { get; set; }
        private ICommand unlockCommand;
        private ICommand lockCommand;
        AuditTrail auditTrail;
        private string oldRecord;
        public MstTermDetailViewModel(int id)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("MstTermDetailView");
            _id = id;
            termRepository = new MstTermRepository();
            sysCurrentRepository = new SysCurrentRepository();
            TermModel = new MstTermModel();
            auditTrail = new AuditTrail();
            if (_id != 0)
            {
                GetTerm(_id);
            }
            else
            {
                TermModel.Term = "NA";
                TermModel.NumberOfDays = 0;
            }
            LockControls();
            SetCurrent();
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
        public void GetTerm(int id)
        {
            var edit = termRepository.Get(id);
            TermModel = new MstTermModel();
            TermModel.Id = edit.Id;
            TermModel.Term = edit.Term;
            TermModel.NumberOfDays = edit.NumberOfDays;
            TermModel.IsLocked = edit.IsLocked;
            TermModel.CreatedById = edit.CreatedById;
            TermModel.CreatedByUsername = edit.CreatedByUsername;
            TermModel.CreatedDateTime = edit.CreatedDateTime;
            TermModel.UpdatedById = edit.UpdatedById;
            TermModel.UpdatedByUsername = edit.UpdatedByUsername;
            TermModel.UpdatedDateTime = edit.UpdatedDateTime;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();

            oldRecord = auditTrail.GetObjectString(TermModel);
        }
        public void LockControls()
        {
            if (TermModel.IsLocked == true)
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
                oldRecord = auditTrail.GetObjectString(TermModel);

                TermModel.IsLocked = false;
                TermModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                TermModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                TermModel.UpdatedDateTime = DateTime.Now;
                CreatedBy = SetCreatedBy();
                UpdatedBy = SetUpdatedBy();
                termRepository.UpdateIsLocked(TermModel.Id);

                string newRecord = auditTrail.GetObjectString(TermModel);
                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "MstTerm",
                    FormInformation = "MstTermDetailView",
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
            proceed = userRights.CanLock(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                if (_id != 0)
                {
                    if (TermModel.Term != null)
                    {
                        TermModel.IsLocked = true;
                        TermModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        TermModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        TermModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        termRepository.UpdateRecord(TermModel);

                        string newRecord = auditTrail.GetObjectString(TermModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "MstTerm",
                            FormInformation = "MstTermDetailView",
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
                    if (TermModel.Term != null)
                    {
                        TermModel.IsLocked = true;
                        TermModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        TermModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        TermModel.CreatedDateTime = DateTime.Now;
                        TermModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        TermModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        TermModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        _id = termRepository.AddRecord(TermModel);
                        TermModel.Id = _id;

                        string newRecord = auditTrail.GetObjectString(TermModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "MstTerm",
                            FormInformation = "MstTermDetailView",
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
            return "Created by :  " + TermModel.CreatedByUsername + "  " + TermModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + TermModel.UpdatedByUsername + "  " + TermModel.UpdatedDateTime;
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().CompanyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().ProgramVersion;
        }
    }
}
