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
    public class TrnCollectionLineDetailViewModel : ViewModelBase
    {
        public int formId;
        public bool proceed;
        public UserRights userRights;
        public int _id;
        public int _orId;
        public decimal balanceAmount;
        public decimal paidAmount;
        private string companyName;
        private string programVersion;
        public TrnCollectionLineDetailView trnCollectionLineDetailView;
        private TrnCollectionLineRepository collectionLineRepository;
        private SysCurrentRepository sysCurrentRepository;
        private MstPayTypeRepository payTypeRepository;
        public TrnCollectionLineModel CollectionLineModel { get; set; }
        private ICommand saveCommand;
        AuditTrail auditTrail;
        private string oldRecord;
        public TrnCollectionLineDetailViewModel(int id, int orId, TrnCollectionLineDetailView collectionLineDetailView, decimal salesBalanceAmount)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("TrnCollectionLineDetailView");
            _id = id;
            _orId = orId;
            balanceAmount = salesBalanceAmount;
            trnCollectionLineDetailView = collectionLineDetailView;
            collectionLineRepository = new TrnCollectionLineRepository();
            payTypeRepository = new MstPayTypeRepository();
            sysCurrentRepository = new SysCurrentRepository();
            CollectionLineModel = new TrnCollectionLineModel();
            auditTrail = new AuditTrail();
            if (_id != 0)
            {
                GetCollectionLine(_id);
            }
            else
            {
                decimal amount = 0;
                decimal changeAmount = 0;
                CollectionLineModel.PayTypeId = 1;
                CollectionLineModel.Amount = string.Format("{0:#,0.00}", amount);
                CollectionLineModel.ChangeAmount = string.Format("{0:#,0.00}", changeAmount);
                CollectionLineModel.Particulars = "NA";
                CollectionLineModel.CheckNumber = "NA";
                CollectionLineModel.CheckDate = DateTime.Now.ToShortDateString();
                CollectionLineModel.CheckBank = "NA";
            }
            SetDropdown();
            SetCurrent();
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
        public decimal PaidAmount
        {
            get
            {
                return paidAmount;
            }
            set
            {
                paidAmount = value;
                OnPropertyChanged("PaidAmount");
                ComputeChangeAmount();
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
        public void GetCollectionLine(int id)
        {
            var edit = collectionLineRepository.Get(id);
            CollectionLineModel = new TrnCollectionLineModel();
            CollectionLineModel.Id = edit.Id;
            CollectionLineModel.ORId = edit.ORId;
            CollectionLineModel.PayTypeId = edit.PayTypeId;
            CollectionLineModel.PayType = edit.PayType;
            CollectionLineModel.ReceivedAmount = edit.ReceivedAmount;
            PaidAmount = Convert.ToDecimal(edit.ReceivedAmount);
            CollectionLineModel.ChangeAmount = edit.ChangeAmount;
            CollectionLineModel.Amount = edit.Amount;
            CollectionLineModel.Particulars = edit.Particulars;
            CollectionLineModel.CheckNumber = edit.CheckNumber;
            CollectionLineModel.CheckDate = edit.CheckDate;
            CollectionLineModel.CheckBank = edit.CheckBank;

            oldRecord = auditTrail.GetObjectString(CollectionLineModel);
        }
        public void GetPayTypeList()
        {
            CollectionLineModel.PayTypes = new ObservableCollection<MstPayTypeModel>();
            payTypeRepository.GetAll().ForEach(data => CollectionLineModel.PayTypes.Add(new MstPayTypeModel()
            {
                Id = data.Id,
                PayType = data.PayType
            }));
        }
        public void SetDropdown()
        {
            GetPayTypeList();
        }
        private void Save()
        {
            if (string.IsNullOrEmpty(trnCollectionLineDetailView.cbPayType.Text))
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
                        if (CollectionLineModel.PayTypeId != 0
                          && CollectionLineModel.Amount != null
                          && CollectionLineModel.CheckNumber != ""
                          && CollectionLineModel.CheckDate != null
                          && CollectionLineModel.CheckBank != "")
                        {
                            collectionLineRepository.UpdateRecord(CollectionLineModel);

                            trnCollectionLineDetailView.Close();

                            string newRecord = auditTrail.GetObjectString(CollectionLineModel);
                            SysAuditTrailModel auditEntity = new SysAuditTrailModel
                            {
                                UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                                Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                                AuditDateTime = DateTime.Now,
                                TableInformation = "TrnCollectionLine",
                                FormInformation = "TrnCollectionLineDetailView",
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
                        if (CollectionLineModel.PayTypeId != 0
                          && CollectionLineModel.Amount != null
                          && CollectionLineModel.CheckNumber != ""
                          && CollectionLineModel.CheckDate != null
                          && CollectionLineModel.CheckBank != "")
                        {
                            CollectionLineModel.ORId = _orId;
                            collectionLineRepository.AddRecord(CollectionLineModel);

                            trnCollectionLineDetailView.Close();

                            string newRecord = auditTrail.GetObjectString(CollectionLineModel);
                            SysAuditTrailModel auditEntity = new SysAuditTrailModel
                            {
                                UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                                Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                                AuditDateTime = DateTime.Now,
                                TableInformation = "TrnCollectionLine",
                                FormInformation = "TrnCollectionLineDetailView",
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
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().companyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().programVersion;
        }
        public void ComputeChangeAmount()
        {
            decimal changeAmount;
            decimal _balanceAmount;
            _balanceAmount = balanceAmount;
            if(PaidAmount < _balanceAmount)
            {
                changeAmount = 0;
            }
            else
            {
                changeAmount = PaidAmount - _balanceAmount;
            }
            CollectionLineModel.ReceivedAmount = string.Format("{0:#,0.00}", PaidAmount);
            CollectionLineModel.ChangeAmount = string.Format("{0:#,0.00}", changeAmount);
            decimal amount = Convert.ToDecimal(CollectionLineModel.ReceivedAmount) - Convert.ToDecimal(CollectionLineModel.ChangeAmount);
            CollectionLineModel.Amount = string.Format("{0:#,0.00}", amount);
        }
    }
}
