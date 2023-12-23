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
    public class TrnStockInItemDetailViewModel : ViewModelBase
    {
        public int formId;
        public bool proceed;
        public UserRights userRights;
        public int _id;
        public int _inId;
        private string companyName;
        private string programVersion;
        public TrnStockInItemDetailView trnStockInItemDetailView;
        private TrnStockInItemRepository stockInItemRepository;
        private SysCurrentRepository sysCurrentRepository;
        private MstItemRepository itemRepository;
        private MstUnitRepository unitRepository;
        AuditTrail auditTrail;
        private string oldRecord;
        public TrnStockInItemModel StockInItemModel { get; set; }
        private ICommand saveCommand;
        private ICommand barcodeSelectionChangeCommand;
        private ICommand itemSelectionChangeCommand;
        private ICommand quantityTextChangedCommand;
        public TrnStockInItemDetailViewModel(int id, int inId, TrnStockInItemDetailView stockInItemDetailView)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("TrnStockInItemDetailView");
            _id = id;
            _inId = inId;
            trnStockInItemDetailView = stockInItemDetailView;
            stockInItemRepository = new TrnStockInItemRepository();
            itemRepository = new MstItemRepository();
            unitRepository = new MstUnitRepository();
            sysCurrentRepository = new SysCurrentRepository();
            StockInItemModel = new TrnStockInItemModel();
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
                StockInItemModel.UnitId = 1;
                StockInItemModel.Cost = string.Format("{0:#,0.00}", cost);
                ItemQuantity = string.Format("{0:#,0.00}", itemQuantity);
                StockInItemModel.Quantity = string.Format("{0:#,0.00}", itemQuantity);
                StockInItemModel.Amount = string.Format("{0:#,0.00}", amount);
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
                    StockInItemModel.Quantity = ItemQuantity;
                    ComputeAmount();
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
            var edit = stockInItemRepository.Get(id);
            StockInItemModel = new TrnStockInItemModel();
            StockInItemModel.Id = edit.Id;
            StockInItemModel.INId = edit.INId;
            StockInItemModel.ItemId = edit.ItemId;
            StockInItemModel.Barcode = edit.Barcode;
            StockInItemModel.Item = edit.Item;
            StockInItemModel.UnitId = edit.UnitId;
            StockInItemModel.Unit = edit.Unit;
            StockInItemModel.Quantity = edit.Quantity;
            StockInItemModel.Cost = edit.Cost;
            StockInItemModel.Amount = edit.Amount;
            ItemQuantity = edit.Quantity;

            oldRecord = auditTrail.GetObjectString(StockInItemModel);
        }
        public void GetItemBarcodeList()
        {
            StockInItemModel.ItemBarcodes = new ObservableCollection<MstArticleModel>();
            itemRepository.GetAll().ForEach(data => StockInItemModel.ItemBarcodes.Add(new MstArticleModel()
            {
                Id = data.Id,
                ManualArticleCode = data.ManualArticleCode
            }));
        }
        public void GetItemList()
        {
            StockInItemModel.Items = new ObservableCollection<MstArticleModel>();
            itemRepository.GetAll().ForEach(data => StockInItemModel.Items.Add(new MstArticleModel()
            {
                Id = data.Id,
                Article = data.Article
            }));
        }
        public void GetUnitList()
        {
            StockInItemModel.Units = new ObservableCollection<MstUnitModel>();
            unitRepository.GetAll().ForEach(data => StockInItemModel.Units.Add(new MstUnitModel()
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
            if (string.IsNullOrEmpty(trnStockInItemDetailView.cbBarcode.Text)
                || string.IsNullOrEmpty(trnStockInItemDetailView.cbItem.Text)
                || string.IsNullOrEmpty(trnStockInItemDetailView.cbUnit.Text))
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
                        if (StockInItemModel.ItemId != 0
                          && StockInItemModel.Quantity != null)
                        {
                            bool itemIsLocked = stockInItemRepository.CheckItemIsLocked(StockInItemModel.ItemId);
                            if (itemIsLocked)
                            {
                                stockInItemRepository.UpdateRecord(StockInItemModel);

                                trnStockInItemDetailView.Close();

                                string newRecord = auditTrail.GetObjectString(StockInItemModel);
                                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                                {
                                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                                    AuditDateTime = DateTime.Now,
                                    TableInformation = "TrnStockInItem",
                                    FormInformation = "TrnStockInItemDetailView",
                                    ActionInformation = "Save",
                                    PreviousRecordInformation = oldRecord,
                                    NewRecordInformation = newRecord,
                                };
                                auditTrail.AddRecord(auditEntity);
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
                        if (StockInItemModel.ItemId != 0
                          && StockInItemModel.Quantity != null)
                        {
                            bool itemIsLocked = stockInItemRepository.CheckItemIsLocked(StockInItemModel.ItemId);
                            if (itemIsLocked)
                            {
                                StockInItemModel.INId = _inId;
                                stockInItemRepository.AddRecord(StockInItemModel);

                                trnStockInItemDetailView.Close();

                                string newRecord = auditTrail.GetObjectString(StockInItemModel);
                                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                                {
                                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                                    AuditDateTime = DateTime.Now,
                                    TableInformation = "TrnStockInItem",
                                    FormInformation = "TrnStockInItemDetailView",
                                    ActionInformation = "Save",
                                    PreviousRecordInformation = "NA",
                                    NewRecordInformation = newRecord,
                                };
                                auditTrail.AddRecord(auditEntity);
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
            var edit = itemRepository.Get(StockInItemModel.ItemId);
            StockInItemModel.Cost = edit.Cost;
            StockInItemModel.UnitId = edit.UnitId;
            ComputeAmount();
        }
        public void ComputeAmount()
        {
            decimal _amount;
            _amount = Convert.ToDecimal(StockInItemModel.Quantity) * Convert.ToDecimal(StockInItemModel.Cost);
            StockInItemModel.Amount = string.Format("{0:#,0.00}", _amount);
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().companyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().programVersion;
        }
    }
}
