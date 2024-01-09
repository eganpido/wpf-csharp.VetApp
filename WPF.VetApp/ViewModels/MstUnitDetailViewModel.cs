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
    public class MstUnitDetailViewModel : ViewModelBase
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
        private MstUnitRepository unitRepository;
        private SysCurrentRepository sysCurrentRepository;
        public MstUnitModel UnitModel { get; set; }
        private ICommand unlockCommand;
        private ICommand lockCommand;
        AuditTrail auditTrail;
        private string oldRecord;
        public MstUnitDetailViewModel(int id)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("MstUnitDetailView");
            _id = id;
            unitRepository = new MstUnitRepository();
            sysCurrentRepository = new SysCurrentRepository();
            UnitModel = new MstUnitModel();
            auditTrail = new AuditTrail();
            if (_id != 0)
            {
                GetUnit(_id);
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
        public void GetUnit(int id)
        {
            var edit = unitRepository.Get(id);
            UnitModel = new MstUnitModel();
            UnitModel.Id = edit.Id;
            UnitModel.Unit = edit.Unit;
            UnitModel.IsLocked = edit.IsLocked;
            UnitModel.CreatedById = edit.CreatedById;
            UnitModel.CreatedByUsername = edit.CreatedByUsername;
            UnitModel.CreatedDateTime = edit.CreatedDateTime;
            UnitModel.UpdatedById = edit.UpdatedById;
            UnitModel.UpdatedByUsername = edit.UpdatedByUsername;
            UnitModel.UpdatedDateTime = edit.UpdatedDateTime;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();

            oldRecord = auditTrail.GetObjectString(UnitModel);
        }
        public void LockControls()
        {
            if (UnitModel.IsLocked == true)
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
                oldRecord = auditTrail.GetObjectString(UnitModel);

                UnitModel.IsLocked = false;
                UnitModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                UnitModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                UnitModel.UpdatedDateTime = DateTime.Now;
                CreatedBy = SetCreatedBy();
                UpdatedBy = SetUpdatedBy();
                unitRepository.UpdateIsLocked(UnitModel.Id);

                string newRecord = auditTrail.GetObjectString(UnitModel);
                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "MstUnit",
                    FormInformation = "MstUnitDetailView",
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
                    if (UnitModel.Unit != null)
                    {
                        UnitModel.IsLocked = true;
                        UnitModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        UnitModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        UnitModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        unitRepository.UpdateRecord(UnitModel);

                        string newRecord = auditTrail.GetObjectString(UnitModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "MstUnit",
                            FormInformation = "MstUnitDetailView",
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
                    if (UnitModel.Unit != null)
                    {
                        UnitModel.IsLocked = true;
                        UnitModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        UnitModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        UnitModel.CreatedDateTime = DateTime.Now;
                        UnitModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        UnitModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        UnitModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        _id = unitRepository.AddRecord(UnitModel);
                        UnitModel.Id = _id;

                        string newRecord = auditTrail.GetObjectString(UnitModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "MstUnit",
                            FormInformation = "MstUnitDetailView",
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
            return "Created by :  " + UnitModel.CreatedByUsername + "  " + UnitModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + UnitModel.UpdatedByUsername + "  " + UnitModel.UpdatedDateTime;
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().CompanyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().ProgramVersion;
        }
    }
}
