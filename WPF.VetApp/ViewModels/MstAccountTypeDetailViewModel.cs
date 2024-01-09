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
    public class MstAccountTypeDetailViewModel : ViewModelBase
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
        private MstAccountTypeRepository accountTypeRepository;
        private MstAccountCategoryRepository accountCategoryRepository;
        private SysCurrentRepository sysCurrentRepository;
        public MstAccountTypeModel AccountTypeModel { get; set; }
        private ICommand unlockCommand;
        private ICommand lockCommand;
        AuditTrail auditTrail;
        private string oldRecord;
        public MstAccountTypeDetailViewModel(int id)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("MstAccountTypeDetailView");
            _id = id;
            accountTypeRepository = new MstAccountTypeRepository();
            accountCategoryRepository = new MstAccountCategoryRepository();
            sysCurrentRepository = new SysCurrentRepository();
            AccountTypeModel = new MstAccountTypeModel();
            auditTrail = new AuditTrail();
            if (_id != 0)
            {
                GetAccountType(_id);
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
        public void GetAccountType(int id)
        {
            var edit = accountTypeRepository.Get(id);
            AccountTypeModel = new MstAccountTypeModel();
            AccountTypeModel.Id = edit.Id;
            AccountTypeModel.AccountTypeCode = edit.AccountTypeCode;
            AccountTypeModel.AccountType = edit.AccountType;
            AccountTypeModel.AccountCategoryId = edit.AccountCategoryId;
            AccountTypeModel.AccountCategory = edit.AccountCategory;
            AccountTypeModel.SubCategoryDescription = edit.SubCategoryDescription;
            AccountTypeModel.IsLocked = edit.IsLocked;
            AccountTypeModel.CreatedById = edit.CreatedById;
            AccountTypeModel.CreatedByUsername = edit.CreatedByUsername;
            AccountTypeModel.CreatedDateTime = edit.CreatedDateTime;
            AccountTypeModel.UpdatedById = edit.UpdatedById;
            AccountTypeModel.UpdatedByUsername = edit.UpdatedByUsername;
            AccountTypeModel.UpdatedDateTime = edit.UpdatedDateTime;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();

            oldRecord = auditTrail.GetObjectString(AccountTypeModel);
        }
        public void GetAccountCategoryList()
        {
            AccountTypeModel.AccountCategories = new ObservableCollection<MstAccountCategoryModel>();
            accountCategoryRepository.GetAll().ForEach(data => AccountTypeModel.AccountCategories.Add(new MstAccountCategoryModel()
            {
                Id = data.Id,
                AccountCategory = data.AccountCategory
            }));
        }
        public void SetDropdown()
        {
            GetAccountCategoryList();
        }
        public void LockControls()
        {
            if (AccountTypeModel.IsLocked == true)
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
                oldRecord = auditTrail.GetObjectString(AccountTypeModel);

                AccountTypeModel.IsLocked = false;
                AccountTypeModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                AccountTypeModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                AccountTypeModel.UpdatedDateTime = DateTime.Now;
                CreatedBy = SetCreatedBy();
                UpdatedBy = SetUpdatedBy();
                accountTypeRepository.UpdateIsLocked(AccountTypeModel.Id);

                string newRecord = auditTrail.GetObjectString(AccountTypeModel);
                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "MstAccountType",
                    FormInformation = "MstAccountTypeDetailView",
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
                    if (AccountTypeModel.AccountTypeCode != null
                      && AccountTypeModel.AccountType != null
                      && AccountTypeModel.AccountCategoryId != 0)
                    {
                        AccountTypeModel.IsLocked = true;
                        AccountTypeModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        AccountTypeModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        AccountTypeModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        accountTypeRepository.UpdateRecord(AccountTypeModel);

                        string newRecord = auditTrail.GetObjectString(AccountTypeModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "MstAccountType",
                            FormInformation = "MstAccountTypeDetailView",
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
                    if (AccountTypeModel.AccountTypeCode != null
                      && AccountTypeModel.AccountType != null
                      && AccountTypeModel.AccountCategoryId != 0)
                    {
                        AccountTypeModel.IsLocked = true;
                        AccountTypeModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        AccountTypeModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        AccountTypeModel.CreatedDateTime = DateTime.Now;
                        AccountTypeModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        AccountTypeModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        AccountTypeModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        _id = accountTypeRepository.AddRecord(AccountTypeModel);
                        AccountTypeModel.Id = _id;

                        string newRecord = auditTrail.GetObjectString(AccountTypeModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "MstAccountType",
                            FormInformation = "MstAccountTypeDetailView",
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
            return "Created by :  " + AccountTypeModel.CreatedByUsername + "  " + AccountTypeModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + AccountTypeModel.UpdatedByUsername + "  " + AccountTypeModel.UpdatedDateTime;
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().CompanyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().ProgramVersion;
        }
    }
}
