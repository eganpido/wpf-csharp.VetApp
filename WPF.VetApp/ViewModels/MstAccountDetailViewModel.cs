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
    public class MstAccountDetailViewModel : ViewModelBase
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
        private MstAccountRepository accountRepository;
        private MstAccountTypeRepository accountTypeRepository;
        private MstAccountCashFlowRepository accountCashFlowRepository;
        private SysCurrentRepository sysCurrentRepository;
        public MstAccountModel AccountModel { get; set; }
        private ICommand unlockCommand;
        private ICommand lockCommand;
        AuditTrail auditTrail;
        private string oldRecord;
        public MstAccountDetailViewModel(int id)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("MstAccountDetailView");
            _id = id;
            accountRepository = new MstAccountRepository();
            accountTypeRepository = new MstAccountTypeRepository();
            accountCashFlowRepository = new MstAccountCashFlowRepository();
            sysCurrentRepository = new SysCurrentRepository();
            AccountModel = new MstAccountModel();
            auditTrail = new AuditTrail();
            if (_id != 0)
            {
                GetAccount(_id);
            }
            SetDropdown();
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
        public void GetAccount(int id)
        {
            var edit = accountRepository.Get(id);
            AccountModel = new MstAccountModel();
            AccountModel.Id = edit.Id;
            AccountModel.AccountCode = edit.AccountCode;
            AccountModel.Account = edit.Account;
            AccountModel.AccountTypeId = edit.AccountTypeId;
            AccountModel.AccountType = edit.AccountType;
            AccountModel.AccountCashFlowId = edit.AccountCashFlowId;
            AccountModel.AccountCashFlow = edit.AccountCashFlow;
            AccountModel.IsLocked = edit.IsLocked;
            AccountModel.CreatedById = edit.CreatedById;
            AccountModel.CreatedByUsername = edit.CreatedByUsername;
            AccountModel.CreatedDateTime = edit.CreatedDateTime;
            AccountModel.UpdatedById = edit.UpdatedById;
            AccountModel.UpdatedByUsername = edit.UpdatedByUsername;
            AccountModel.UpdatedDateTime = edit.UpdatedDateTime;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();

            oldRecord = auditTrail.GetObjectString(AccountModel);
        }
        public void GetAccountTypeList()
        {
            AccountModel.AccountTypes = new ObservableCollection<MstAccountTypeModel>();
            accountTypeRepository.GetAll().ForEach(data => AccountModel.AccountTypes.Add(new MstAccountTypeModel()
            {
                Id = data.Id,
                AccountType = data.AccountType
            }));
        }
        public void GetAccountCashFlowList()
        {
            AccountModel.AccountCashFlows = new ObservableCollection<MstAccountCashFlowModel>();
            accountCashFlowRepository.GetAll().ForEach(data => AccountModel.AccountCashFlows.Add(new MstAccountCashFlowModel()
            {
                Id = data.Id,
                AccountCashFlow = data.AccountCashFlow
            }));
        }
        public void SetDropdown()
        {
            GetAccountTypeList();
            GetAccountCashFlowList();
        }
        public void LockControls()
        {
            if (AccountModel.IsLocked == true)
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
                oldRecord = auditTrail.GetObjectString(AccountModel);

                AccountModel.IsLocked = false;
                AccountModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                AccountModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                AccountModel.UpdatedDateTime = DateTime.Now;
                CreatedBy = SetCreatedBy();
                UpdatedBy = SetUpdatedBy();
                accountRepository.UpdateIsLocked(AccountModel.Id);

                string newRecord = auditTrail.GetObjectString(AccountModel);
                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "MstAccount",
                    FormInformation = "MstAccountDetailView",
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
                    if (AccountModel.AccountCode != null
                      && AccountModel.Account != null
                      && AccountModel.AccountTypeId != 0)
                    {
                        AccountModel.IsLocked = true;
                        AccountModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        AccountModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        AccountModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        accountRepository.UpdateRecord(AccountModel);

                        string newRecord = auditTrail.GetObjectString(AccountModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "MstAccount",
                            FormInformation = "MstAccountDetailView",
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
                    if (AccountModel.AccountCode != null
                      && AccountModel.Account != null
                      && AccountModel.AccountTypeId != 0)
                    {
                        AccountModel.IsLocked = true;
                        AccountModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        AccountModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        AccountModel.CreatedDateTime = DateTime.Now;
                        AccountModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        AccountModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        AccountModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        _id = accountRepository.AddRecord(AccountModel);
                        AccountModel.Id = _id;

                        string newRecord = auditTrail.GetObjectString(AccountModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "MstAccount",
                            FormInformation = "MstAccountDetailView",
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
            return "Created by :  " + AccountModel.CreatedByUsername + "  " + AccountModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + AccountModel.UpdatedByUsername + "  " + AccountModel.UpdatedDateTime;
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().CompanyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().ProgramVersion;
        }
    }
}
