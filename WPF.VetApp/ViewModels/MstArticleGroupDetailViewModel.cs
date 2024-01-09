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
    public class MstArticleGroupDetailViewModel : ViewModelBase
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
        private MstArticleGroupRepository articleGroupRepository;
        private MstArticleTypeRepository articleTypeRepository;
        private MstAccountRepository accountRepository;
        private SysCurrentRepository sysCurrentRepository;
        private MstArticleGroupDetailView articleGroupDetailView;
        public MstArticleGroupModel ArticleGroupModel { get; set; }
        private ICommand unlockCommand;
        private ICommand lockCommand;
        AuditTrail auditTrail;
        private string oldRecord;
        public MstArticleGroupDetailViewModel(int id, MstArticleGroupDetailView mstArticleGroupDetailView)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("MstArticleGroupDetailView");
            _id = id;
            articleGroupRepository = new MstArticleGroupRepository();
            articleTypeRepository = new MstArticleTypeRepository();
            accountRepository = new MstAccountRepository();
            sysCurrentRepository = new SysCurrentRepository();
            articleGroupDetailView = mstArticleGroupDetailView;
            ArticleGroupModel = new MstArticleGroupModel();
            auditTrail = new AuditTrail();
            if (_id != 0)
            {
                GetArticleGroup(_id);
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
        public void GetArticleGroup(int id)
        {
            var edit = articleGroupRepository.Get(id);
            ArticleGroupModel = new MstArticleGroupModel();
            ArticleGroupModel.Id = edit.Id;
            ArticleGroupModel.ArticleGroup = edit.ArticleGroup;
            ArticleGroupModel.ArticleTypeId = edit.ArticleTypeId;
            ArticleGroupModel.ArticleType = edit.ArticleType;
            ArticleGroupModel.AccountId = edit.AccountId;
            ArticleGroupModel.Account = edit.Account;
            ArticleGroupModel.SalesAccountId = edit.SalesAccountId;
            ArticleGroupModel.SalesAccount = edit.SalesAccount;
            ArticleGroupModel.CostAccountId = edit.CostAccountId;
            ArticleGroupModel.CostAccount = edit.CostAccount;
            ArticleGroupModel.AssetAccountId = edit.AssetAccountId;
            ArticleGroupModel.AssetAccount = edit.AssetAccount;
            ArticleGroupModel.ExpenseAccountId = edit.ExpenseAccountId;
            ArticleGroupModel.ExpenseAccount = edit.ExpenseAccount;
            ArticleGroupModel.IsLocked = edit.IsLocked;
            ArticleGroupModel.CreatedById = edit.CreatedById;
            ArticleGroupModel.CreatedByUsername = edit.CreatedByUsername;
            ArticleGroupModel.CreatedDateTime = edit.CreatedDateTime;
            ArticleGroupModel.UpdatedById = edit.UpdatedById;
            ArticleGroupModel.UpdatedByUsername = edit.UpdatedByUsername;
            ArticleGroupModel.UpdatedDateTime = edit.UpdatedDateTime;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();

            oldRecord = auditTrail.GetObjectString(ArticleGroupModel);
        }
        public void GetArticleTypeList()
        {
            ArticleGroupModel.ArticleTypes = new ObservableCollection<MstArticleTypeModel>();
            articleTypeRepository.GetAll().ForEach(data => ArticleGroupModel.ArticleTypes.Add(new MstArticleTypeModel()
            {
                Id = data.Id,
                ArticleType = data.ArticleType
            }));
        }
        public void GetAccountList()
        {
            ArticleGroupModel.Accounts = new ObservableCollection<MstAccountModel>();
            accountRepository.GetAll().ForEach(data => ArticleGroupModel.Accounts.Add(new MstAccountModel()
            {
                Id = data.Id,
                Account = data.Account
            }));
        }
        public void SetDropdown()
        {
            GetArticleTypeList();
            GetAccountList();
        }
        public void LockControls()
        {
            if (ArticleGroupModel.IsLocked == true)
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
                oldRecord = auditTrail.GetObjectString(ArticleGroupModel);

                ArticleGroupModel.IsLocked = false;
                ArticleGroupModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                ArticleGroupModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                ArticleGroupModel.UpdatedDateTime = DateTime.Now;
                CreatedBy = SetCreatedBy();
                UpdatedBy = SetUpdatedBy();
                articleGroupRepository.UpdateIsLocked(ArticleGroupModel.Id);

                string newRecord = auditTrail.GetObjectString(ArticleGroupModel);
                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "MstArticleGroup",
                    FormInformation = "MstArticleGrouptDetailView",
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
            if (string.IsNullOrEmpty(articleGroupDetailView.cbAccount.Text)
                || string.IsNullOrEmpty(articleGroupDetailView.cbArticleType.Text)
                || string.IsNullOrEmpty(articleGroupDetailView.cbAssetAccount.Text)
                || string.IsNullOrEmpty(articleGroupDetailView.cbCostAccount.Text)
                || string.IsNullOrEmpty(articleGroupDetailView.cbExpenseAccount.Text)
                || string.IsNullOrEmpty(articleGroupDetailView.cbSalesAccount.Text))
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
                        if (ArticleGroupModel.ArticleGroup != null
                          && ArticleGroupModel.ArticleTypeId != 0
                          && ArticleGroupModel.AccountId != 0
                          && ArticleGroupModel.SalesAccountId != 0
                          && ArticleGroupModel.CostAccountId != 0
                          && ArticleGroupModel.AssetAccountId != 0
                          && ArticleGroupModel.ExpenseAccountId != 0)
                        {
                            ArticleGroupModel.IsLocked = true;
                            ArticleGroupModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                            ArticleGroupModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                            ArticleGroupModel.UpdatedDateTime = DateTime.Now;
                            CreatedBy = SetCreatedBy();
                            UpdatedBy = SetUpdatedBy();
                            articleGroupRepository.UpdateRecord(ArticleGroupModel);

                            string newRecord = auditTrail.GetObjectString(ArticleGroupModel);
                            SysAuditTrailModel auditEntity = new SysAuditTrailModel
                            {
                                UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                                Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                                AuditDateTime = DateTime.Now,
                                TableInformation = "MstArticleGroup",
                                FormInformation = "MstArticleGrouptDetailView",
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
                        if (ArticleGroupModel.ArticleGroup != null
                            && ArticleGroupModel.ArticleTypeId != 0
                            && ArticleGroupModel.AccountId != 0
                            && ArticleGroupModel.SalesAccountId != 0
                            && ArticleGroupModel.CostAccountId != 0
                            && ArticleGroupModel.AssetAccountId != 0
                            && ArticleGroupModel.ExpenseAccountId != 0)
                        {
                            ArticleGroupModel.IsLocked = true;
                            ArticleGroupModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                            ArticleGroupModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                            ArticleGroupModel.CreatedDateTime = DateTime.Now;
                            ArticleGroupModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                            ArticleGroupModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                            ArticleGroupModel.UpdatedDateTime = DateTime.Now;
                            CreatedBy = SetCreatedBy();
                            UpdatedBy = SetUpdatedBy();
                            _id = articleGroupRepository.AddRecord(ArticleGroupModel);
                            ArticleGroupModel.Id = _id;

                            string newRecord = auditTrail.GetObjectString(ArticleGroupModel);
                            SysAuditTrailModel auditEntity = new SysAuditTrailModel
                            {
                                UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                                Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                                AuditDateTime = DateTime.Now,
                                TableInformation = "MstArticleGroup",
                                FormInformation = "MstArticleGrouptDetailView",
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
            return "Created by :  " + ArticleGroupModel.CreatedByUsername + "  " + ArticleGroupModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + ArticleGroupModel.UpdatedByUsername + "  " + ArticleGroupModel.UpdatedDateTime;
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().CompanyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().ProgramVersion;
        }
    }
}
