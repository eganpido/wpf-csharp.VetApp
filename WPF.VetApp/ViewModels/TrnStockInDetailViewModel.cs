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
    public class TrnStockInDetailViewModel : ViewModelBase
    {
        public int formId;
        public bool proceed;
        public UserRights userRights;
        private bool canLock;
        private bool canUnlock;
        private bool canAddItem;
        private bool enableInputs;
        private string createdBy;
        private string updatedBy;
        private string companyName;
        private string programVersion;
        public int _id;
        private TrnStockInRepository stockInRepository;
        private TrnStockInItemRepository stockInItemRepository;
        private SysCurrentRepository sysCurrentRepository;
        public TrnStockInModel StockInModel { get; set; }
        public TrnStockInItemModel StockInItemModel { get; set; }
        private ICommand unlockCommand;
        private ICommand lockCommand;
        private ICommand addItemCommand;
        private ICommand editItemCommand;
        private ICommand deleteCommand;
        private ICommand selectionChangedCommand;
        AuditTrail auditTrail;
        private string oldRecord;
        public TrnStockInDetailViewModel(int id)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("TrnStockInDetailView");
            _id = id;
            stockInRepository = new TrnStockInRepository();
            stockInItemRepository = new TrnStockInItemRepository();
            sysCurrentRepository = new SysCurrentRepository();
            StockInModel = new TrnStockInModel();
            StockInItemModel = new TrnStockInItemModel();
            auditTrail = new AuditTrail();
            YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
            if (_id != 0)
            {
                GetStockIn(_id);
                GetStockInItemList(_id);
            }
            else
            {
                StockInModel.BranchId = sysCurrentRepository.GetCurrentSettings().CurrentBranchId;
                StockInModel.INNumber = stockInRepository.StockInNumber();
                StockInModel.INDate = DateTime.Now.ToShortDateString();
                StockInModel.ManualINNumber = "NA";
                StockInModel.Particulars = "NA";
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
        public bool CanAddItem
        {
            get
            {
                return canAddItem;
            }
            set
            {
                canAddItem = value;
                OnPropertyChanged("CanAddItem");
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
        public ICommand AddItemCommand
        {
            get
            {
                if (addItemCommand == null)
                    addItemCommand = new RelayCommand(param => ViewAddItem(), null);

                return addItemCommand;
            }
        }
        public ICommand SelectionChangedCommand
        {
            get
            {
                if (selectionChangedCommand == null)
                    selectionChangedCommand = new RelayCommand(param => GetSelectedItem((int)param), null);

                return selectionChangedCommand;
            }
        }
        public ICommand EditItemCommand
        {
            get
            {
                if (editItemCommand == null)
                    editItemCommand = new RelayCommand(param => ViewSelectedItem((int)param), null);

                return editItemCommand;
            }
        }
        public ICommand DeleteCommand
        {
            get
            {
                if (deleteCommand == null)
                    deleteCommand = new RelayCommand(param => DeleteSelectedItem((int)param), null);

                return deleteCommand;
            }
        }
        public void GetStockIn(int id)
        {
            var edit = stockInRepository.Get(id);
            StockInModel = new TrnStockInModel();
            StockInModel.Id = edit.Id;
            StockInModel.BranchId = edit.BranchId;
            StockInModel.BranchName = edit.BranchName;
            StockInModel.INNumber = edit.INNumber;
            StockInModel.INDate = edit.INDate;
            StockInModel.ManualINNumber = edit.ManualINNumber;
            StockInModel.Particulars = edit.Particulars;
            StockInModel.IsLocked = edit.IsLocked;
            StockInModel.CreatedById = edit.CreatedById;
            StockInModel.CreatedByUsername = edit.CreatedByUsername;
            StockInModel.CreatedDateTime = edit.CreatedDateTime;
            StockInModel.UpdatedById = edit.UpdatedById;
            StockInModel.UpdatedByUsername = edit.UpdatedByUsername;
            StockInModel.UpdatedDateTime = edit.UpdatedDateTime;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();

            oldRecord = auditTrail.GetObjectString(StockInModel);
        }
        public void LockControls()
        {
            if (StockInModel.IsLocked == true)
            {
                CanLock = false;
                CanUnlock = true;
                CanAddItem = false;
                EnableInputs = false;
            }
            else
            {
                CanLock = true;
                CanUnlock = false;
                CanAddItem = true;
                EnableInputs = true;
            }
        }
        private void Unlock()
        {
            proceed = userRights.CanUnlock(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                oldRecord = auditTrail.GetObjectString(StockInModel);

                StockInModel.IsLocked = false;
                StockInModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                StockInModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                StockInModel.UpdatedDateTime = DateTime.Now;
                CreatedBy = SetCreatedBy();
                UpdatedBy = SetUpdatedBy();
                stockInRepository.UpdateIsLocked(StockInModel.Id);

                string newRecord = auditTrail.GetObjectString(StockInModel);
                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "TrnStockIn",
                    FormInformation = "TrnStockInDetailView",
                    ActionInformation = "Unlock",
                    PreviousRecordInformation = oldRecord,
                    NewRecordInformation = newRecord,
                };
                auditTrail.AddRecord(auditEntity);

                LockControls();

                if (StockInModel.Id != 0)
                {
                    Inventory inventory = new Inventory();
                    inventory.DeleteInventoryStockIn(StockInModel.Id);
                }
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
                if (StockInModel.INDate != ""
                              && StockInModel.ManualINNumber != ""
                              && StockInModel.Particulars != "")
                {
                    if (StockInModel.Id != 0)
                    {
                        StockInModel.IsLocked = true;
                        StockInModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        StockInModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        StockInModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        stockInRepository.UpdateRecord(StockInModel);

                        string newRecord = auditTrail.GetObjectString(StockInModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "TrnStockIn",
                            FormInformation = "TrnStockInDetailView",
                            ActionInformation = "Lock",
                            PreviousRecordInformation = oldRecord,
                            NewRecordInformation = newRecord,
                        };
                        auditTrail.AddRecord(auditEntity);

                        LockControls();

                        if (StockInModel.Id != 0)
                        {
                            Inventory inventory = new Inventory();
                            inventory.InsertInventoryStockIn(StockInModel.Id);
                        }
                    }
                    else
                    {
                        StockInModel.IsLocked = true;
                        StockInModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        StockInModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        StockInModel.CreatedDateTime = DateTime.Now;
                        StockInModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        StockInModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        StockInModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        _id = stockInRepository.AddRecord(StockInModel);
                        StockInModel.Id = _id;

                        string newRecord = auditTrail.GetObjectString(StockInModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "TrnStockIn",
                            FormInformation = "TrnStockInDetailView",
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
        private void ViewAddItem()
        {
            int newId;
            proceed = userRights.CanAddLine(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                if (_id == 0)
                {
                    if (StockInModel.INDate != ""
                      && StockInModel.ManualINNumber != ""
                      && StockInModel.Particulars != "")
                    {
                        StockInModel.IsLocked = false;
                        StockInModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        StockInModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        StockInModel.CreatedDateTime = DateTime.Now;
                        StockInModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        StockInModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        StockInModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        newId = stockInRepository.AddRecord(StockInModel);

                        TrnStockInItemDetailView trnStockInItemDetailView = new TrnStockInItemDetailView(0, newId);
                        trnStockInItemDetailView.Closed += (ss, ee) =>
                        {
                            _id = newId;
                            StockInModel.Id = _id;
                            GetStockInItemList(_id);
                        };
                        trnStockInItemDetailView.Show();

                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "TrnStockIn",
                            FormInformation = "TrnStockInDetailView",
                            ActionInformation = "Add Stock - In Item",
                            PreviousRecordInformation = "NA",
                            NewRecordInformation = "NA",
                        };
                        auditTrail.AddRecord(auditEntity);

                        oldRecord = auditTrail.GetObjectString(StockInModel);
                    }
                    else
                    {
                        MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    TrnStockInItemDetailView trnStockInItemDetailView = new TrnStockInItemDetailView(0, _id);
                    trnStockInItemDetailView.Closed += (ss, ee) =>
                    {
                        GetStockInItemList(_id);
                    };
                    trnStockInItemDetailView.Show();

                    SysAuditTrailModel auditEntity = new SysAuditTrailModel
                    {
                        UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                        Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                        AuditDateTime = DateTime.Now,
                        TableInformation = "TrnStockIn",
                        FormInformation = "TrnStockInDetailView",
                        ActionInformation = "Add Stock - In Item",
                        PreviousRecordInformation = "NA",
                        NewRecordInformation = "NA",
                    };
                    auditTrail.AddRecord(auditEntity);
                }
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        public void GetStockInItemList(int inId)
        {
            StockInItemModel.StockInItems = new ObservableCollection<TrnStockInItemModel>();
            stockInItemRepository.GetAll(inId).ForEach(data => StockInItemModel.StockInItems.Add(new TrnStockInItemModel()
            {
                Id = data.Id,
                INId = data.INId,
                ItemId = data.ItemId,
                Barcode = data.Barcode,
                Item = data.Item,
                UnitId = data.UnitId,
                Unit = data.Unit,
                Quantity = data.Quantity,
                Cost = data.Cost,
                Amount = data.Amount
            }));
        }
        public string SetCreatedBy()
        {
            return "Created by :  " + StockInModel.CreatedByUsername + "  " + StockInModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + StockInModel.UpdatedByUsername + "  " + StockInModel.UpdatedDateTime;
        }
        public void GetSelectedItem(int id)
        {
            var selected = stockInItemRepository.Get(id);
            StockInItemModel.SelectedStockInItem = new TrnStockInItemModel();
            StockInItemModel.SelectedStockInItem.Id = selected.Id;
            StockInItemModel.SelectedStockInItem.INId = selected.INId;
            StockInItemModel.SelectedStockInItem.ItemId = selected.ItemId;
            StockInItemModel.SelectedStockInItem.UnitId = selected.UnitId;
            StockInItemModel.SelectedStockInItem.Quantity = selected.Quantity;
            StockInItemModel.SelectedStockInItem.Cost = selected.Cost;
            StockInItemModel.SelectedStockInItem.Amount = selected.Amount;
        }
        private void ViewSelectedItem(int id)
        {
            proceed = userRights.CanEditLine(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                TrnStockInItemDetailView trnStockInItemDetailView = new TrnStockInItemDetailView(id, StockInItemModel.SelectedStockInItem.INId);
                trnStockInItemDetailView.Closed += (ss, ee) =>
                {
                    GetStockInItemList(_id);
                    StockInItemModel.SelectedStockInItem = null;
                };
                trnStockInItemDetailView.Show();
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void DeleteSelectedItem(int id)
        {
            proceed = userRights.CanDeleteLine(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                if (YesNoDialog("Delete record?", "Delete"))
                {
                    stockInItemRepository.DeleteRecord(id);
                    GetStockInItemList(_id);

                    string oldRecord = auditTrail.GetObjectString(StockInItemModel.SelectedStockInItem);
                    SysAuditTrailModel auditEntity = new SysAuditTrailModel
                    {
                        UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                        Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                        AuditDateTime = DateTime.Now,
                        TableInformation = "TrnStockInItem",
                        FormInformation = "TrnStockInDetailView",
                        ActionInformation = "Delete Stock - In Item",
                        PreviousRecordInformation = oldRecord,
                        NewRecordInformation = "",
                    };
                    auditTrail.AddRecord(auditEntity);

                    StockInItemModel.SelectedStockInItem = null;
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
