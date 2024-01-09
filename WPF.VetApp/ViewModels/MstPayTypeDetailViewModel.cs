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
    public class MstPayTypeDetailViewModel : ViewModelBase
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
        private MstPayTypeRepository payTypeRepository;
        private MstAccountRepository accountRepository;
        private SysCurrentRepository sysCurrentRepository;
        private MstPayTypeDetailView payTypeDetailView;
        public MstPayTypeModel PayTypeModel { get; set; }
        private ICommand unlockCommand;
        private ICommand lockCommand;
        AuditTrail auditTrail;
        private string oldRecord;
        public MstPayTypeDetailViewModel(int id, MstPayTypeDetailView mstPayTypeDetailView)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("MstPayTypeDetailView");
            _id = id;
            payTypeRepository = new MstPayTypeRepository();
            accountRepository = new MstAccountRepository();
            sysCurrentRepository = new SysCurrentRepository();
            payTypeDetailView = mstPayTypeDetailView;
            PayTypeModel = new MstPayTypeModel();
            auditTrail = new AuditTrail();
            if (_id != 0)
            {
                GetPayType(_id);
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
        public void GetPayType(int id)
        {
            var edit = payTypeRepository.Get(id);
            PayTypeModel = new MstPayTypeModel();
            PayTypeModel.Id = edit.Id;
            PayTypeModel.PayType = edit.PayType;
            PayTypeModel.AccountId = edit.AccountId;
            PayTypeModel.Account = edit.Account;
            PayTypeModel.IsLocked = edit.IsLocked;
            PayTypeModel.CreatedById = edit.CreatedById;
            PayTypeModel.CreatedByUsername = edit.CreatedByUsername;
            PayTypeModel.CreatedDateTime = edit.CreatedDateTime;
            PayTypeModel.UpdatedById = edit.UpdatedById;
            PayTypeModel.UpdatedByUsername = edit.UpdatedByUsername;
            PayTypeModel.UpdatedDateTime = edit.UpdatedDateTime;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();

            oldRecord = auditTrail.GetObjectString(PayTypeModel);
        }
        public void GetAccountList()
        {
            PayTypeModel.Accounts = new ObservableCollection<MstAccountModel>();
            accountRepository.GetAll().ForEach(data => PayTypeModel.Accounts.Add(new MstAccountModel()
            {
                Id = data.Id,
                Account = data.Account
            }));
        }
        public void LockControls()
        {
            if (PayTypeModel.IsLocked == true)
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
                oldRecord = auditTrail.GetObjectString(PayTypeModel);

                PayTypeModel.IsLocked = false;
                PayTypeModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                PayTypeModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                PayTypeModel.UpdatedDateTime = DateTime.Now;
                CreatedBy = SetCreatedBy();
                UpdatedBy = SetUpdatedBy();
                payTypeRepository.UpdateIsLocked(PayTypeModel.Id);

                string newRecord = auditTrail.GetObjectString(PayTypeModel);
                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "MstPayType",
                    FormInformation = "MstPayTypeDetailView",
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
            if (string.IsNullOrEmpty(payTypeDetailView.cbAccount.Text))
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
                        if (PayTypeModel.PayType != null
                            && PayTypeModel.AccountId != 0)
                        {
                            PayTypeModel.IsLocked = true;
                            PayTypeModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                            PayTypeModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                            PayTypeModel.UpdatedDateTime = DateTime.Now;
                            CreatedBy = SetCreatedBy();
                            UpdatedBy = SetUpdatedBy();
                            payTypeRepository.UpdateRecord(PayTypeModel);

                            string newRecord = auditTrail.GetObjectString(PayTypeModel);
                            SysAuditTrailModel auditEntity = new SysAuditTrailModel
                            {
                                UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                                Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                                AuditDateTime = DateTime.Now,
                                TableInformation = "MstPayType",
                                FormInformation = "MstPayTypeDetailView",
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
                        if (PayTypeModel.PayType != null
                            && PayTypeModel.AccountId != 0)
                        {
                            PayTypeModel.IsLocked = true;
                            PayTypeModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                            PayTypeModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                            PayTypeModel.CreatedDateTime = DateTime.Now;
                            PayTypeModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                            PayTypeModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                            PayTypeModel.UpdatedDateTime = DateTime.Now;
                            CreatedBy = SetCreatedBy();
                            UpdatedBy = SetUpdatedBy();
                            _id = payTypeRepository.AddRecord(PayTypeModel);
                            PayTypeModel.Id = _id;

                            string newRecord = auditTrail.GetObjectString(PayTypeModel);
                            SysAuditTrailModel auditEntity = new SysAuditTrailModel
                            {
                                UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                                Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                                AuditDateTime = DateTime.Now,
                                TableInformation = "MstPayType",
                                FormInformation = "MstPayTypeDetailView",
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
            return "Created by :  " + PayTypeModel.CreatedByUsername + "  " + PayTypeModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + PayTypeModel.UpdatedByUsername + "  " + PayTypeModel.UpdatedDateTime;
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().CompanyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().ProgramVersion;
        }
    }
}
