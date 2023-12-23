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
    public class TrnReturnItemDetailViewModel : ViewModelBase
    {
        public int formId;
        public bool proceed;
        public UserRights userRights;
        public int _id;
        public int _vrId;
        public int _returnId;
        private string companyName;
        private string programVersion;
        public TrnReturnItemDetailView trnReturnItemDetailView;
        private TrnReturnItemRepository returnItemRepository;
        private SysCurrentRepository sysCurrentRepository;
        private MstItemRepository itemRepository;
        private MstUnitRepository unitRepository;
        public TrnReturnItemModel ReturnItemModel { get; set; }
        private ICommand saveCommand;
        private ICommand barcodeSelectionChangeCommand;
        private ICommand itemSelectionChangeCommand;
        private ICommand quantityTextChangedCommand;
        AuditTrail auditTrail;
        private string oldRecord;
        public TrnReturnItemDetailViewModel(int id, int returnId, TrnReturnItemDetailView returnItemDetailView,int vrId)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("TrnReturnItemDetailView");
            _id = id;
            _vrId = vrId;
            _returnId = returnId;
            trnReturnItemDetailView = returnItemDetailView;
            returnItemRepository = new TrnReturnItemRepository();
            itemRepository = new MstItemRepository();
            unitRepository = new MstUnitRepository();
            sysCurrentRepository = new SysCurrentRepository();
            ReturnItemModel = new TrnReturnItemModel();
            auditTrail = new AuditTrail();
            if (_id != 0)
            {
                GetReturnItem(_id);
            }
            else
            {
                decimal price = 0;
                decimal amount = 0;
                decimal itemQuantity = 1;
                ReturnItemModel.UnitId = 1;
                ReturnItemModel.Price = string.Format("{0:#,0.00}", price);
                ItemQuantity = string.Format("{0:#,0.00}", itemQuantity);
                ReturnItemModel.Quantity = string.Format("{0:#,0.00}", itemQuantity);
                ReturnItemModel.Amount = string.Format("{0:#,0.00}", amount);
                ReturnItemModel.Particulars = "NA";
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
                    ReturnItemModel.Quantity = ItemQuantity;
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
        public void GetReturnItem(int id)
        {
            var edit = returnItemRepository.Get(id);
            ReturnItemModel = new TrnReturnItemModel();
            ReturnItemModel.Id = edit.Id;
            ReturnItemModel.ReturnId = edit.ReturnId;
            ReturnItemModel.ItemId = edit.ItemId;
            ReturnItemModel.Barcode = edit.Barcode;
            ReturnItemModel.Item = edit.Item;
            ReturnItemModel.UnitId = edit.UnitId;
            ReturnItemModel.Unit = edit.Unit;
            ReturnItemModel.Quantity = edit.Quantity;
            ReturnItemModel.Price = edit.Price;
            ReturnItemModel.Amount = edit.Amount;
            ReturnItemModel.Particulars = edit.Particulars;
            ItemQuantity = edit.Quantity;

            oldRecord = auditTrail.GetObjectString(ReturnItemModel);
        }
        public void GetItemBarcodeList()
        {
            ReturnItemModel.ItemBarcodes = new ObservableCollection<MstArticleModel>();
            returnItemRepository.GetItemBarcodeList(_vrId).ForEach(data => ReturnItemModel.ItemBarcodes.Add(new MstArticleModel()
            {
                Id = data.Id,
                ManualArticleCode = data.ManualArticleCode
            }));
        }
        public void GetItemList()
        {
            ReturnItemModel.Items = new ObservableCollection<MstArticleModel>();
            returnItemRepository.GetItemList(_vrId).ForEach(data => ReturnItemModel.Items.Add(new MstArticleModel()
            {
                Id = data.Id,
                Article = data.Article
            }));
        }
        public void GetUnitList()
        {
            ReturnItemModel.Units = new ObservableCollection<MstUnitModel>();
            unitRepository.GetAll().ForEach(data => ReturnItemModel.Units.Add(new MstUnitModel()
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
            if (string.IsNullOrEmpty(trnReturnItemDetailView.cbBarcode.Text)
                || string.IsNullOrEmpty(trnReturnItemDetailView.cbItem.Text)
                || string.IsNullOrEmpty(trnReturnItemDetailView.cbUnit.Text))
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
                        if (ReturnItemModel.ItemId != 0
                          && ReturnItemModel.Quantity != null)
                        {
                            bool itemIsLocked = returnItemRepository.CheckItemIsLocked(ReturnItemModel.ItemId);
                            if (itemIsLocked)
                            {
                                returnItemRepository.UpdateRecord(ReturnItemModel);

                                trnReturnItemDetailView.Close();

                                string newRecord = auditTrail.GetObjectString(ReturnItemModel);
                                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                                {
                                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                                    AuditDateTime = DateTime.Now,
                                    TableInformation = "TrnReturnItem",
                                    FormInformation = "TrnReturnItemDetailView",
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
                        if (ReturnItemModel.ItemId != 0
                          && ReturnItemModel.Quantity != null)
                        {
                            bool itemIsLocked = returnItemRepository.CheckItemIsLocked(ReturnItemModel.ItemId);
                            if (itemIsLocked)
                            {
                                ReturnItemModel.ReturnId = _returnId;
                                returnItemRepository.AddRecord(ReturnItemModel);

                                trnReturnItemDetailView.Close();

                                string newRecord = auditTrail.GetObjectString(ReturnItemModel);
                                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                                {
                                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                                    AuditDateTime = DateTime.Now,
                                    TableInformation = "TrnReturnItem",
                                    FormInformation = "TrnReturnItemDetailView",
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
            var edit = itemRepository.Get(ReturnItemModel.ItemId);
            ReturnItemModel.Price = edit.Price;
            ReturnItemModel.UnitId = edit.UnitId;
            ComputeAmount();
        }
        public void ComputeAmount()
        {
            decimal _amount;
            _amount = Convert.ToDecimal(ReturnItemModel.Quantity) * Convert.ToDecimal(ReturnItemModel.Price);
            ReturnItemModel.Amount = string.Format("{0:#,0.00}", _amount);
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().companyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().programVersion;
        }
    }
}
