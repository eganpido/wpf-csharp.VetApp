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
    public class TrnSalesInvoiceDetailViewModel : ViewModelBase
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
        private TrnSalesInvoiceRepository salesInvoiceRepository;
        private TrnSalesInvoiceItemRepository salesInvoiceItemRepository;
        private MstCustomerRepository customerRepository;
        private SysCurrentRepository sysCurrentRepository;
        public TrnSalesInvoiceModel InvoiceModel { get; set; }
        public TrnSalesInvoiceItemModel InvoiceItemModel { get; set; }
        private ICommand unlockCommand;
        private ICommand lockCommand;
        private ICommand addItemCommand;
        private ICommand editInvoiceItemCommand;
        private ICommand deleteCommand;
        private ICommand selectionChangedCommand;
        public TrnSalesInvoiceDetailViewModel(int id, int customerId, int vrId)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("TrnSalesInvoiceDetailView");
            _id = id;
            _customerId = customerId;
            _vrId = vrId;
            salesInvoiceRepository = new TrnSalesInvoiceRepository();
            salesInvoiceItemRepository = new TrnSalesInvoiceItemRepository();
            customerRepository = new MstCustomerRepository();
            sysCurrentRepository = new SysCurrentRepository();
            InvoiceModel = new TrnSalesInvoiceModel();
            InvoiceItemModel = new TrnSalesInvoiceItemModel();
            auditTrail = new AuditTrail();
            YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
            if (_id != 0)
            {
                GetInvoice(_id);
                GetSalesInvoiceItemList(_id);
            }
            else
            {
                decimal amount = 0;
                InvoiceModel.VRId = _vrId;
                InvoiceModel.BranchId = sysCurrentRepository.GetCurrentSettings().CurrentBranchId;
                InvoiceModel.SINumber = salesInvoiceRepository.SalesInvoiceNumber();
                InvoiceModel.SIDate = DateTime.Now.ToShortDateString();
                InvoiceModel.CustomerId = _customerId;
                InvoiceModel.TermId = 1;
                InvoiceModel.DocumentReference = "NA";
                InvoiceModel.ManualSINumber = "NA";
                InvoiceModel.Remarks = "NA";
                InvoiceModel.Amount = string.Format("{0:#,0.00}", amount);

                var prescriptions = salesInvoiceItemRepository.GetAllPrescriptionItemsPerDate(_vrId, DateTime.Today.ToShortDateString());
                if (prescriptions.Any())
                {
                    int newInvoiceId;
                    newInvoiceId = salesInvoiceRepository.AddRecord(InvoiceModel);
                    _id = newInvoiceId;
                    InvoiceModel.Id = _id;
                    foreach (var prescription in prescriptions)
                    {
                        TrnSalesInvoiceItemModel newInvoiceItem = new TrnSalesInvoiceItemModel()
                        {
                            SIId = newInvoiceId,
                            ItemId = prescription.ItemId,
                            Particulars = prescription.Particulars,
                            UnitId = prescription.UnitId,
                            Quantity = prescription.Quantity,
                            Cost = prescription.Cost,
                            Price = prescription.Price,
                            Amount = prescription.Amount
                        };
                        salesInvoiceItemRepository.AddRecord(newInvoiceItem);
                    }

                    GetSalesInvoiceItemList(_id);
                    InvoiceModel.Amount = salesInvoiceItemRepository.TotalAmount(_id);
                }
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
                    selectionChangedCommand = new RelayCommand(param => GetSelectedInvoiceItem((int)param), null);

                return selectionChangedCommand;
            }
        }
        public ICommand EditInvoiceItemCommand
        {
            get
            {
                if (editInvoiceItemCommand == null)
                    editInvoiceItemCommand = new RelayCommand(param => ViewSelectedInvoiceItem((int)param), null);

                return editInvoiceItemCommand;
            }
        }
        public ICommand DeleteCommand
        {
            get
            {
                if (deleteCommand == null)
                    deleteCommand = new RelayCommand(param => DeleteSelectedInvoiceItem((int)param), null);

                return deleteCommand;
            }
        }
        public void GetInvoice(int id)
        {
            var edit = salesInvoiceRepository.Get(id);
            InvoiceModel = new TrnSalesInvoiceModel();
            InvoiceModel.Id = edit.Id;
            InvoiceModel.VRId = edit.VRId;
            InvoiceModel.VetRecordNumber = edit.VetRecordNumber;
            InvoiceModel.BranchId = edit.BranchId;
            InvoiceModel.BranchName = edit.BranchName;
            InvoiceModel.SINumber = edit.SINumber;
            InvoiceModel.SIDate = edit.SIDate;
            InvoiceModel.CustomerId = edit.CustomerId;
            InvoiceModel.TermId = edit.TermId;
            InvoiceModel.DocumentReference = edit.DocumentReference;
            InvoiceModel.ManualSINumber = edit.ManualSINumber;
            InvoiceModel.Remarks = edit.Remarks;
            InvoiceModel.Amount = edit.Amount;
            InvoiceModel.IsLocked = edit.IsLocked;
            InvoiceModel.CreatedById = edit.CreatedById;
            InvoiceModel.CreatedByUsername = edit.CreatedByUsername;
            InvoiceModel.CreatedDateTime = edit.CreatedDateTime;
            InvoiceModel.UpdatedById = edit.UpdatedById;
            InvoiceModel.UpdatedByUsername = edit.UpdatedByUsername;
            InvoiceModel.UpdatedDateTime = edit.UpdatedDateTime;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();

            oldRecord = auditTrail.GetObjectString(InvoiceModel);
        }
        public void GetCustomerList()
        {
            InvoiceModel.Customers = new ObservableCollection<MstArticleModel>();
            customerRepository.GetAll().ForEach(data => InvoiceModel.Customers.Add(new MstArticleModel()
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
            if (InvoiceModel.IsLocked == true)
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
                oldRecord = auditTrail.GetObjectString(InvoiceModel);

                InvoiceModel.IsLocked = false;
                InvoiceModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                InvoiceModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                InvoiceModel.UpdatedDateTime = DateTime.Now;
                CreatedBy = SetCreatedBy();
                UpdatedBy = SetUpdatedBy();
                salesInvoiceRepository.UpdateIsLocked(InvoiceModel.Id);

                string newRecord = auditTrail.GetObjectString(InvoiceModel);
                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "TrnSalesInvoice",
                    FormInformation = "TrnChargeDetailView",
                    ActionInformation = "Unlock",
                    PreviousRecordInformation = oldRecord,
                    NewRecordInformation = newRecord,
                };
                auditTrail.AddRecord(auditEntity);

                LockControls();

                if (InvoiceModel.Id != 0)
                {
                    Inventory inventory = new Inventory();
                    inventory.DeleteInventorySalesInvoice(InvoiceModel.Id);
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
                if (InvoiceModel.SIDate != ""
                              && InvoiceModel.CustomerId != 0
                              && InvoiceModel.Remarks != "")
                {
                    if (InvoiceModel.Id != 0)
                    {
                        InvoiceModel.IsLocked = true;
                        InvoiceModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        InvoiceModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        InvoiceModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        salesInvoiceRepository.UpdateRecord(InvoiceModel);

                        oldRecord = auditTrail.GetObjectString(InvoiceModel);
                        string newRecord = auditTrail.GetObjectString(InvoiceModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "TrnSalesInvoice",
                            FormInformation = "TrnChargeDetailView",
                            ActionInformation = "Lock",
                            PreviousRecordInformation = oldRecord,
                            NewRecordInformation = newRecord,
                        };
                        auditTrail.AddRecord(auditEntity);

                        LockControls();

                        if (InvoiceModel.Id != 0)
                        {
                            Inventory inventory = new Inventory();
                            inventory.InsertInventorySalesInvoice(InvoiceModel.Id);
                        }
                    }
                    else
                    {
                        InvoiceModel.IsLocked = true;
                        InvoiceModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        InvoiceModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        InvoiceModel.CreatedDateTime = DateTime.Now;
                        InvoiceModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        InvoiceModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        InvoiceModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        _id = salesInvoiceRepository.AddRecord(InvoiceModel);
                        InvoiceModel.Id = _id;

                        string newRecord = auditTrail.GetObjectString(InvoiceModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "TrnSalesInvoice",
                            FormInformation = "TrnChargeDetailView",
                            ActionInformation = "Lock",
                            PreviousRecordInformation = "NA",
                            NewRecordInformation = newRecord,
                        };
                        auditTrail.AddRecord(auditEntity);

                        LockControls();

                        if (InvoiceModel.Id != 0)
                        {
                            Inventory inventory = new Inventory();
                            inventory.InsertInventorySalesInvoice(InvoiceModel.Id);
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
            int newInvoiceId;
            proceed = userRights.CanAddLine(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                if (_id == 0)
                {
                    if (InvoiceModel.SIDate != ""
                      && InvoiceModel.CustomerId != 0
                      && InvoiceModel.Remarks != "")
                    {
                        InvoiceModel.IsLocked = false;
                        InvoiceModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        InvoiceModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        InvoiceModel.CreatedDateTime = DateTime.Now;
                        InvoiceModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        InvoiceModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        InvoiceModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        newInvoiceId = salesInvoiceRepository.AddRecord(InvoiceModel);

                        TrnSalesInvoiceItemDetailView trnSalesInvoiceItemDetailView = new TrnSalesInvoiceItemDetailView(0, newInvoiceId);
                        trnSalesInvoiceItemDetailView.Closed += (ss, ee) =>
                        {
                            _id = newInvoiceId;
                            InvoiceModel.Id = _id;
                            GetSalesInvoiceItemList(_id);
                            InvoiceModel.Amount = salesInvoiceItemRepository.TotalAmount(_id);
                        };
                        trnSalesInvoiceItemDetailView.Show();

                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "TrnSalesInvoice",
                            FormInformation = "TrnChargeDetailView",
                            ActionInformation = "Add Charge Item",
                            PreviousRecordInformation = "NA",
                            NewRecordInformation = "NA",
                        };
                        auditTrail.AddRecord(auditEntity);
                    }
                    else
                    {
                        MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    TrnSalesInvoiceItemDetailView trnSalesInvoiceItemDetailView = new TrnSalesInvoiceItemDetailView(0, _id);
                    trnSalesInvoiceItemDetailView.Closed += (ss, ee) =>
                    {
                        GetSalesInvoiceItemList(_id);
                        InvoiceModel.Amount = salesInvoiceItemRepository.TotalAmount(_id);
                    };
                    trnSalesInvoiceItemDetailView.Show();
                }
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        public void GetSalesInvoiceItemList(int siId)
        {
            InvoiceItemModel.InvoiceItems = new ObservableCollection<TrnSalesInvoiceItemModel>();
            salesInvoiceItemRepository.GetAll(siId).ForEach(data => InvoiceItemModel.InvoiceItems.Add(new TrnSalesInvoiceItemModel()
            {
                Id = data.Id,
                SIId = data.SIId,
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
            return "Created by :  " + InvoiceModel.CreatedByUsername + "  " + InvoiceModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + InvoiceModel.UpdatedByUsername + "  " + InvoiceModel.UpdatedDateTime;
        }
        public void GetSelectedInvoiceItem(int id)
        {
            var selected = salesInvoiceItemRepository.Get(id);
            InvoiceItemModel.SelectedInvoiceItemRecord = new TrnSalesInvoiceItemModel();
            InvoiceItemModel.SelectedInvoiceItemRecord.Id = selected.Id;
            InvoiceItemModel.SelectedInvoiceItemRecord.SIId = selected.SIId;
            InvoiceItemModel.SelectedInvoiceItemRecord.ItemId = selected.ItemId;
            InvoiceItemModel.SelectedInvoiceItemRecord.Particulars = selected.Particulars;
            InvoiceItemModel.SelectedInvoiceItemRecord.UnitId = selected.UnitId;
            InvoiceItemModel.SelectedInvoiceItemRecord.Quantity = selected.Quantity;
            InvoiceItemModel.SelectedInvoiceItemRecord.Price = selected.Price;
            InvoiceItemModel.SelectedInvoiceItemRecord.Amount = selected.Amount;
        }
        private void ViewSelectedInvoiceItem(int id)
        {
            proceed = userRights.CanEditLine(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                TrnSalesInvoiceItemDetailView trnSalesInvoiceItemDetailView = new TrnSalesInvoiceItemDetailView(id, InvoiceItemModel.SelectedInvoiceItemRecord.SIId);
                trnSalesInvoiceItemDetailView.Closed += (ss, ee) =>
                {
                    GetSalesInvoiceItemList(_id);
                    InvoiceModel.Amount = salesInvoiceItemRepository.TotalAmount(_id);
                    InvoiceItemModel.SelectedInvoiceItemRecord = null;
                };
                trnSalesInvoiceItemDetailView.Show();
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void DeleteSelectedInvoiceItem(int id)
        {
            proceed = userRights.CanDeleteLine(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                if (YesNoDialog("Delete record?", "Delete"))
                {
                    salesInvoiceItemRepository.DeleteRecord(id);
                    GetSalesInvoiceItemList(_id);
                    InvoiceModel.Amount = salesInvoiceItemRepository.TotalAmount(_id);

                    string oldRecord = auditTrail.GetObjectString(InvoiceItemModel.SelectedInvoiceItemRecord);
                    SysAuditTrailModel auditEntity = new SysAuditTrailModel
                    {
                        UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                        Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                        AuditDateTime = DateTime.Now,
                        TableInformation = "TrnSalesInvoiceItem",
                        FormInformation = "TrnChargeDetailView",
                        ActionInformation = "Delete Charge Item",
                        PreviousRecordInformation = oldRecord,
                        NewRecordInformation = "",
                    };
                    auditTrail.AddRecord(auditEntity);

                    InvoiceItemModel.SelectedInvoiceItemRecord = null;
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
