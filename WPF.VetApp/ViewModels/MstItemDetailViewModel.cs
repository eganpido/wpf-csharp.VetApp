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
    public class MstItemDetailViewModel : ViewModelBase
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
        private MstItemRepository itemRepository;
        private MstArticleGroupRepository articleGroupRepository;
        private MstUnitRepository unitRepository;
        private MstTaxTypeRepository taxRepository;
        private MstArticleCategoryRepository categoryRepository;
        private SysCurrentRepository sysCurrentRepository;
        private MstItemDetailView itemDetailView;
        public MstArticleModel ArticleModel { get; set; }
        private ICommand unlockCommand;
        private ICommand lockCommand;
        AuditTrail auditTrail;
        private string oldRecord;
        public MstItemDetailViewModel(int id, MstItemDetailView mstItemDetailView)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("MstItemDetailView");
            _id = id;
            itemRepository = new MstItemRepository();
            articleGroupRepository = new MstArticleGroupRepository();
            unitRepository = new MstUnitRepository();
            taxRepository = new MstTaxTypeRepository();
            categoryRepository = new MstArticleCategoryRepository();
            sysCurrentRepository = new SysCurrentRepository();
            itemDetailView = mstItemDetailView;
            ArticleModel = new MstArticleModel();
            auditTrail = new AuditTrail();
            if (_id != 0)
            {
                GetArticle(_id);
            }
            else
            {
                decimal cost = 0;
                decimal price = 0;
                ArticleModel.ArticleCode = itemRepository.ItemCode();
                ArticleModel.ManualArticleCode = itemRepository.ItemCode();
                ArticleModel.Article = "NA";
                ArticleModel.IsInventory = false;
                ArticleModel.Particulars = "NA";
                ArticleModel.Cost = string.Format("{0:#,0.00}", cost);
                ArticleModel.Price = string.Format("{0:#,0.00}", price);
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
        public void GetArticle(int id)
        {
            var edit = itemRepository.Get(id);
            ArticleModel = new MstArticleModel();
            ArticleModel.Id = edit.Id;
            ArticleModel.ArticleCode = edit.ArticleCode;
            ArticleModel.ManualArticleCode = edit.ManualArticleCode;
            ArticleModel.Article = edit.Article;
            ArticleModel.Category = edit.Category;
            ArticleModel.ArticleTypeId = edit.ArticleTypeId;
            ArticleModel.ArticleGroupId = edit.ArticleGroupId;
            ArticleModel.ArticleGroup = edit.ArticleGroup;
            ArticleModel.AccountId = edit.AccountId;
            ArticleModel.Account = edit.Account;
            ArticleModel.SalesAccountId = edit.SalesAccountId;
            ArticleModel.SalesAccount = edit.SalesAccount;
            ArticleModel.CostAccountId = edit.CostAccountId;
            ArticleModel.CostAccount = edit.CostAccount;
            ArticleModel.AssetAccountId = edit.AssetAccountId;
            ArticleModel.AssetAccount = edit.AssetAccount;
            ArticleModel.ExpenseAccountId = edit.ExpenseAccountId;
            ArticleModel.ExpenseAccount = edit.ExpenseAccount;
            ArticleModel.UnitId = edit.UnitId;
            ArticleModel.Unit = edit.Unit;
            ArticleModel.OutputTaxId = edit.OutputTaxId;
            ArticleModel.OutputTax = edit.OutputTax;
            ArticleModel.InputTaxId = edit.InputTaxId;
            ArticleModel.InputTax = edit.InputTax;
            ArticleModel.WTaxTypeId = edit.WTaxTypeId;
            ArticleModel.WTaxType = edit.WTaxType;
            ArticleModel.Price = edit.Price;
            ArticleModel.Cost = edit.Cost;
            ArticleModel.IsInventory = edit.IsInventory;
            ArticleModel.Particulars = edit.Particulars;
            ArticleModel.Address = edit.Address;
            ArticleModel.TermId = edit.TermId;
            ArticleModel.Term = edit.Term;
            ArticleModel.ContactNumber = edit.ContactNumber;
            ArticleModel.ContactPerson = edit.ContactPerson;
            ArticleModel.TaxNumber = edit.TaxNumber;
            ArticleModel.CreditLimit = edit.CreditLimit;
            ArticleModel.DateAcquired = edit.DateAcquired;
            ArticleModel.UsefulLife = edit.UsefulLife;
            ArticleModel.SalvageValue = edit.SalvageValue;
            ArticleModel.ManualArticleOldCode = edit.ManualArticleOldCode;
            ArticleModel.ArticleImage = edit.ArticleImage;
            ArticleModel.OldArticleImage = edit.OldArticleImage;
            ArticleModel.IsLocked = edit.IsLocked;
            ArticleModel.CreatedById = edit.CreatedById;
            ArticleModel.CreatedByUsername = edit.CreatedByUsername;
            ArticleModel.CreatedDateTime = edit.CreatedDateTime;
            ArticleModel.UpdatedById = edit.UpdatedById;
            ArticleModel.UpdatedByUsername = edit.UpdatedByUsername;
            ArticleModel.UpdatedDateTime = edit.UpdatedDateTime;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();

            oldRecord = auditTrail.GetObjectString(ArticleModel);
        }
        public void GetArticleGroupList()
        {
            ArticleModel.ArticleGroups = new ObservableCollection<MstArticleGroupModel>();
            articleGroupRepository.GetAll().ForEach(data => ArticleModel.ArticleGroups.Add(new MstArticleGroupModel()
            {
                Id = data.Id,
                ArticleGroup = data.ArticleGroup
            }));
        }
        public void GetUnitList()
        {
            ArticleModel.Units = new ObservableCollection<MstUnitModel>();
            unitRepository.GetAll().ForEach(data => ArticleModel.Units.Add(new MstUnitModel()
            {
                Id = data.Id,
                Unit = data.Unit
            }));
        }
        public void GetTaxTypeList()
        {
            ArticleModel.TaxTypes = new ObservableCollection<MstTaxTypeModel>();
            taxRepository.GetAll().ForEach(data => ArticleModel.TaxTypes.Add(new MstTaxTypeModel()
            {
                Id = data.Id,
                TaxType = data.TaxType
            }));
        }
        public void GetCategoryList()
        {
            ArticleModel.Categories = new ObservableCollection<MstArticleCategoryModel>();
            categoryRepository.GetAll().ForEach(data => ArticleModel.Categories.Add(new MstArticleCategoryModel()
            {
                Category = data.Category
            }));
        }
        public void SetDropdown()
        {
            GetArticleGroupList();
            GetUnitList();
            GetTaxTypeList();
            GetCategoryList();
        }
        public void LockControls()
        {
            if (ArticleModel.IsLocked == true)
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
                oldRecord = auditTrail.GetObjectString(ArticleModel);

                ArticleModel.IsLocked = false;
                ArticleModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                ArticleModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                ArticleModel.UpdatedDateTime = DateTime.Now;
                CreatedBy = SetCreatedBy();
                UpdatedBy = SetUpdatedBy();
                itemRepository.UpdateIsLocked(ArticleModel.Id);

                string newRecord = auditTrail.GetObjectString(ArticleModel);
                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "MstArticle",
                    FormInformation = "MstItemDetailView",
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
            if (string.IsNullOrEmpty(itemDetailView.cbCategory.Text) 
                || string.IsNullOrEmpty(itemDetailView.cbInputTax.Text) 
                || string.IsNullOrEmpty(itemDetailView.cbItemGroup.Text)
                || string.IsNullOrEmpty(itemDetailView.cbOutputTax.Text)
                || string.IsNullOrEmpty(itemDetailView.cbUnit.Text)
                || string.IsNullOrEmpty(itemDetailView.cbWTax.Text))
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
                        if (ArticleModel.ManualArticleCode != null
                          && ArticleModel.Article != null
                          && ArticleModel.Category != null
                          && ArticleModel.Particulars != null
                          && ArticleModel.ArticleGroupId != 0
                          && ArticleModel.UnitId != 0
                          && ArticleModel.InputTaxId != 0
                          && ArticleModel.OutputTaxId != 0
                          && ArticleModel.InputTaxId != 0)
                        {
                            ArticleModel.IsLocked = true;
                            ArticleModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                            ArticleModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                            ArticleModel.UpdatedDateTime = DateTime.Now;
                            CreatedBy = SetCreatedBy();
                            UpdatedBy = SetUpdatedBy();
                            itemRepository.UpdateRecord(ArticleModel);

                            string newRecord = auditTrail.GetObjectString(ArticleModel);
                            SysAuditTrailModel auditEntity = new SysAuditTrailModel
                            {
                                UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                                Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                                AuditDateTime = DateTime.Now,
                                TableInformation = "MstArticle",
                                FormInformation = "MstItemDetailView",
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
                        if (ArticleModel.ManualArticleCode != null
                          && ArticleModel.Article != null
                          && ArticleModel.Category != null
                          && ArticleModel.Particulars != null
                          && ArticleModel.ArticleGroupId != 0
                          && ArticleModel.UnitId != 0
                          && ArticleModel.InputTaxId != 0
                          && ArticleModel.OutputTaxId != 0
                          && ArticleModel.InputTaxId != 0)
                        {
                            ArticleModel.IsLocked = true;
                            ArticleModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                            ArticleModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                            ArticleModel.CreatedDateTime = DateTime.Now;
                            ArticleModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                            ArticleModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                            ArticleModel.UpdatedDateTime = DateTime.Now;
                            CreatedBy = SetCreatedBy();
                            UpdatedBy = SetUpdatedBy();
                            _id = itemRepository.AddRecord(ArticleModel);
                            ArticleModel.Id = _id;

                            string newRecord = auditTrail.GetObjectString(ArticleModel);
                            SysAuditTrailModel auditEntity = new SysAuditTrailModel
                            {
                                UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                                Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                                AuditDateTime = DateTime.Now,
                                TableInformation = "MstArticle",
                                FormInformation = "MstItemDetailView",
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
            return "Created by :  " + ArticleModel.CreatedByUsername + "  " + ArticleModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + ArticleModel.UpdatedByUsername + "  " + ArticleModel.UpdatedDateTime;
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().CompanyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().ProgramVersion;
        }
    }
}
