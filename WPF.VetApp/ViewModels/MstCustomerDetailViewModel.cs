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
    public class MstCustomerDetailViewModel : ViewModelBase
    {
        public int formId;
        public bool proceed;
        public UserRights userRights;
        private ICommand unlockCommand;
        private ICommand lockCommand;
        private ICommand addPetCommand;
        private ICommand deletePetCommand;
        private ICommand editPetCommand;
        private ICommand petselectionChangedCommand;
        private MstCustomerRepository _repository;
        private MstCustomerPetRepository petRepository;
        private MstArticleGroupRepository articleGrouprepository;
        private MstTermRepository termrepository;
        private SysCurrentRepository syscurrentrepository;
        private MstCustomerDetailView customerDetailView;
        AuditTrail auditTrail;
        private string oldRecord;
        public MstArticleModel ArticleModel { get; set; }
        public MstArticlePetModel ArticlePetModel { get; set; }
        private bool canLock;
        private bool canUnlock;
        private bool enableInputs;
        private string createdBy;
        private string updatedBy;
        private string companyName;
        private string programVersion;
        public int _id;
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
        public ICommand PetSelectionChangedCommand
        {
            get
            {
                if (petselectionChangedCommand == null)
                    petselectionChangedCommand = new RelayCommand(param => GetSelectedPetArticle((int)param), null);

                return petselectionChangedCommand;
            }
        }
        public ICommand EditPetCommand
        {
            get
            {
                if (editPetCommand == null)
                    editPetCommand = new RelayCommand(param => ViewSelectedPetArticle((int)param), null);

                return editPetCommand;
            }
        }
        public ICommand DeletePetCommand
        {
            get
            {
                if (deletePetCommand == null)
                    deletePetCommand = new RelayCommand(param => DeleteSelectedPetArticle((int)param), null);

                return deletePetCommand;
            }
        }
        public ICommand AddPetCommand
        {
            get
            {
                if (addPetCommand == null)
                    addPetCommand = new RelayCommand(param => ViewAddPetArticle(), null);

                return addPetCommand;
            }
        }

        public MstCustomerDetailViewModel(int id, MstCustomerDetailView mstCustomerDetailView)
        {
            _id = id;
            userRights = new UserRights();
            formId = userRights.GetFormId("MstCustomerDetailView");
            _repository = new MstCustomerRepository();
            petRepository = new MstCustomerPetRepository();
            articleGrouprepository = new MstArticleGroupRepository();
            termrepository = new MstTermRepository();
            syscurrentrepository = new SysCurrentRepository();
            customerDetailView = mstCustomerDetailView;
            ArticleModel = new MstArticleModel();
            ArticlePetModel = new MstArticlePetModel();
            auditTrail = new AuditTrail();
            YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
            if (_id != 0)
            {
                GetArticle(_id);
            }
            else
            {
                ArticleModel.ArticleCode = _repository.CustomerCode();
                ArticleModel.ManualArticleCode = _repository.CustomerCode();
                ArticleModel.Article = "NA";
                ArticleModel.Address = "NA";
                ArticleModel.ContactNumber = "NA";
                ArticleModel.ContactPerson = "NA";
                ArticleModel.TaxNumber = "NA";
                ArticleModel.Particulars = "NA";
                ArticleModel.TermId = 1;
                ArticleModel.ArticleGroupId = 1;
            }
            SetDropdown();
            LockControls();
            SetCurrent();
        }
        public void GetArticle(int id)
        {
            var edit = _repository.Get(id);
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

            GetPetList(ArticleModel.Id);
        }
        public void GetPetList(int customerId)
        {
            ArticlePetModel.ArticlePetRecords = new ObservableCollection<MstArticlePetModel>();
            petRepository.GetAll(customerId).ForEach(data => ArticlePetModel.ArticlePetRecords.Add(new MstArticlePetModel()
            {
                Id = data.Id,
                CustomerId = data.CustomerId,
                PetName = data.PetName,
                Species = data.Species,
                Breed = data.Breed,
                DateOfBirth = data.DateOfBirth != null ? Convert.ToDateTime(data.DateOfBirth).ToShortDateString() : "",
                Gender = data.Gender,
                IsLocked = data.IsLocked,
                CreatedById = data.CreatedById,
                CreatedDateTime = data.CreatedDateTime,
                UpdatedById = data.UpdatedById,
                UpdatedDateTime = data.UpdatedDateTime
            }));
        }
        public void GetArticleGroupList()
        {
            ArticleModel.ArticleGroups = new ObservableCollection<MstArticleGroupModel>();
            articleGrouprepository.GetAll().ForEach(data => ArticleModel.ArticleGroups.Add(new MstArticleGroupModel()
            {
                Id = data.Id,
                ArticleGroup = data.ArticleGroup
            }));
        }
        public void GetTermList()
        {
            ArticleModel.Terms = new ObservableCollection<MstTermModel>();
            termrepository.GetAll().ForEach(data => ArticleModel.Terms.Add(new MstTermModel()
            {
                Id = data.Id,
                Term = data.Term
            }));
        }
        public void SetDropdown()
        {
            GetArticleGroupList();
            GetTermList();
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
            proceed = userRights.CanUnlock(syscurrentrepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                oldRecord = auditTrail.GetObjectString(ArticleModel);

                ArticleModel.IsLocked = false;
                ArticleModel.UpdatedById = syscurrentrepository.GetCurrentSettings().CurrentUserId;
                ArticleModel.UpdatedByUsername = syscurrentrepository.GetCurrentSettings().CurrentUserName;
                ArticleModel.UpdatedDateTime = DateTime.Now;
                CreatedBy = SetCreatedBy();
                UpdatedBy = SetUpdatedBy();
                _repository.UpdateIsLocked(ArticleModel.Id);

                string newRecord = auditTrail.GetObjectString(ArticleModel);
                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = syscurrentrepository.GetCurrentSettings().CurrentUserId,
                    Username = syscurrentrepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "MstArticle - Customer",
                    FormInformation = "MstCustomerDetailView",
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
            if(string.IsNullOrEmpty(customerDetailView.cbCustomerGroup.Text) || string.IsNullOrEmpty(customerDetailView.cbTerm.Text))
            {
                MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                proceed = userRights.CanLock(syscurrentrepository.GetCurrentSettings().CurrentUserId, formId);
                if (proceed)
                {
                    if (_id != 0)
                    {
                        if (ArticleModel.ManualArticleCode != null
                          && ArticleModel.Article != null
                          && ArticleModel.Address != null
                          && ArticleModel.ContactNumber != null
                          && ArticleModel.ContactPerson != null
                          && ArticleModel.TaxNumber != null
                          && ArticleModel.ArticleGroupId != 0
                          && ArticleModel.TermId != 0
                          && ArticleModel.Particulars != null)
                        {
                            ArticleModel.IsLocked = true;
                            ArticleModel.UpdatedById = syscurrentrepository.GetCurrentSettings().CurrentUserId;
                            ArticleModel.UpdatedByUsername = syscurrentrepository.GetCurrentSettings().CurrentUserName;
                            ArticleModel.UpdatedDateTime = DateTime.Now;
                            CreatedBy = SetCreatedBy();
                            UpdatedBy = SetUpdatedBy();
                            _repository.UpdateRecord(ArticleModel);

                            string newRecord = auditTrail.GetObjectString(ArticleModel);
                            SysAuditTrailModel auditEntity = new SysAuditTrailModel
                            {
                                UserId = syscurrentrepository.GetCurrentSettings().CurrentUserId,
                                Username = syscurrentrepository.GetCurrentSettings().CurrentUserName,
                                AuditDateTime = DateTime.Now,
                                TableInformation = "MstArticle - Customer",
                                FormInformation = "MstCustomerDetailView",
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
                          && ArticleModel.Address != null
                          && ArticleModel.ContactNumber != null
                          && ArticleModel.ContactPerson != null
                          && ArticleModel.TaxNumber != null
                          && ArticleModel.ArticleGroupId != 0
                          && ArticleModel.TermId != 0
                          && ArticleModel.Particulars != null)
                        {
                            ArticleModel.IsLocked = true;
                            ArticleModel.CreatedById = syscurrentrepository.GetCurrentSettings().CurrentUserId;
                            ArticleModel.CreatedByUsername = syscurrentrepository.GetCurrentSettings().CurrentUserName;
                            ArticleModel.CreatedDateTime = DateTime.Now;
                            ArticleModel.UpdatedById = syscurrentrepository.GetCurrentSettings().CurrentUserId;
                            ArticleModel.UpdatedByUsername = syscurrentrepository.GetCurrentSettings().CurrentUserName;
                            ArticleModel.UpdatedDateTime = DateTime.Now;
                            CreatedBy = SetCreatedBy();
                            UpdatedBy = SetUpdatedBy();
                            _id = _repository.AddRecord(ArticleModel);
                            ArticleModel.Id = _id;

                            string newRecord = auditTrail.GetObjectString(ArticleModel);
                            SysAuditTrailModel auditEntity = new SysAuditTrailModel
                            {
                                UserId = syscurrentrepository.GetCurrentSettings().CurrentUserId,
                                Username = syscurrentrepository.GetCurrentSettings().CurrentUserName,
                                AuditDateTime = DateTime.Now,
                                TableInformation = "MstArticle - Customer",
                                FormInformation = "MstCustomerDetailView",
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
        public void GetSelectedPetArticle(int id)
        {
            var selected = petRepository.Get(id);
            ArticlePetModel.SelectedArticlePet = new MstArticlePetModel();
            ArticlePetModel.SelectedArticlePet.Id = selected.Id;
            ArticlePetModel.SelectedArticlePet.CustomerId = selected.CustomerId;
            ArticlePetModel.SelectedArticlePet.PetName = selected.PetName;
            ArticlePetModel.SelectedArticlePet.Species = selected.Species;
            ArticlePetModel.SelectedArticlePet.Breed = selected.Breed;
            ArticlePetModel.SelectedArticlePet.DateOfBirth = selected.DateOfBirth;
            ArticlePetModel.SelectedArticlePet.Gender = selected.Gender;
            ArticlePetModel.SelectedArticlePet.IsLocked = selected.IsLocked;
            ArticlePetModel.SelectedArticlePet.CreatedById = selected.CreatedById;
            ArticlePetModel.SelectedArticlePet.CreatedByUsername = selected.CreatedByUsername;
            ArticlePetModel.SelectedArticlePet.CreatedDateTime = selected.CreatedDateTime;
            ArticlePetModel.SelectedArticlePet.UpdatedById = selected.UpdatedById;
            ArticlePetModel.SelectedArticlePet.UpdatedByUsername = selected.UpdatedByUsername;
            ArticlePetModel.SelectedArticlePet.UpdatedDateTime = selected.UpdatedDateTime;
        }

        private void ViewSelectedPetArticle(int petId)
        {
            proceed = userRights.CanEdit(syscurrentrepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                MstCustomerPetDetailView mstCustomerPetDetailView = new MstCustomerPetDetailView(petId, ArticleModel.Id);
                mstCustomerPetDetailView.Closed += (ss, ee) =>
                {
                    GetPetList(ArticleModel.Id);
                    ArticlePetModel.SelectedArticlePet = null;
                };
                mstCustomerPetDetailView.ShowDialog();
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ViewAddPetArticle()
        {
            proceed = userRights.CanAdd(syscurrentrepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                MstCustomerPetDetailView mstCustomerPetDetailView = new MstCustomerPetDetailView(0, ArticleModel.Id);
                mstCustomerPetDetailView.Closed += (ss, ee) =>
                {
                    GetPetList(ArticleModel.Id);
                    ArticlePetModel.SelectedArticlePet = null;
                };
                mstCustomerPetDetailView.ShowDialog();

                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = syscurrentrepository.GetCurrentSettings().CurrentUserId,
                    Username = syscurrentrepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "MstArticlePet",
                    FormInformation = "MstCustomerDetailView",
                    ActionInformation = "Add Pet",
                    PreviousRecordInformation = "NA",
                    NewRecordInformation = "NA",
                };
                auditTrail.AddRecord(auditEntity);
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void DeleteSelectedPetArticle(int petId)
        {
            proceed = userRights.CanDelete(syscurrentrepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                if (YesNoDialog("Delete record?", "Delete"))
                {
                    if (ArticlePetModel.SelectedArticlePet.IsLocked == false)
                    {
                        petRepository.DeleteRecord(petId);
                        GetPetList(ArticleModel.Id);

                        string oldRecord = auditTrail.GetObjectString(ArticlePetModel.SelectedArticlePet);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = syscurrentrepository.GetCurrentSettings().CurrentUserId,
                            Username = syscurrentrepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "MstArticlePet",
                            FormInformation = "MstCustomerDetailView",
                            ActionInformation = "Delete Pet",
                            PreviousRecordInformation = oldRecord,
                            NewRecordInformation = "NA",
                        };
                        auditTrail.AddRecord(auditEntity);

                        ArticlePetModel.SelectedArticlePet = null;
                    }
                    else
                    {
                        MessageBox.Show("Cannot proceed! Please unlock first before deleting.", "Delete", MessageBoxButton.OK, MessageBoxImage.Error);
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
            return "Created by :  " + ArticleModel.CreatedByUsername + "  " + ArticleModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + ArticleModel.UpdatedByUsername + "  " + ArticleModel.UpdatedDateTime;
        }
        public void SetCurrent()
        {
            CompanyName = syscurrentrepository.GetCurrentSettings().CompanyName;
            ProgramVersion = syscurrentrepository.GetCurrentSettings().ProgramVersion;
        }
    }
}
