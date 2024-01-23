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
    public class TrnCollectionDetailViewModel : ViewModelBase
    {
        public int formId;
        public bool proceed;
        public UserRights userRights;
        private bool canLock;
        private bool canUnlock;
        private bool canAddLine;
        private bool enableInputs;
        private string createdBy;
        private string updatedBy;
        private string companyName;
        private string programVersion;
        public int _id;
        public int _customerId;
        public int _vrId;
        private TrnCollectionRepository collectionRepository;
        private TrnCollectionLineRepository collectionLineRepository;
        private MstCustomerRepository customerRepository;
        private SysCurrentRepository sysCurrentRepository;
        public TrnCollectionModel CollectionModel { get; set; }
        public TrnCollectionLineModel CollectionLineModel { get; set; }
        private ICommand unlockCommand;
        private ICommand lockCommand;
        private ICommand addLineCommand;
        private ICommand editLineCommand;
        private ICommand deleteCommand;
        private ICommand selectionChangedCommand;
        AuditTrail auditTrail;
        private string oldRecord;
        public TrnCollectionDetailViewModel(int id, int customerId, int vrId)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("TrnCollectionDetailView");
            _id = id;
            _customerId = customerId;
            _vrId = vrId;
            collectionRepository = new TrnCollectionRepository();
            collectionLineRepository = new TrnCollectionLineRepository();
            customerRepository = new MstCustomerRepository();
            sysCurrentRepository = new SysCurrentRepository();
            CollectionModel = new TrnCollectionModel();
            CollectionLineModel = new TrnCollectionLineModel();
            auditTrail = new AuditTrail();
            YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
            if (_id != 0)
            {
                GetCollection(_id);
                GetCollectionLineList(_id);
            }
            else
            {
                decimal balanceAmount = collectionRepository.BalanceAmount(_vrId);
                decimal amount = 0;
                CollectionModel.BranchId = sysCurrentRepository.GetCurrentSettings().CurrentBranchId;
                CollectionModel.VRId = _vrId;
                CollectionModel.ORNumber = collectionRepository.CollectionNumber();
                CollectionModel.ORDate = DateTime.Now.ToShortDateString();
                CollectionModel.CustomerId = _customerId;
                CollectionModel.Particulars = "NA";
                CollectionModel.ManualORNumber = collectionRepository.CollectionNumber();
                CollectionModel.BalanceAmount = string.Format("{0:#,0.00}", balanceAmount);
                CollectionModel.Amount = string.Format("{0:#,0.00}", amount);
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
        public bool CanAddLine
        {
            get
            {
                return canAddLine;
            }
            set
            {
                canAddLine = value;
                OnPropertyChanged("CanAddLine");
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
        public ICommand AddLineCommand
        {
            get
            {
                if (addLineCommand == null)
                    addLineCommand = new RelayCommand(param => ViewAddLine(), null);

                return addLineCommand;
            }
        }
        public ICommand SelectionChangedCommand
        {
            get
            {
                if (selectionChangedCommand == null)
                    selectionChangedCommand = new RelayCommand(param => GetSelectedCollectionLine((int)param), null);

                return selectionChangedCommand;
            }
        }
        public ICommand EditLineCommand
        {
            get
            {
                if (editLineCommand == null)
                    editLineCommand = new RelayCommand(param => ViewSelectedCollectionLine((int)param), null);

                return editLineCommand;
            }
        }
        public ICommand DeleteCommand
        {
            get
            {
                if (deleteCommand == null)
                    deleteCommand = new RelayCommand(param => DeleteSelectedCollectionLine((int)param), null);

                return deleteCommand;
            }
        }
        public void GetCollection(int id)
        {
            var edit = collectionRepository.Get(id);
            CollectionModel = new TrnCollectionModel();
            CollectionModel.Id = edit.Id;
            CollectionModel.BranchId = edit.BranchId;
            CollectionModel.BranchName = edit.BranchName;
            CollectionModel.VRId = edit.VRId;
            CollectionModel.VetRecordNumber = edit.VetRecordNumber;
            CollectionModel.ORNumber = edit.ORNumber;
            CollectionModel.ORDate = edit.ORDate;
            CollectionModel.CustomerId = edit.CustomerId;
            CollectionModel.Particulars = edit.Particulars;
            CollectionModel.ManualORNumber = edit.ManualORNumber;
            CollectionModel.BalanceAmount = edit.BalanceAmount;
            CollectionModel.Amount = edit.Amount;
            CollectionModel.IsLocked = edit.IsLocked;
            CollectionModel.CreatedById = edit.CreatedById;
            CollectionModel.CreatedByUsername = edit.CreatedByUsername;
            CollectionModel.CreatedDateTime = edit.CreatedDateTime;
            CollectionModel.UpdatedById = edit.UpdatedById;
            CollectionModel.UpdatedByUsername = edit.UpdatedByUsername;
            CollectionModel.UpdatedDateTime = edit.UpdatedDateTime;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();

            oldRecord = auditTrail.GetObjectString(CollectionModel);
        }
        public void GetCustomerList()
        {
            CollectionModel.Customers = new ObservableCollection<MstArticleModel>();
            customerRepository.GetAll().ForEach(data => CollectionModel.Customers.Add(new MstArticleModel()
            {
                Id = data.Id,
                Article = data.Article
            }));
        }
        public void SetDropdown()
        {
            GetCustomerList();
        }
        public void LockControls()
        {
            if (CollectionModel.IsLocked == true)
            {
                CanLock = false;
                CanUnlock = true;
                CanAddLine = false;
                EnableInputs = false;
            }
            else
            {
                CanLock = true;
                CanUnlock = false;
                CanAddLine = true;
                EnableInputs = true;
            }
        }
        private void Unlock()
        {
            proceed = userRights.CanUnlock(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                oldRecord = auditTrail.GetObjectString(CollectionModel);

                CollectionModel.IsLocked = false;
                CollectionModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                CollectionModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                CollectionModel.UpdatedDateTime = DateTime.Now;
                CreatedBy = SetCreatedBy();
                UpdatedBy = SetUpdatedBy();
                collectionRepository.UpdateIsLocked(CollectionModel.Id);

                string newRecord = auditTrail.GetObjectString(CollectionModel);
                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "TrnCollection",
                    FormInformation = "TrnCollectionDetailView",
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
                if (CollectionModel.ORDate != ""
                    && CollectionModel.CustomerId != 0
                    && CollectionModel.Particulars != "")
                {
                    if (CollectionModel.Id != 0)
                    {
                        CollectionModel.IsLocked = true;
                        CollectionModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        CollectionModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        CollectionModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        collectionRepository.UpdateRecord(CollectionModel);

                        string newRecord = auditTrail.GetObjectString(CollectionModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "TrnCollection",
                            FormInformation = "TrnCollectionDetailView",
                            ActionInformation = "Lock",
                            PreviousRecordInformation = oldRecord,
                            NewRecordInformation = newRecord,
                        };
                        auditTrail.AddRecord(auditEntity);

                        LockControls();
                    }
                    else
                    {
                        CollectionModel.IsLocked = true;
                        CollectionModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        CollectionModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        CollectionModel.CreatedDateTime = DateTime.Now;
                        CollectionModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        CollectionModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        CollectionModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        _id = collectionRepository.AddRecord(CollectionModel);
                        CollectionModel.Id = _id;

                        string newRecord = auditTrail.GetObjectString(CollectionModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "TrnCollection",
                            FormInformation = "TrnCollectionDetailView",
                            ActionInformation = "Lock",
                            PreviousRecordInformation = "NA",
                            NewRecordInformation = newRecord,
                        };
                        auditTrail.AddRecord(auditEntity);

                        LockControls();
                    }
                }
                else
                {
                    MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ViewAddLine()
        {
            int newORId;
            proceed = userRights.CanAddLine(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                if (_id == 0)
                {
                    if (CollectionModel.ORDate != ""
                      && CollectionModel.CustomerId != 0
                      && CollectionModel.Particulars != "")
                    {
                        CollectionModel.IsLocked = false;
                        CollectionModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        CollectionModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        CollectionModel.CreatedDateTime = DateTime.Now;
                        CollectionModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        CollectionModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        CollectionModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        newORId = collectionRepository.AddRecord(CollectionModel);

                        TrnCollectionLineDetailView trnCollectionLineDetailView = new TrnCollectionLineDetailView(0, newORId, Convert.ToDecimal(CollectionModel.BalanceAmount) - Convert.ToDecimal(CollectionModel.Amount));
                        trnCollectionLineDetailView.Closed += (ss, ee) =>
                        {
                            _id = newORId;
                            CollectionModel.Id = _id;
                            GetCollectionLineList(_id);
                            CollectionModel.Amount = collectionLineRepository.TotalAmount(_id);
                        };
                        trnCollectionLineDetailView.Show();

                        string newRecord = auditTrail.GetObjectString(CollectionModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "TrnCollection",
                            FormInformation = "TrnCollectionDetailView",
                            ActionInformation = "Add Payment Line",
                            PreviousRecordInformation = "NA",
                            NewRecordInformation = "NA",
                        };
                        auditTrail.AddRecord(auditEntity);

                        oldRecord = auditTrail.GetObjectString(CollectionModel);
                    }
                    else
                    {
                        MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    TrnCollectionLineDetailView trnCollectionLineDetailView = new TrnCollectionLineDetailView(0, _id, Convert.ToDecimal(CollectionModel.BalanceAmount) - Convert.ToDecimal(CollectionModel.Amount));
                    trnCollectionLineDetailView.Closed += (ss, ee) =>
                    {
                        GetCollectionLineList(_id);
                        CollectionModel.Amount = collectionLineRepository.TotalAmount(_id);
                    };
                    trnCollectionLineDetailView.Show();
                }
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        public void GetCollectionLineList(int orId)
        {
            CollectionLineModel.CollectionLines = new ObservableCollection<TrnCollectionLineModel>();
            collectionLineRepository.GetAll(orId).ForEach(data => CollectionLineModel.CollectionLines.Add(new TrnCollectionLineModel()
            {
                Id = data.Id,
                ORId = data.ORId,
                Particulars = data.Particulars,
                PayTypeId = data.PayTypeId,
                PayType = data.PayType,
                ReceivedAmount = data.ReceivedAmount,
                ChangeAmount = data.ChangeAmount,
                Amount = data.Amount,
                CheckNumber = data.CheckNumber,
                CheckDate = data.CheckDate,
                CheckBank = data.CheckBank
            }));
        }
        public string SetCreatedBy()
        {
            return "Created by :  " + CollectionModel.CreatedByUsername + "  " + CollectionModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + CollectionModel.UpdatedByUsername + "  " + CollectionModel.UpdatedDateTime;
        }
        public void GetSelectedCollectionLine(int id)
        {
            var selected = collectionLineRepository.Get(id);
            CollectionLineModel.SelectedCollectionLine = new TrnCollectionLineModel();
            CollectionLineModel.SelectedCollectionLine.Id = selected.Id;
            CollectionLineModel.SelectedCollectionLine.ORId = selected.ORId;
            CollectionLineModel.SelectedCollectionLine.Particulars = selected.Particulars;
            CollectionLineModel.SelectedCollectionLine.PayTypeId = selected.PayTypeId;
            CollectionLineModel.SelectedCollectionLine.Amount = selected.Amount;
            CollectionLineModel.SelectedCollectionLine.CheckNumber = selected.CheckNumber;
            CollectionLineModel.SelectedCollectionLine.CheckDate = selected.CheckDate;
            CollectionLineModel.SelectedCollectionLine.CheckBank = selected.CheckBank;
        }
        private void ViewSelectedCollectionLine(int id)
        {
            proceed = userRights.CanEditLine(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                TrnCollectionLineDetailView trnCollectionLineDetailView = new TrnCollectionLineDetailView(id, CollectionLineModel.SelectedCollectionLine.ORId, Convert.ToDecimal(CollectionModel.BalanceAmount) - Convert.ToDecimal(CollectionModel.Amount));
                trnCollectionLineDetailView.Closed += (ss, ee) =>
                {
                    GetCollectionLineList(_id);
                    CollectionModel.Amount = collectionLineRepository.TotalAmount(_id);
                    CollectionLineModel.SelectedCollectionLine = null;
                };
                trnCollectionLineDetailView.Show();
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void DeleteSelectedCollectionLine(int id)
        {
            proceed = userRights.CanDeleteLine(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                if (YesNoDialog("Delete record?", "Delete"))
                {
                    collectionLineRepository.DeleteRecord(id);
                    GetCollectionLineList(_id);
                    CollectionModel.Amount = collectionLineRepository.TotalAmount(_id);

                    string oldRecord = auditTrail.GetObjectString(CollectionLineModel.SelectedCollectionLine);
                    SysAuditTrailModel auditEntity = new SysAuditTrailModel
                    {
                        UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                        Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                        AuditDateTime = DateTime.Now,
                        TableInformation = "TrnCollection",
                        FormInformation = "TrnCollectionDetailView",
                        ActionInformation = "Delete Payment Line",
                        PreviousRecordInformation = oldRecord,
                        NewRecordInformation = "",
                    };
                    auditTrail.AddRecord(auditEntity);

                    CollectionModel.SelectedCollection = null;
                }
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().companyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().programVersion;
        }
    }
}
