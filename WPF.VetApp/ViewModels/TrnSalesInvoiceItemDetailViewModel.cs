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
    public class TrnSalesInvoiceItemDetailViewModel : ViewModelBase
    {
        public int formId;
        public bool proceed;
        public UserRights userRights;
        public int _id;
        public int _siId;
        private string companyName;
        private string programVersion;
        public TrnSalesInvoiceItemDetailView trnSalesInvoiceItemDetailView;
        private TrnSalesInvoiceItemRepository invoiceItemRepository;
        private SysCurrentRepository sysCurrentRepository;
        private MstItemRepository itemRepository;
        private MstUnitRepository unitRepository;
        public TrnSalesInvoiceItemModel InvoiceItemModel { get; set; }
        private ICommand saveCommand;
        private ICommand barcodeSelectionChangeCommand;
        private ICommand itemSelectionChangeCommand;
        private ICommand quantityTextChangedCommand;
        AuditTrail auditTrail;
        private string oldRecord;
        public TrnSalesInvoiceItemDetailViewModel(int id, int siId, TrnSalesInvoiceItemDetailView salesInvoiceItemDetailView)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("TrnSalesInvoiceItemDetailView");
            _id = id;
            _siId = siId;
            trnSalesInvoiceItemDetailView = salesInvoiceItemDetailView;
            invoiceItemRepository = new TrnSalesInvoiceItemRepository();
            itemRepository = new MstItemRepository();
            unitRepository = new MstUnitRepository();
            sysCurrentRepository = new SysCurrentRepository();
            InvoiceItemModel = new TrnSalesInvoiceItemModel();
            auditTrail = new AuditTrail();
            if (_id != 0)
            {
                GetInvoiceItem(_id);
            }
            else
            {
                decimal cost = 0;
                decimal price = 0;
                decimal amount = 0;
                decimal itemQuantity = 1;
                InvoiceItemModel.UnitId = 1;
                InvoiceItemModel.Cost = string.Format("{0:#,0.00}", cost);
                InvoiceItemModel.Price = string.Format("{0:#,0.00}", price);
                ItemQuantity = string.Format("{0:#,0.00}", itemQuantity);
                InvoiceItemModel.Quantity = string.Format("{0:#,0.00}", itemQuantity);
                InvoiceItemModel.Amount = string.Format("{0:#,0.00}", amount);
                InvoiceItemModel.Particulars = "NA";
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
                    InvoiceItemModel.Quantity = ItemQuantity;
                    ComputeAmount();
                }
                else
                {
                    InvoiceItemModel.Quantity = ItemQuantity;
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
        public void GetInvoiceItem(int id)
        {
            var edit = invoiceItemRepository.Get(id);
            InvoiceItemModel = new TrnSalesInvoiceItemModel();
            InvoiceItemModel.Id = edit.Id;
            InvoiceItemModel.SIId = edit.SIId;
            InvoiceItemModel.ItemId = edit.ItemId;
            InvoiceItemModel.Barcode = edit.Barcode;
            InvoiceItemModel.Item = edit.Item;
            InvoiceItemModel.UnitId = edit.UnitId;
            InvoiceItemModel.Unit = edit.Unit;
            InvoiceItemModel.Quantity = edit.Quantity;
            InvoiceItemModel.Price = edit.Price;
            InvoiceItemModel.Amount = edit.Amount;
            InvoiceItemModel.Particulars = edit.Particulars;
            ItemQuantity = edit.Quantity;

            oldRecord = auditTrail.GetObjectString(InvoiceItemModel);
        }
        public void GetItemBarcodeList()
        {
            InvoiceItemModel.ItemBarcodes = new ObservableCollection<MstArticleModel>();
            itemRepository.GetAll().ForEach(data => InvoiceItemModel.ItemBarcodes.Add(new MstArticleModel()
            {
                Id = data.Id,
                ManualArticleCode = data.ManualArticleCode
            }));
        }
        public void GetItemList()
        {
            InvoiceItemModel.Items = new ObservableCollection<MstArticleModel>();
            itemRepository.GetAll().ForEach(data => InvoiceItemModel.Items.Add(new MstArticleModel()
            {
                Id = data.Id,
                Article = data.Article
            }));
        }
        public void GetUnitList()
        {
            InvoiceItemModel.Units = new ObservableCollection<MstUnitModel>();
            unitRepository.GetAll().ForEach(data => InvoiceItemModel.Units.Add(new MstUnitModel()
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
            if (string.IsNullOrEmpty(trnSalesInvoiceItemDetailView.cbBarcode.Text)
                || string.IsNullOrEmpty(trnSalesInvoiceItemDetailView.cbItem.Text)
                || string.IsNullOrEmpty(trnSalesInvoiceItemDetailView.cbUnit.Text))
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
                        if (InvoiceItemModel.ItemId != 0
                          && InvoiceItemModel.Quantity != "")
                        {
                            bool itemIsLocked = invoiceItemRepository.CheckItemIsLocked(InvoiceItemModel.ItemId);
                            if (itemIsLocked)
                            {
                                if (Convert.ToDecimal(InvoiceItemModel.Quantity) > 0)
                                {
                                    Inventory inventory = new Inventory();
                                    bool isValid = inventory.CheckInventory(InvoiceItemModel.ItemId, Convert.ToDecimal(InvoiceItemModel.Quantity));
                                    if (isValid)
                                    {
                                        invoiceItemRepository.UpdateRecord(InvoiceItemModel);

                                        trnSalesInvoiceItemDetailView.Close();

                                        string newRecord = auditTrail.GetObjectString(InvoiceItemModel);
                                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                                        {
                                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                                            AuditDateTime = DateTime.Now,
                                            TableInformation = "TrnSalesInvoiceItem",
                                            FormInformation = "TrnChargeItemDetailView",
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
                        if (InvoiceItemModel.ItemId != 0
                          && InvoiceItemModel.Quantity != "")
                        {
                            bool itemIsLocked = invoiceItemRepository.CheckItemIsLocked(InvoiceItemModel.ItemId);
                            if (itemIsLocked)
                            {
                                if (Convert.ToDecimal(InvoiceItemModel.Quantity) > 0)
                                {
                                    Inventory inventory = new Inventory();
                                    bool isValid = inventory.CheckInventory(InvoiceItemModel.ItemId, Convert.ToDecimal(InvoiceItemModel.Quantity));
                                    if (isValid)
                                    {
                                        InvoiceItemModel.SIId = _siId;
                                        invoiceItemRepository.AddRecord(InvoiceItemModel);

                                        trnSalesInvoiceItemDetailView.Close();

                                        string newRecord = auditTrail.GetObjectString(InvoiceItemModel);
                                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                                        {
                                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                                            AuditDateTime = DateTime.Now,
                                            TableInformation = "TrnSalesInvoiceItem",
                                            FormInformation = "TrnChargeItemDetailView",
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
            var edit = itemRepository.Get(InvoiceItemModel.ItemId);
            InvoiceItemModel.Cost = edit.Cost;
            InvoiceItemModel.Price = edit.Price;
            InvoiceItemModel.UnitId = edit.UnitId;
            ComputeAmount();
        }
        public void ComputeAmount()
        {
            decimal _amount;
            _amount = Convert.ToDecimal(InvoiceItemModel.Quantity) * Convert.ToDecimal(InvoiceItemModel.Price);
            InvoiceItemModel.Amount = string.Format("{0:#,0.00}", _amount);
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().companyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().programVersion;
        }
    }
}
