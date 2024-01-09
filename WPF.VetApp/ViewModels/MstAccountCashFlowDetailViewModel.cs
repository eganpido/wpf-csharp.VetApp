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
    public class MstAccountCashFlowDetailViewModel : ViewModelBase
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
        private MstAccountCashFlowRepository accountCashFlowRepository;
        private SysCurrentRepository sysCurrentRepository;
        public MstAccountCashFlowModel AccountCashFlowModel { get; set; }
        private ICommand unlockCommand;
        private ICommand lockCommand;
        AuditTrail auditTrail;
        private string oldRecord;
        public MstAccountCashFlowDetailViewModel(int id)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("MstAccountCashFlowDetailView");
            _id = id;
            accountCashFlowRepository = new MstAccountCashFlowRepository();
            sysCurrentRepository = new SysCurrentRepository();
            AccountCashFlowModel = new MstAccountCashFlowModel();
            auditTrail = new AuditTrail();
            if (_id != 0)
            {
                GetAccountCashFlow(_id);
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
        public void GetAccountCashFlow(int id)
        {
            var edit = accountCashFlowRepository.Get(id);
            AccountCashFlowModel = new MstAccountCashFlowModel();
            AccountCashFlowModel.Id = edit.Id;
            AccountCashFlowModel.AccountCashFlowCode = edit.AccountCashFlowCode;
            AccountCashFlowModel.AccountCashFlow = edit.AccountCashFlow;
            AccountCashFlowModel.IsLocked = edit.IsLocked;
            AccountCashFlowModel.CreatedById = edit.CreatedById;
            AccountCashFlowModel.CreatedByUsername = edit.CreatedByUsername;
            AccountCashFlowModel.CreatedDateTime = edit.CreatedDateTime;
            AccountCashFlowModel.UpdatedById = edit.UpdatedById;
            AccountCashFlowModel.UpdatedByUsername = edit.UpdatedByUsername;
            AccountCashFlowModel.UpdatedDateTime = edit.UpdatedDateTime;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();

            oldRecord = auditTrail.GetObjectString(AccountCashFlowModel);
        }
        public void LockControls()
        {
            if (AccountCashFlowModel.IsLocked == true)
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

                oldRecord = auditTrail.GetObjectString(AccountCashFlowModel);

                AccountCashFlowModel.IsLocked = false;
                AccountCashFlowModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                AccountCashFlowModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                AccountCashFlowModel.UpdatedDateTime = DateTime.Now;
                CreatedBy = SetCreatedBy();
                UpdatedBy = SetUpdatedBy();
                accountCashFlowRepository.UpdateIsLocked(AccountCashFlowModel.Id);

                string newRecord = auditTrail.GetObjectString(AccountCashFlowModel);
                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "MstAccountCashFlow",
                    FormInformation = "MstAccountCashFlowDetailView",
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
                    if (AccountCashFlowModel.AccountCashFlowCode != null
                      && AccountCashFlowModel.AccountCashFlow != null)
                    {
                        AccountCashFlowModel.IsLocked = true;
                        AccountCashFlowModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        AccountCashFlowModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        AccountCashFlowModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        accountCashFlowRepository.UpdateRecord(AccountCashFlowModel);

                        string newRecord = auditTrail.GetObjectString(AccountCashFlowModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "MstAccountCashFlow",
                            FormInformation = "MstAccountCashFlowDetailView",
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
                    if (AccountCashFlowModel.AccountCashFlowCode != null
                      && AccountCashFlowModel.AccountCashFlow != null)
                    {
                        AccountCashFlowModel.IsLocked = true;
                        AccountCashFlowModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        AccountCashFlowModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        AccountCashFlowModel.CreatedDateTime = DateTime.Now;
                        AccountCashFlowModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        AccountCashFlowModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        AccountCashFlowModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        _id = accountCashFlowRepository.AddRecord(AccountCashFlowModel);
                        AccountCashFlowModel.Id = _id;

                        string newRecord = auditTrail.GetObjectString(AccountCashFlowModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "MstAccountCashFlow",
                            FormInformation = "MstAccountCashFlowDetailView",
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
            return "Created by :  " + AccountCashFlowModel.CreatedByUsername + "  " + AccountCashFlowModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + AccountCashFlowModel.UpdatedByUsername + "  " + AccountCashFlowModel.UpdatedDateTime;
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().CompanyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().ProgramVersion;
        }
    }
}
