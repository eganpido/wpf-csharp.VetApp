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
    public class MstAccountCategoryDetailViewModel : ViewModelBase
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
        private MstAccountCategoryRepository accountCategoryRepository;
        private SysCurrentRepository sysCurrentRepository;
        public MstAccountCategoryModel AccountCategoryModel { get; set; }
        private ICommand unlockCommand;
        private ICommand lockCommand;
        AuditTrail auditTrail;
        private string oldRecord;
        public MstAccountCategoryDetailViewModel(int id)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("MstAccountCategoryDetailView");
            _id = id;
            accountCategoryRepository = new MstAccountCategoryRepository();
            sysCurrentRepository = new SysCurrentRepository();
            AccountCategoryModel = new MstAccountCategoryModel();
            auditTrail = new AuditTrail();
            if (_id != 0)
            {
                GetAccountCategory(_id);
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
        public void GetAccountCategory(int id)
        {
            var edit = accountCategoryRepository.Get(id);
            AccountCategoryModel = new MstAccountCategoryModel();
            AccountCategoryModel.Id = edit.Id;
            AccountCategoryModel.AccountCategoryCode = edit.AccountCategoryCode;
            AccountCategoryModel.AccountCategory = edit.AccountCategory;
            AccountCategoryModel.IsLocked = edit.IsLocked;
            AccountCategoryModel.CreatedById = edit.CreatedById;
            AccountCategoryModel.CreatedByUsername = edit.CreatedByUsername;
            AccountCategoryModel.CreatedDateTime = edit.CreatedDateTime;
            AccountCategoryModel.UpdatedById = edit.UpdatedById;
            AccountCategoryModel.UpdatedByUsername = edit.UpdatedByUsername;
            AccountCategoryModel.UpdatedDateTime = edit.UpdatedDateTime;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();

            oldRecord = auditTrail.GetObjectString(AccountCategoryModel);
        }
        public void LockControls()
        {
            if (AccountCategoryModel.IsLocked == true)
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
                oldRecord = auditTrail.GetObjectString(AccountCategoryModel);

                AccountCategoryModel.IsLocked = false;
                AccountCategoryModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                AccountCategoryModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                AccountCategoryModel.UpdatedDateTime = DateTime.Now;
                CreatedBy = SetCreatedBy();
                UpdatedBy = SetUpdatedBy();
                accountCategoryRepository.UpdateIsLocked(AccountCategoryModel.Id);

                string newRecord = auditTrail.GetObjectString(AccountCategoryModel);
                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "MstAccountCategory",
                    FormInformation = "MstAccountCategoryDetailView",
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
                    if (AccountCategoryModel.AccountCategoryCode != null
                      && AccountCategoryModel.AccountCategory != null)
                    {
                        AccountCategoryModel.IsLocked = true;
                        AccountCategoryModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        AccountCategoryModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        AccountCategoryModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        accountCategoryRepository.UpdateRecord(AccountCategoryModel);

                        string newRecord = auditTrail.GetObjectString(AccountCategoryModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "MstAccountCategory",
                            FormInformation = "MstAccountCategoryDetailView",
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
                    if (AccountCategoryModel.AccountCategoryCode != null
                      && AccountCategoryModel.AccountCategory != null)
                    {
                        AccountCategoryModel.IsLocked = true;
                        AccountCategoryModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        AccountCategoryModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        AccountCategoryModel.CreatedDateTime = DateTime.Now;
                        AccountCategoryModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        AccountCategoryModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        AccountCategoryModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        _id = accountCategoryRepository.AddRecord(AccountCategoryModel);
                        AccountCategoryModel.Id = _id;

                        string newRecord = auditTrail.GetObjectString(AccountCategoryModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "MstAccountCategory",
                            FormInformation = "MstAccountCategoryDetailView",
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
            return "Created by :  " + AccountCategoryModel.CreatedByUsername + "  " + AccountCategoryModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + AccountCategoryModel.UpdatedByUsername + "  " + AccountCategoryModel.UpdatedDateTime;
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().CompanyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().ProgramVersion;
        }
    }
}
