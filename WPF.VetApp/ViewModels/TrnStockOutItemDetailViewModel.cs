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
    public class TrnStockOutItemDetailViewModel : ViewModelBase
    {
        public int formId;
        public bool proceed;
        public UserRights userRights;
        public int _id;
        public int _inId;
        private string companyName;
        private string programVersion;
        public TrnStockOutItemDetailView trnStockOutItemDetailView;
        private TrnStockOutItemRepository stockOutItemRepository;
        private SysCurrentRepository sysCurrentRepository;
        private MstItemRepository itemRepository;
        private MstUnitRepository unitRepository;
        AuditTrail auditTrail;
        private string oldRecord;
        public TrnStockOutItemModel StockOutItemModel { get; set; }
        private ICommand saveCommand;
        private ICommand barcodeSelectionChangeCommand;
        private ICommand itemSelectionChangeCommand;
        private ICommand quantityTextChangedCommand;
        public TrnStockOutItemDetailViewModel(int id, int inId, TrnStockOutItemDetailView stockOutItemDetailView)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("TrnStockOutItemDetailView");
            _id = id;
            _inId = inId;
            trnStockOutItemDetailView = stockOutItemDetailView;
            stockOutItemRepository = new TrnStockOutItemRepository();
            itemRepository = new MstItemRepository();
            unitRepository = new MstUnitRepository();
            sysCurrentRepository = new SysCurrentRepository();
            StockOutItemModel = new TrnStockOutItemModel();
            auditTrail = new AuditTrail();
            if (_id != 0)
            {
                GetStockInItem(_id);
            }
            else
            {
                decimal cost = 0;
                decimal amount = 0;
                decimal itemQuantity = 1;
                StockOutItemModel.UnitId = 1;
                StockOutItemModel.Cost = string.Format("{0:#,0.00}", cost);
                ItemQuantity = string.Format("{0:#,0.00}", itemQuantity);
                StockOutItemModel.Quantity = string.Format("{0:#,0.00}", itemQuantity);
                StockOutItemModel.Amount = string.Format("{0:#,0.00}", amount);
            }
            SetDropdown();
            SetCurrent();
        }
        private string itemQuantity;
        public string ItemQuantity
        {
            get
            {
                return itemQuantity;
            }
            set
            {
                itemQuantity = value;
                OnPropertyChanged("ItemQuantity");
                if(ItemQuantity != "")
                {
                    StockOutItemModel.Quantity = ItemQuantity;
                    ComputeAmount();
                }
                else
                {
                    StockOutItemModel.Quantity = ItemQuantity;
                }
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
        public ICommand SaveCommand
        {
            get
            {
                if (saveCommand == null)
                    saveCommand = new RelayCommand(param => Save(), null);

                return saveCommand;
            }
        }
        public ICommand BarcodeSelectionChangeCommand
        {
            get
            {
                if (barcodeSelectionChangeCommand == null)
                    barcodeSelectionChangeCommand = new RelayCommand(param => SetAutoFields(), null);

                return barcodeSelectionChangeCommand;
            }
        }
        public ICommand ItemSelectionChangeCommand
        {
            get
            {
                if (itemSelectionChangeCommand == null)
                    itemSelectionChangeCommand = new RelayCommand(param => SetAutoFields(), null);

                return itemSelectionChangeCommand;
            }
        }
        public ICommand QuantityTextChangedCommand
        {
            get
            {
                if (quantityTextChangedCommand == null)
                    quantityTextChangedCommand = new RelayCommand(param => ComputeAmount(), null);

                return quantityTextChangedCommand;
            }
        }
        public void GetStockInItem(int id)
        {
            var edit = stockOutItemRepository.Get(id);
            StockOutItemModel = new TrnStockOutItemModel();
            StockOutItemModel.Id = edit.Id;
            StockOutItemModel.OTId = edit.OTId;
            StockOutItemModel.ItemId = edit.ItemId;
            StockOutItemModel.Barcode = edit.Barcode;
            StockOutItemModel.Item = edit.Item;
            StockOutItemModel.UnitId = edit.UnitId;
            StockOutItemModel.Unit = edit.Unit;
            StockOutItemModel.Quantity = edit.Quantity;
            StockOutItemModel.Cost = edit.Cost;
            StockOutItemModel.Amount = edit.Amount;
            ItemQuantity = edit.Quantity;

            oldRecord = auditTrail.GetObjectString(StockOutItemModel);
        }
        public void GetItemBarcodeList()
        {
            StockOutItemModel.ItemBarcodes = new ObservableCollection<MstArticleModel>();
            itemRepository.GetAll().ForEach(data => StockOutItemModel.ItemBarcodes.Add(new MstArticleModel()
            {
                Id = data.Id,
                ManualArticleCode = data.ManualArticleCode
            }));
        }
        public void GetItemList()
        {
            StockOutItemModel.Items = new ObservableCollection<MstArticleModel>();
            itemRepository.GetAll().ForEach(data => StockOutItemModel.Items.Add(new MstArticleModel()
            {
                Id = data.Id,
                Article = data.Article
            }));
        }
        public void GetUnitList()
        {
            StockOutItemModel.Units = new ObservableCollection<MstUnitModel>();
            unitRepository.GetAll().ForEach(data => StockOutItemModel.Units.Add(new MstUnitModel()
            {
                Id = data.Id,
                Unit = data.Unit
            }));
        }
        public void SetDropdown()
        {
            GetItemBarcodeList();
            GetItemList();
            GetUnitList();
        }
        private void Save()
        {
            if (string.IsNullOrEmpty(trnStockOutItemDetailView.cbBarcode.Text)
                || string.IsNullOrEmpty(trnStockOutItemDetailView.cbItem.Text)
                || string.IsNullOrEmpty(trnStockOutItemDetailView.cbUnit.Text))
            {
                MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                proceed = userRights.CanSave(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
                if (proceed)
                {
                    if (_id != 0)
                    {
                        if (StockOutItemModel.ItemId != 0
                          && StockOutItemModel.Quantity != "")
                        {
                            bool itemIsLocked = stockOutItemRepository.CheckItemIsLocked(StockOutItemModel.ItemId);
                            if (itemIsLocked)
                            {
                                if (Convert.ToDecimal(StockOutItemModel.Quantity) > 0)
                                {
                                    Inventory inventory = new Inventory();
                                    bool isValid = inventory.CheckInventory(StockOutItemModel.ItemId, Convert.ToDecimal(StockOutItemModel.Quantity));
                                    if (isValid)
                                    {
                                        stockOutItemRepository.UpdateRecord(StockOutItemModel);

                                        trnStockOutItemDetailView.Close();

                                        string newRecord = auditTrail.GetObjectString(StockOutItemModel);
                                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                                        {
                                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                                            AuditDateTime = DateTime.Now,
                                            TableInformation = "TrnStockOutItem",
                                            FormInformation = "TrnStockOutItemDetailView",
                                            ActionInformation = "Save",
                                            PreviousRecordInformation = oldRecord,
                                            NewRecordInformation = newRecord,
                                        };
                                        auditTrail.AddRecord(auditEntity);
                                    }
                                    else
                                    {
                                        MessageBox.Show("Execution will result to negative inventory!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Quantity should be greater than zero!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                                }
                            }
                            else
                            {
                                MessageBox.Show("This item is already not active/saved!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    else
                    {
                        if (StockOutItemModel.ItemId != 0
                          && StockOutItemModel.Quantity != "")
                        {
                            bool itemIsLocked = stockOutItemRepository.CheckItemIsLocked(StockOutItemModel.ItemId);
                            if (itemIsLocked)
                            {
                                if (Convert.ToDecimal(StockOutItemModel.Quantity) > 0)
                                {
                                    Inventory inventory = new Inventory();
                                    bool isValid = inventory.CheckInventory(StockOutItemModel.ItemId, Convert.ToDecimal(StockOutItemModel.Quantity));
                                    if (isValid)
                                    {
                                        StockOutItemModel.OTId = _inId;
                                        stockOutItemRepository.AddRecord(StockOutItemModel);

                                        trnStockOutItemDetailView.Close();

                                        string newRecord = auditTrail.GetObjectString(StockOutItemModel);
                                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                                        {
                                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                                            AuditDateTime = DateTime.Now,
                                            TableInformation = "TrnStockOutItem",
                                            FormInformation = "TrnStockOutItemDetailView",
                                            ActionInformation = "Save",
                                            PreviousRecordInformation = "NA",
                                            NewRecordInformation = newRecord,
                                        };
                                        auditTrail.AddRecord(auditEntity);
                                    }
                                    else
                                    {
                                        MessageBox.Show("Execution will result to negative inventory!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                                    }
                                }
                                else
                                {
                                    MessageBox.Show("Quantity should be greater than zero!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                                }
                            }
                            else
                            {
                                MessageBox.Show("This item is already not active/saved!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                            }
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
        public void SetAutoFields()
        {
            var edit = itemRepository.Get(StockOutItemModel.ItemId);
            StockOutItemModel.Cost = edit.Cost;
            StockOutItemModel.UnitId = edit.UnitId;
            ComputeAmount();
        }
        public void ComputeAmount()
        {
            decimal _amount;
            _amount = Convert.ToDecimal(StockOutItemModel.Quantity) * Convert.ToDecimal(StockOutItemModel.Cost);
            StockOutItemModel.Amount = string.Format("{0:#,0.00}", _amount);
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().companyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().programVersion;
        }
    }
}
