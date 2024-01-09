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
    public class TrnStockOutDetailViewModel : ViewModelBase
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
        AuditTrail auditTrail;
        private string oldRecord;
        private TrnStockOutRepository stockOutRepository;
        private TrnStockOutItemRepository stockOutItemRepository;
        private SysCurrentRepository sysCurrentRepository;
        public TrnStockOutModel StockOutModel { get; set; }
        public TrnStockOutItemModel StockOutItemModel { get; set; }
        private ICommand unlockCommand;
        private ICommand lockCommand;
        private ICommand addItemCommand;
        private ICommand editItemCommand;
        private ICommand deleteCommand;
        private ICommand selectionChangedCommand;
        public TrnStockOutDetailViewModel(int id)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("TrnStockOutDetailView");
            _id = id;
            stockOutRepository = new TrnStockOutRepository();
            stockOutItemRepository = new TrnStockOutItemRepository();
            sysCurrentRepository = new SysCurrentRepository();
            StockOutModel = new TrnStockOutModel();
            StockOutItemModel = new TrnStockOutItemModel();
            auditTrail = new AuditTrail();
            YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
            if (_id != 0)
            {
                GetStockOut(_id);
                GetStockOutItemList(_id);
            }
            else
            {
                StockOutModel.BranchId = sysCurrentRepository.GetCurrentSettings().CurrentBranchId;
                StockOutModel.OTNumber = stockOutRepository.StockOutNumber();
                StockOutModel.OTDate = DateTime.Now.ToShortDateString();
                StockOutModel.ManualOTNumber = "NA";
                StockOutModel.Particulars = "NA";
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
        public void GetStockOut(int id)
        {
            var edit = stockOutRepository.Get(id);
            StockOutModel = new TrnStockOutModel();
            StockOutModel.Id = edit.Id;
            StockOutModel.BranchId = edit.BranchId;
            StockOutModel.BranchName = edit.BranchName;
            StockOutModel.OTNumber = edit.OTNumber;
            StockOutModel.OTDate = edit.OTDate;
            StockOutModel.ManualOTNumber = edit.ManualOTNumber;
            StockOutModel.Particulars = edit.Particulars;
            StockOutModel.IsLocked = edit.IsLocked;
            StockOutModel.CreatedById = edit.CreatedById;
            StockOutModel.CreatedByUsername = edit.CreatedByUsername;
            StockOutModel.CreatedDateTime = edit.CreatedDateTime;
            StockOutModel.UpdatedById = edit.UpdatedById;
            StockOutModel.UpdatedByUsername = edit.UpdatedByUsername;
            StockOutModel.UpdatedDateTime = edit.UpdatedDateTime;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();

            oldRecord = auditTrail.GetObjectString(StockOutModel);
        }
        public void LockControls()
        {
            if (StockOutModel.IsLocked == true)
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
                oldRecord = auditTrail.GetObjectString(StockOutModel);

                StockOutModel.IsLocked = false;
                StockOutModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                StockOutModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                StockOutModel.UpdatedDateTime = DateTime.Now;
                CreatedBy = SetCreatedBy();
                UpdatedBy = SetUpdatedBy();
                stockOutRepository.UpdateIsLocked(StockOutModel.Id);

                string newRecord = auditTrail.GetObjectString(StockOutModel);
                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "TrnStockOut",
                    FormInformation = "TrnStockOutDetailView",
                    ActionInformation = "Unlock",
                    PreviousRecordInformation = oldRecord,
                    NewRecordInformation = newRecord,
                };
                auditTrail.AddRecord(auditEntity);

                LockControls();

                if (StockOutModel.Id != 0)
                {
                    Inventory inventory = new Inventory();
                    inventory.DeleteInventoryStockOut(StockOutModel.Id);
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
                if (StockOutModel.OTDate != ""
                    && StockOutModel.ManualOTNumber != ""
                    && StockOutModel.Particulars != "")
                {
                    if (StockOutModel.Id != 0)
                    {
                        StockOutModel.IsLocked = true;
                        StockOutModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        StockOutModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        StockOutModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        stockOutRepository.UpdateRecord(StockOutModel);

                        string newRecord = auditTrail.GetObjectString(StockOutModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "TrnStockOut",
                            FormInformation = "TrnStockOutDetailView",
                            ActionInformation = "Lock",
                            PreviousRecordInformation = oldRecord,
                            NewRecordInformation = newRecord,
                        };
                        auditTrail.AddRecord(auditEntity);

                        LockControls();

                        if (StockOutModel.Id != 0)
                        {
                            Inventory inventory = new Inventory();
                            inventory.InsertInventoryStockOut(StockOutModel.Id);
                        }
                    }
                    else
                    {
                        StockOutModel.IsLocked = true;
                        StockOutModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        StockOutModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        StockOutModel.CreatedDateTime = DateTime.Now;
                        StockOutModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        StockOutModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        StockOutModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        _id = stockOutRepository.AddRecord(StockOutModel);
                        StockOutModel.Id = _id;

                        string newRecord = auditTrail.GetObjectString(StockOutModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "TrnStockOut",
                            FormInformation = "TrnStockOutDetailView",
                            ActionInformation = "Lock",
                            PreviousRecordInformation = "NA",
                            NewRecordInformation = newRecord,
                        };
                        auditTrail.AddRecord(auditEntity);


                        LockControls();

                        if (StockOutModel.Id != 0)
                        {
                            Inventory inventory = new Inventory();
                            inventory.InsertInventoryStockOut(StockOutModel.Id);
                        }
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
                    if (StockOutModel.OTDate != ""
                      && StockOutModel.ManualOTNumber != ""
                      && StockOutModel.Particulars != "")
                    {
                        StockOutModel.IsLocked = false;
                        StockOutModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        StockOutModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        StockOutModel.CreatedDateTime = DateTime.Now;
                        StockOutModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        StockOutModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        StockOutModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        newId = stockOutRepository.AddRecord(StockOutModel);

                        TrnStockOutItemDetailView trnStockOutItemDetailView = new TrnStockOutItemDetailView(0, newId);
                        trnStockOutItemDetailView.Closed += (ss, ee) =>
                        {
                            _id = newId;
                            StockOutModel.Id = _id;
                            GetStockOutItemList(_id);
                        };
                        trnStockOutItemDetailView.Show();

                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "TrnStockOut",
                            FormInformation = "TrnStockOutDetailView",
                            ActionInformation = "Add Stock - Out Item",
                            PreviousRecordInformation = "NA",
                            NewRecordInformation = "NA",
                        };
                        auditTrail.AddRecord(auditEntity);

                        oldRecord = auditTrail.GetObjectString(StockOutModel);
                    }
                    else
                    {
                        MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    TrnStockOutItemDetailView trnStockOutItemDetailView = new TrnStockOutItemDetailView(0, _id);
                    trnStockOutItemDetailView.Closed += (ss, ee) =>
                    {
                        GetStockOutItemList(_id);
                    };
                    trnStockOutItemDetailView.Show();
                }
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        public void GetStockOutItemList(int inId)
        {
            StockOutItemModel.StockOutItems = new ObservableCollection<TrnStockOutItemModel>();
            stockOutItemRepository.GetAll(inId).ForEach(data => StockOutItemModel.StockOutItems.Add(new TrnStockOutItemModel()
            {
                Id = data.Id,
                OTId = data.OTId,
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
            return "Created by :  " + StockOutModel.CreatedByUsername + "  " + StockOutModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + StockOutModel.UpdatedByUsername + "  " + StockOutModel.UpdatedDateTime;
        }
        public void GetSelectedItem(int id)
        {
            var selected = stockOutItemRepository.Get(id);
            StockOutItemModel.SelectedStockOutItem = new TrnStockOutItemModel();
            StockOutItemModel.SelectedStockOutItem.Id = selected.Id;
            StockOutItemModel.SelectedStockOutItem.OTId = selected.OTId;
            StockOutItemModel.SelectedStockOutItem.ItemId = selected.ItemId;
            StockOutItemModel.SelectedStockOutItem.UnitId = selected.UnitId;
            StockOutItemModel.SelectedStockOutItem.Quantity = selected.Quantity;
            StockOutItemModel.SelectedStockOutItem.Cost = selected.Cost;
            StockOutItemModel.SelectedStockOutItem.Amount = selected.Amount;
        }
        private void ViewSelectedItem(int id)
        {
            TrnStockOutItemDetailView trnStockOutItemDetailView = new TrnStockOutItemDetailView(id, StockOutItemModel.SelectedStockOutItem.OTId);
            trnStockOutItemDetailView.Closed += (ss, ee) =>
            {
                GetStockOutItemList(_id);
                StockOutItemModel.SelectedStockOutItem = null;
            };
            trnStockOutItemDetailView.Show();
        }
        private void DeleteSelectedItem(int id)
        {
            if (YesNoDialog("Delete record?", "Delete"))
            {
                stockOutItemRepository.DeleteRecord(id);
                GetStockOutItemList(_id);

                string oldRecord = auditTrail.GetObjectString(StockOutItemModel.SelectedStockOutItem);
                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "TrnStockOutItem",
                    FormInformation = "TrnStockOutDetailView",
                    ActionInformation = "Delete Stock - Out Item",
                    PreviousRecordInformation = oldRecord,
                    NewRecordInformation = "",
                };
                auditTrail.AddRecord(auditEntity);

                StockOutItemModel.SelectedStockOutItem = null;
            }
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().companyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().programVersion;
        }
    }
}
