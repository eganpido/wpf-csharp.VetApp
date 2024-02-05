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
    public class TrnVetRecordPrescriptionDetailViewModel : ViewModelBase
    {
        public int formId;
        public bool proceed;
        public UserRights userRights;
        private string createdBy;
        private string updatedBy;
        private string companyName;
        private string programVersion;
        public int _id;
        public int _vrId;
        public TrnVetRecordPrescriptionDetailView trnVetRecordPrescriptionDetailView;
        private TrnVetRecordPrescriptionRepository prescriptionRepository;
        private MstItemRepository itemRepository;
        private SysCurrentRepository sysCurrentRepository;
        AuditTrail auditTrail;
        private string oldRecord;
        public TrnVetRecordPrescriptionModel PrescriptionModel { get; set; }
        private ICommand saveCommand;
        private ICommand itemSelectionChangeCommand;
        public TrnVetRecordPrescriptionDetailViewModel(int id, int vrId, TrnVetRecordPrescriptionDetailView prescriptionDetailView)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("TrnVetRecordPrescriptionDetailView");
            _id = id;
            _vrId = vrId;
            trnVetRecordPrescriptionDetailView = prescriptionDetailView;
            prescriptionRepository = new TrnVetRecordPrescriptionRepository();
            itemRepository = new MstItemRepository();
            sysCurrentRepository = new SysCurrentRepository();
            PrescriptionModel = new TrnVetRecordPrescriptionModel();
            auditTrail = new AuditTrail();
            if (_id != 0)
            {
                GetPrescription(_id);
            }
            else
            {
                decimal quantity = 1;
                decimal price = 0;
                PrescriptionModel.SortNumber = 1;
                PrescriptionModel.PrescriptionDate = DateTime.Now;
                PrescriptionModel.Quantity = string.Format("{0:#,0.00}", quantity);
                PrescriptionModel.Price = string.Format("{0:#,0.00}", price);
                PrescriptionModel.Remarks = "NA";
            }
            SetDropdown();
            SetCurrent();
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
        public ICommand SaveCommand
        {
            get
            {
                if (saveCommand == null)
                    saveCommand = new RelayCommand(param => Save(), null);

                return saveCommand;
            }
        }
        public ICommand ItemSelectionChangeCommand
        {
            get
            {
                if (itemSelectionChangeCommand == null)
                    itemSelectionChangeCommand = new RelayCommand(param => SetPrice(), null);

                return itemSelectionChangeCommand;
            }
        }
        private ObservableCollection<MstArticleModel> items;
        public ObservableCollection<MstArticleModel> Items
        {
            get
            {
                return items;
            }
            set
            {
                items = value;
                OnPropertyChanged("Items");
            }
        }
        public void GetPrescription(int id)
        {
            var edit = prescriptionRepository.Get(id);
            PrescriptionModel = new TrnVetRecordPrescriptionModel();
            PrescriptionModel.Id = edit.Id;
            PrescriptionModel.VRId = edit.VRId;
            PrescriptionModel.ItemId = edit.ItemId;
            PrescriptionModel.Item = edit.Item;
            PrescriptionModel.Quantity = edit.Quantity;
            PrescriptionModel.Price = edit.Price;
            PrescriptionModel.Remarks = edit.Remarks;
            PrescriptionModel.CreatedById = edit.CreatedById;
            PrescriptionModel.CreatedByUsername = edit.CreatedByUsername;
            PrescriptionModel.CreatedDateTime = edit.CreatedDateTime;
            PrescriptionModel.UpdatedById = edit.UpdatedById;
            PrescriptionModel.UpdatedByUsername = edit.UpdatedByUsername;
            PrescriptionModel.UpdatedDateTime = edit.UpdatedDateTime;
            PrescriptionModel.PrescriptionDate = edit.PrescriptionDate;
            PrescriptionModel.SortNumber = edit.SortNumber;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();

            oldRecord = auditTrail.GetObjectString(PrescriptionModel);
        }
        public void GetItemList()
        {
            PrescriptionModel.Items = new ObservableCollection<MstArticleModel>();
            itemRepository.GetAll().ForEach(data => PrescriptionModel.Items.Add(new MstArticleModel()
            {
                Id = data.Id,
                Article = data.Article
            }));
        }
        public void SetDropdown()
        {
            GetItemList();
        }
        private void Save()
        {
            if (string.IsNullOrEmpty(trnVetRecordPrescriptionDetailView.cbItem.Text))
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
                        if (PrescriptionModel.ItemId != 0
                          && PrescriptionModel.Quantity != null
                          && PrescriptionModel.Price != null
                          && PrescriptionModel.Remarks != "")
                        {
                            PrescriptionModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                            PrescriptionModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                            PrescriptionModel.UpdatedDateTime = DateTime.Now;
                            CreatedBy = SetCreatedBy();
                            UpdatedBy = SetUpdatedBy();
                            prescriptionRepository.UpdateRecord(PrescriptionModel);

                            trnVetRecordPrescriptionDetailView.Close();

                            string newRecord = auditTrail.GetObjectString(PrescriptionModel);
                            SysAuditTrailModel auditEntity = new SysAuditTrailModel
                            {
                                UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                                Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                                AuditDateTime = DateTime.Now,
                                TableInformation = "TrnVetRecordPrescription",
                                FormInformation = "TrnVetRecordPrescriptionDetailView",
                                ActionInformation = "Save",
                                PreviousRecordInformation = oldRecord,
                                NewRecordInformation = newRecord,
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
                        if (PrescriptionModel.ItemId != 0
                          && PrescriptionModel.Quantity != null
                          && PrescriptionModel.Price != null
                          && PrescriptionModel.Remarks != "")
                        {
                            PrescriptionModel.VRId = _vrId;
                            PrescriptionModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                            PrescriptionModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                            PrescriptionModel.CreatedDateTime = DateTime.Now;
                            PrescriptionModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                            PrescriptionModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                            PrescriptionModel.UpdatedDateTime = DateTime.Now;
                            CreatedBy = SetCreatedBy();
                            UpdatedBy = SetUpdatedBy();
                            prescriptionRepository.AddRecord(PrescriptionModel);

                            trnVetRecordPrescriptionDetailView.Close();

                            string newRecord = auditTrail.GetObjectString(PrescriptionModel);
                            SysAuditTrailModel auditEntity = new SysAuditTrailModel
                            {
                                UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                                Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                                AuditDateTime = DateTime.Now,
                                TableInformation = "TrnVetRecordPrescription",
                                FormInformation = "TrnVetRecordPrescriptionDetailView",
                                ActionInformation = "Save",
                                PreviousRecordInformation = "NA",
                                NewRecordInformation = newRecord,
                            };
                            auditTrail.AddRecord(auditEntity);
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
        public string SetCreatedBy()
        {
            return "Created by :  " + PrescriptionModel.CreatedByUsername + "  " + PrescriptionModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + PrescriptionModel.UpdatedByUsername + "  " + PrescriptionModel.UpdatedDateTime;
        }
        public void SetPrice()
        {
            var edit = itemRepository.Get(PrescriptionModel.ItemId);
            PrescriptionModel.Price = edit.Price;
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().companyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().programVersion;
        }
    }
}
