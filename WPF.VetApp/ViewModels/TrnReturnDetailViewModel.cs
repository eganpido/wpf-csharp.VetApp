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
    public class TrnReturnDetailViewModel : ViewModelBase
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
        public int _customerId;
        public int _vrId;
        AuditTrail auditTrail;
        private string oldRecord;
        private TrnReturnRepository returnRepository;
        private TrnReturnItemRepository returnItemRepository;
        private MstCustomerRepository customerRepository;
        private SysCurrentRepository sysCurrentRepository;
        public TrnReturnModel ReturnModel { get; set; }
        public TrnReturnItemModel ReturnItemModel { get; set; }
        private ICommand unlockCommand;
        private ICommand lockCommand;
        private ICommand addItemCommand;
        private ICommand editInvoiceItemCommand;
        private ICommand deleteCommand;
        private ICommand selectionChangedCommand;
        public TrnReturnDetailViewModel(int id, int customerId, int vrId)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("TrnReturnDetailView");
            _id = id;
            _customerId = customerId;
            _vrId = vrId;
            returnRepository = new TrnReturnRepository();
            returnItemRepository = new TrnReturnItemRepository();
            customerRepository = new MstCustomerRepository();
            sysCurrentRepository = new SysCurrentRepository();
            ReturnModel = new TrnReturnModel();
            ReturnItemModel = new TrnReturnItemModel();
            auditTrail = new AuditTrail();
            YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
            if (_id != 0)
            {
                GetReturn(_id);
                GetReturnItemList(_id);
            }
            else
            {
                decimal amount = 0;
                ReturnModel.VRId = _vrId;
                ReturnModel.BranchId = sysCurrentRepository.GetCurrentSettings().CurrentBranchId;
                ReturnModel.ReturnNumber = returnRepository.ReturnNumber();
                ReturnModel.ReturnDate = DateTime.Now.ToShortDateString();
                ReturnModel.CustomerId = _customerId;
                ReturnModel.Particulars = "NA";
                ReturnModel.Amount = string.Format("{0:#,0.00}", amount);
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
                if (editInvoiceItemCommand == null)
                    editInvoiceItemCommand = new RelayCommand(param => ViewSelectedItem((int)param), null);

                return editInvoiceItemCommand;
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
        public void GetReturn(int id)
        {
            var edit = returnRepository.Get(id);
            ReturnModel = new TrnReturnModel();
            ReturnModel.Id = edit.Id;
            ReturnModel.VRId = edit.VRId;
            ReturnModel.VetRecordNumber = edit.VetRecordNumber;
            ReturnModel.BranchId = edit.BranchId;
            ReturnModel.BranchName = edit.BranchName;
            ReturnModel.ReturnNumber = edit.ReturnNumber;
            ReturnModel.ReturnDate = edit.ReturnDate;
            ReturnModel.CustomerId = edit.CustomerId;
            ReturnModel.Particulars = edit.Particulars;
            ReturnModel.Amount = edit.Amount;
            ReturnModel.IsLocked = edit.IsLocked;
            ReturnModel.CreatedById = edit.CreatedById;
            ReturnModel.CreatedByUsername = edit.CreatedByUsername;
            ReturnModel.CreatedDateTime = edit.CreatedDateTime;
            ReturnModel.UpdatedById = edit.UpdatedById;
            ReturnModel.UpdatedByUsername = edit.UpdatedByUsername;
            ReturnModel.UpdatedDateTime = edit.UpdatedDateTime;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();

            oldRecord = auditTrail.GetObjectString(ReturnModel);
        }
        public void GetCustomerList()
        {
            ReturnModel.Customers = new ObservableCollection<MstArticleModel>();
            customerRepository.GetAll().ForEach(data => ReturnModel.Customers.Add(new MstArticleModel()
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
            if (ReturnModel.IsLocked == true)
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
                oldRecord = auditTrail.GetObjectString(ReturnModel);

                ReturnModel.IsLocked = false;
                ReturnModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                ReturnModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                ReturnModel.UpdatedDateTime = DateTime.Now;
                CreatedBy = SetCreatedBy();
                UpdatedBy = SetUpdatedBy();
                returnRepository.UpdateIsLocked(ReturnModel.Id);

                string newRecord = auditTrail.GetObjectString(ReturnModel);
                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "TrnReturn",
                    FormInformation = "TrnTrnReturnDetailView",
                    ActionInformation = "Unlock",
                    PreviousRecordInformation = oldRecord,
                    NewRecordInformation = newRecord,
                };
                auditTrail.AddRecord(auditEntity);

                LockControls();

                if (ReturnModel.Id != 0)
                {
                    Inventory inventory = new Inventory();
                    inventory.DeleteInventoryReturn(ReturnModel.Id);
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
                if (ReturnModel.ReturnDate != ""
                              && ReturnModel.CustomerId != 0
                              && ReturnModel.Particulars != "")
                {
                    if (ReturnModel.Id != 0)
                    {
                        ReturnModel.IsLocked = true;
                        ReturnModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        ReturnModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        ReturnModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        returnRepository.UpdateRecord(ReturnModel);

                        string newRecord = auditTrail.GetObjectString(ReturnModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "TrnReturn",
                            FormInformation = "TrnReturnDetailView",
                            ActionInformation = "Lock",
                            PreviousRecordInformation = oldRecord,
                            NewRecordInformation = newRecord,
                        };
                        auditTrail.AddRecord(auditEntity);

                        LockControls();

                        if (ReturnModel.Id != 0)
                        {
                            Inventory inventory = new Inventory();
                            inventory.InsertInventoryReturn(ReturnModel.Id);
                        }
                    }
                    else
                    {
                        ReturnModel.IsLocked = true;
                        ReturnModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        ReturnModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        ReturnModel.CreatedDateTime = DateTime.Now;
                        ReturnModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        ReturnModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        ReturnModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        _id = returnRepository.AddRecord(ReturnModel);
                        ReturnModel.Id = _id;

                        string newRecord = auditTrail.GetObjectString(ReturnModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "TrnReturn",
                            FormInformation = "TrnReturnDetailView",
                            ActionInformation = "Lock",
                            PreviousRecordInformation = "NA",
                            NewRecordInformation = newRecord,
                        };
                        auditTrail.AddRecord(auditEntity);

                        LockControls();

                        if (ReturnModel.Id != 0)
                        {
                            Inventory inventory = new Inventory();
                            inventory.InsertInventoryReturn(ReturnModel.Id);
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
                    if (ReturnModel.ReturnDate != ""
                      && ReturnModel.CustomerId != 0
                      && ReturnModel.Particulars != "")
                    {
                        ReturnModel.IsLocked = false;
                        ReturnModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        ReturnModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        ReturnModel.CreatedDateTime = DateTime.Now;
                        ReturnModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        ReturnModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        ReturnModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        newId = returnRepository.AddRecord(ReturnModel);

                        TrnReturnItemDetailView trnReturnItemDetailView = new TrnReturnItemDetailView(0, newId, _vrId);
                        trnReturnItemDetailView.Closed += (ss, ee) =>
                        {
                            _id = newId;
                            ReturnModel.Id = _id;
                            GetReturnItemList(_id);
                            ReturnModel.Amount = returnItemRepository.TotalAmount(_id);
                        };
                        trnReturnItemDetailView.Show();

                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "TrnReturn",
                            FormInformation = "TrnReturnDetailView",
                            ActionInformation = "Add Return Item",
                            PreviousRecordInformation = "NA",
                            NewRecordInformation = "NA",
                        };
                        auditTrail.AddRecord(auditEntity);

                        oldRecord = auditTrail.GetObjectString(ReturnModel);
                    }
                    else
                    {
                        MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    TrnReturnItemDetailView trnReturnItemDetailView = new TrnReturnItemDetailView(0, _id, _vrId);
                    trnReturnItemDetailView.Closed += (ss, ee) =>
                    {
                        GetReturnItemList(_id);
                        ReturnModel.Amount = returnItemRepository.TotalAmount(_id);
                    };
                    trnReturnItemDetailView.Show();
                }
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        public void GetReturnItemList(int returnId)
        {
            ReturnItemModel.ReturnItems = new ObservableCollection<TrnReturnItemModel>();
            returnItemRepository.GetAll(returnId).ForEach(data => ReturnItemModel.ReturnItems.Add(new TrnReturnItemModel()
            {
                Id = data.Id,
                ReturnId = data.ReturnId,
                ItemId = data.ItemId,
                Barcode = data.Barcode,
                Item = data.Item,
                Particulars = data.Particulars,
                UnitId = data.UnitId,
                Unit = data.Unit,
                Quantity = data.Quantity,
                Price = data.Price,
                Amount = data.Amount
            }));
        }
        public string SetCreatedBy()
        {
            return "Created by :  " + ReturnModel.CreatedByUsername + "  " + ReturnModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + ReturnModel.UpdatedByUsername + "  " + ReturnModel.UpdatedDateTime;
        }
        public void GetSelectedItem(int id)
        {
            var selected = returnItemRepository.Get(id);
            ReturnItemModel.SelectedReturnItem = new TrnReturnItemModel();
            ReturnItemModel.SelectedReturnItem.Id = selected.Id;
            ReturnItemModel.SelectedReturnItem.ReturnId = selected.ReturnId;
            ReturnItemModel.SelectedReturnItem.ItemId = selected.ItemId;
            ReturnItemModel.SelectedReturnItem.Particulars = selected.Particulars;
            ReturnItemModel.SelectedReturnItem.UnitId = selected.UnitId;
            ReturnItemModel.SelectedReturnItem.Quantity = selected.Quantity;
            ReturnItemModel.SelectedReturnItem.Price = selected.Price;
            ReturnItemModel.SelectedReturnItem.Amount = selected.Amount;
        }
        private void ViewSelectedItem(int id)
        {
            TrnReturnItemDetailView trnReturnItemDetailView = new TrnReturnItemDetailView(id, ReturnItemModel.SelectedReturnItem.ReturnId, _vrId);
            trnReturnItemDetailView.Closed += (ss, ee) =>
            {
                GetReturnItemList(_id);
                ReturnModel.Amount = returnItemRepository.TotalAmount(_id);
                ReturnItemModel.SelectedReturnItem = null;
            };
            trnReturnItemDetailView.Show();
        }
        private void DeleteSelectedItem(int id)
        {
            if (YesNoDialog("Delete record?", "Delete"))
            {
                returnItemRepository.DeleteRecord(id);
                GetReturnItemList(_id);
                ReturnModel.Amount = returnItemRepository.TotalAmount(_id);

                string oldRecord = auditTrail.GetObjectString(ReturnItemModel.SelectedReturnItem);
                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "TrnReturnItem",
                    FormInformation = "TrnReturnDetailView",
                    ActionInformation = "Delete Return Item",
                    PreviousRecordInformation = oldRecord,
                    NewRecordInformation = "",
                };
                auditTrail.AddRecord(auditEntity);

                ReturnItemModel.SelectedReturnItem = null;
            }
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().companyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().programVersion;
        }
    }
}
