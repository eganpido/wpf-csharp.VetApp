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
    public class MstTaxTypeDetailViewModel : ViewModelBase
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
        private MstTaxTypeRepository taxTypeRepository;
        private MstAccountRepository accountRepository;
        private SysCurrentRepository sysCurrentRepository;
        private MstTaxTypeDetailView taxTypeDetailView;
        public MstTaxTypeModel TaxTypeModel { get; set; }
        private ICommand unlockCommand;
        private ICommand lockCommand;
        AuditTrail auditTrail;
        private string oldRecord;
        public MstTaxTypeDetailViewModel(int id, MstTaxTypeDetailView mstTaxTypeDetailView)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("MstTaxTypeDetailView");
            _id = id;
            taxTypeRepository = new MstTaxTypeRepository();
            accountRepository = new MstAccountRepository();
            sysCurrentRepository = new SysCurrentRepository();
            taxTypeDetailView = mstTaxTypeDetailView;
            TaxTypeModel = new MstTaxTypeModel();
            auditTrail = new AuditTrail();
            if (_id != 0)
            {
                GetTaxType(_id);
            }
            else
            {
                TaxTypeModel.TaxType = "NA";
                TaxTypeModel.TaxRate = "12";
                TaxTypeModel.IsInclusive = false;
            }
            GetAccountList();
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
        public void GetTaxType(int id)
        {
            var edit = taxTypeRepository.Get(id);
            TaxTypeModel = new MstTaxTypeModel();
            TaxTypeModel.Id = edit.Id;
            TaxTypeModel.TaxType = edit.TaxType;
            TaxTypeModel.TaxRate = edit.TaxRate;
            TaxTypeModel.IsInclusive = edit.IsInclusive;
            TaxTypeModel.AccountId = edit.AccountId;
            TaxTypeModel.Account = edit.Account;
            TaxTypeModel.IsLocked = edit.IsLocked;
            TaxTypeModel.CreatedById = edit.CreatedById;
            TaxTypeModel.CreatedByUsername = edit.CreatedByUsername;
            TaxTypeModel.CreatedDateTime = edit.CreatedDateTime;
            TaxTypeModel.UpdatedById = edit.UpdatedById;
            TaxTypeModel.UpdatedByUsername = edit.UpdatedByUsername;
            TaxTypeModel.UpdatedDateTime = edit.UpdatedDateTime;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();

            oldRecord = auditTrail.GetObjectString(TaxTypeModel);
        }
        public void GetAccountList()
        {
            TaxTypeModel.Accounts = new ObservableCollection<MstAccountModel>();
            accountRepository.GetAll().ForEach(data => TaxTypeModel.Accounts.Add(new MstAccountModel()
            {
                Id = data.Id,
                Account = data.Account
            }));
        }
        public void LockControls()
        {
            if (TaxTypeModel.IsLocked == true)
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
                oldRecord = auditTrail.GetObjectString(TaxTypeModel);

                TaxTypeModel.IsLocked = false;
                TaxTypeModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                TaxTypeModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                TaxTypeModel.UpdatedDateTime = DateTime.Now;
                CreatedBy = SetCreatedBy();
                UpdatedBy = SetUpdatedBy();
                taxTypeRepository.UpdateIsLocked(TaxTypeModel.Id);

                string newRecord = auditTrail.GetObjectString(TaxTypeModel);
                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "MstTaxType",
                    FormInformation = "MstTaxTypeDetailView",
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
            if (string.IsNullOrEmpty(taxTypeDetailView.cbAccount.Text))
            {
                MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                proceed = userRights.CanLock(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
                if (proceed)
                {
                    if (_id != 0)
                    {
                        if (TaxTypeModel.TaxType != null
                            && TaxTypeModel.TaxRate != null
                            && TaxTypeModel.AccountId != 0)
                        {
                            TaxTypeModel.IsLocked = true;
                            TaxTypeModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                            TaxTypeModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                            TaxTypeModel.UpdatedDateTime = DateTime.Now;
                            CreatedBy = SetCreatedBy();
                            UpdatedBy = SetUpdatedBy();
                            taxTypeRepository.UpdateRecord(TaxTypeModel);

                            string newRecord = auditTrail.GetObjectString(TaxTypeModel);
                            SysAuditTrailModel auditEntity = new SysAuditTrailModel
                            {
                                UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                                Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                                AuditDateTime = DateTime.Now,
                                TableInformation = "MstTaxType",
                                FormInformation = "MstTaxTypeDetailView",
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
                        if (TaxTypeModel.TaxType != null
                            && TaxTypeModel.TaxRate != null
                            && TaxTypeModel.AccountId != 0)
                        {
                            TaxTypeModel.IsLocked = true;
                            TaxTypeModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                            TaxTypeModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                            TaxTypeModel.CreatedDateTime = DateTime.Now;
                            TaxTypeModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                            TaxTypeModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                            TaxTypeModel.UpdatedDateTime = DateTime.Now;
                            CreatedBy = SetCreatedBy();
                            UpdatedBy = SetUpdatedBy();
                            _id = taxTypeRepository.AddRecord(TaxTypeModel);
                            TaxTypeModel.Id = _id;

                            string newRecord = auditTrail.GetObjectString(TaxTypeModel);
                            SysAuditTrailModel auditEntity = new SysAuditTrailModel
                            {
                                UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                                Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                                AuditDateTime = DateTime.Now,
                                TableInformation = "MstTaxType",
                                FormInformation = "MstTaxTypeDetailView",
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
        }
        public string SetCreatedBy()
        {
            return "Created by :  " + TaxTypeModel.CreatedByUsername + "  " + TaxTypeModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + TaxTypeModel.UpdatedByUsername + "  " + TaxTypeModel.UpdatedDateTime;
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().CompanyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().ProgramVersion;
        }
    }
}
