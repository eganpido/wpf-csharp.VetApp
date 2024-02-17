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
using WPF.VetApp.Reports;
using WPF.VetApp.Views;

namespace WPF.VetApp.ViewModels
{
    public class TrnDisbursementDetailViewModel : ViewModelBase
    {
        public int formId;
        public bool proceed;
        public UserRights userRights;
        private bool canLock;
        private bool canUnlock;
        private bool canRemittance;
        private bool enableInputs;
        private string createdBy;
        private string updatedBy;
        private string companyName;
        private string programVersion;
        public int _id;
        private string amount1000;
        private string amount500;
        private string amount200;
        private string amount100;
        private string amount50;
        private string amount20;
        private string amount10;
        private string amount5;
        private string amount1;
        private string amount025;
        private string amount010;
        private string amount005;
        private string amount001;
        private TrnDisbursementRepository disbursementRepository;
        private MstOtherArticleRepository otherArticleRepository;
        private MstPayTypeRepository payTypeRepository;
        private SysCurrentRepository sysCurrentRepository;
        private TrnDisbursementDetailView disbursementDetailView;
        public TrnDisbursementModel DisbursementModel { get; set; }
        private ICommand unlockCommand;
        private ICommand lockCommand;
        private ICommand remittanceCommand;
        AuditTrail auditTrail;
        private string oldRecord;
        public TrnDisbursementDetailViewModel(int id, TrnDisbursementDetailView trnDisbursementDetailView)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("TrnDisbursementDetailView");
            _id = id;
            disbursementRepository = new TrnDisbursementRepository();
            otherArticleRepository = new MstOtherArticleRepository();
            payTypeRepository = new MstPayTypeRepository();
            sysCurrentRepository = new SysCurrentRepository();
            disbursementDetailView = trnDisbursementDetailView;
            DisbursementModel = new TrnDisbursementModel();
            auditTrail = new AuditTrail();
            YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
            if (_id != 0)
            {
                GetDisbursement(_id);
            }
            else
            {
                decimal amount = 0;
                int amount1000 = 0;
                int amount500 = 0;
                int amount200 = 0;
                int amount100 = 0;
                int amount50 = 0;
                int amount20 = 0;
                int amount10 = 0;
                int amount5 = 0;
                int amount1 = 0;
                int amount025 = 0;
                int amount010 = 0;
                int amount005 = 0;
                int amount001 = 0;
                DisbursementModel.BranchId = sysCurrentRepository.GetCurrentSettings().CurrentBranchId;
                DisbursementModel.DisbursementNumber = disbursementRepository.DisbursementNumber();
                DisbursementModel.DisbursementDate = DateTime.Now.ToShortDateString();
                DisbursementModel.ArticleId = 17;
                DisbursementModel.PayTypeId = 1;
                DisbursementModel.DisbursementType = "CREDIT";
                DisbursementModel.Remarks = "NA";
                DisbursementModel.Amount = string.Format("{0:#,0.00}", amount);
                Amount1000 = string.Format("{0:0}", amount1000);
                Amount500 = string.Format("{0:0}", amount500);
                Amount200 = string.Format("{0:0}", amount200);
                Amount100 = string.Format("{0:0}", amount100);
                Amount50 = string.Format("{0:0}", amount50);
                Amount20 = string.Format("{0:0}", amount20);
                Amount10 = string.Format("{0:0}", amount10);
                Amount5 = string.Format("{0:0}", amount5);
                Amount1 = string.Format("{0:0}", amount1);
                Amount025 = string.Format("{0:0}", amount025);
                Amount010 = string.Format("{0:0}", amount010);
                Amount005 = string.Format("{0:0}", amount005);
                Amount001 = string.Format("{0:0}", amount001);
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
        public bool CanRemittance
        {
            get
            {
                return canRemittance;
            }
            set
            {
                canRemittance = value;
                OnPropertyChanged("CanRemittance");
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
        public string Amount1000
        {
            get
            {
                return amount1000;
            }
            set
            {
                amount1000 = value;
                OnPropertyChanged("Amount1000");
                if (Amount1000 != "")
                {
                    DisbursementModel.Amount1000 = Amount1000;
                    ComputeAmount();
                }
            }
        }
        public string Amount500
        {
            get
            {
                return amount500;
            }
            set
            {
                amount500 = value;
                OnPropertyChanged("Amount500");
                if (Amount500 != "")
                {
                    DisbursementModel.Amount500 = Amount500;
                    ComputeAmount();
                }
            }
        }
        public string Amount200
        {
            get
            {
                return amount200;
            }
            set
            {
                amount200 = value;
                OnPropertyChanged("Amount200");
                if (Amount200 != "")
                {
                    DisbursementModel.Amount200 = Amount200;
                    ComputeAmount();
                }
            }
        }
        public string Amount100
        {
            get
            {
                return amount100;
            }
            set
            {
                amount100 = value;
                OnPropertyChanged("Amount100");
                if (Amount100 != "")
                {
                    DisbursementModel.Amount100 = Amount100;
                    ComputeAmount();
                }
            }
        }
        public string Amount50
        {
            get
            {
                return amount50;
            }
            set
            {
                amount50 = value;
                OnPropertyChanged("Amount50");
                if (Amount50 != "")
                {
                    DisbursementModel.Amount50 = Amount50;
                    ComputeAmount();
                }
            }
        }
        public string Amount20
        {
            get
            {
                return amount20;
            }
            set
            {
                amount20 = value;
                OnPropertyChanged("Amount20");
                if (Amount20 != "")
                {
                    DisbursementModel.Amount20 = Amount20;
                    ComputeAmount();
                }
            }
        }
        public string Amount10
        {
            get
            {
                return amount10;
            }
            set
            {
                amount10 = value;
                OnPropertyChanged("Amount10");
                if (Amount10 != "")
                {
                    DisbursementModel.Amount10 = Amount10;
                    ComputeAmount();
                }
            }
        }
        public string Amount5
        {
            get
            {
                return amount5;
            }
            set
            {
                amount5 = value;
                OnPropertyChanged("Amount5");
                if (Amount5 != "")
                {
                    DisbursementModel.Amount5 = Amount5;
                    ComputeAmount();
                }
            }
        }
        public string Amount1
        {
            get
            {
                return amount1;
            }
            set
            {
                amount1 = value;
                OnPropertyChanged("Amount1");
                if (Amount1 != "")
                {
                    DisbursementModel.Amount1 = Amount1;
                    ComputeAmount();
                }
            }
        }
        public string Amount025
        {
            get
            {
                return amount025;
            }
            set
            {
                amount025 = value;
                OnPropertyChanged("Amount025");
                if (Amount025 != "")
                {
                    DisbursementModel.Amount025 = Amount025;
                    ComputeAmount();
                }
            }
        }
        public string Amount010
        {
            get
            {
                return amount010;
            }
            set
            {
                amount010 = value;
                OnPropertyChanged("Amount010");
                if (Amount010 != "")
                {
                    DisbursementModel.Amount010 = Amount010;
                    ComputeAmount();
                }
            }
        }
        public string Amount005
        {
            get
            {
                return amount005;
            }
            set
            {
                amount005 = value;
                OnPropertyChanged("Amount005");
                if (Amount005 != "")
                {
                    DisbursementModel.Amount005 = Amount005;
                    ComputeAmount();
                }
            }
        }
        public string Amount001
        {
            get
            {
                return amount001;
            }
            set
            {
                amount001 = value;
                OnPropertyChanged("Amount001");
                if (Amount001 != "")
                {
                    DisbursementModel.Amount001 = Amount001;
                    ComputeAmount();
                }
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
        public ICommand RemittanceCommand
        {
            get
            {
                if (remittanceCommand == null)
                    remittanceCommand = new RelayCommand(param => Remittance(), null);

                return remittanceCommand;
            }
        }
        public void GetDisbursement(int id)
        {
            var edit = disbursementRepository.Get(id);
            DisbursementModel = new TrnDisbursementModel();
            DisbursementModel.Id = edit.Id;
            DisbursementModel.DisbursementNumber = edit.DisbursementNumber;
            DisbursementModel.DisbursementDate = edit.DisbursementDate;
            DisbursementModel.BranchId = edit.BranchId;
            DisbursementModel.BranchName = edit.BranchName;
            DisbursementModel.ArticleId = edit.ArticleId;
            DisbursementModel.Article = edit.Article;
            DisbursementModel.PayTypeId = edit.PayTypeId;
            DisbursementModel.PayType = edit.PayType;
            DisbursementModel.DisbursementType = edit.DisbursementType;
            DisbursementModel.Remarks = edit.Remarks;
            DisbursementModel.Amount = edit.Amount;
            DisbursementModel.Amount1000 = edit.Amount1000;
            DisbursementModel.Amount500 = edit.Amount500;
            DisbursementModel.Amount200 = edit.Amount200;
            DisbursementModel.Amount100 = edit.Amount100;
            DisbursementModel.Amount50 = edit.Amount50;
            DisbursementModel.Amount20 = edit.Amount20;
            DisbursementModel.Amount10 = edit.Amount10;
            DisbursementModel.Amount5 = edit.Amount5;
            DisbursementModel.Amount1 = edit.Amount1;
            DisbursementModel.Amount025 = edit.Amount025;
            DisbursementModel.Amount010 = edit.Amount010;
            DisbursementModel.Amount005 = edit.Amount005;
            DisbursementModel.Amount001 = edit.Amount001;
            Amount1000 = edit.Amount1000;
            Amount500 = edit.Amount500;
            Amount200 = edit.Amount200;
            Amount100 = edit.Amount100;
            Amount50 = edit.Amount50;
            Amount20 = edit.Amount20;
            Amount10 = edit.Amount10;
            Amount5 = edit.Amount5;
            Amount1 = edit.Amount1;
            Amount025 = edit.Amount025;
            Amount010 = edit.Amount010;
            Amount005 = edit.Amount005;
            Amount001 = edit.Amount001;
            DisbursementModel.IsLocked = edit.IsLocked;
            DisbursementModel.CreatedById = edit.CreatedById;
            DisbursementModel.CreatedByUsername = edit.CreatedByUsername;
            DisbursementModel.CreatedDateTime = edit.CreatedDateTime;
            DisbursementModel.UpdatedById = edit.UpdatedById;
            DisbursementModel.UpdatedByUsername = edit.UpdatedByUsername;
            DisbursementModel.UpdatedDateTime = edit.UpdatedDateTime;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();

            oldRecord = auditTrail.GetObjectString(DisbursementModel);
        }
        public void GetArticleList()
        {
            DisbursementModel.Articles = new ObservableCollection<MstArticleModel>();
            otherArticleRepository.GetAll().ForEach(data => DisbursementModel.Articles.Add(new MstArticleModel()
            {
                Id = data.Id,
                Article = data.Article
            }));
        }
        public void GetPayTypeList()
        {
            DisbursementModel.PayTypes = new ObservableCollection<MstPayTypeModel>();
            payTypeRepository.GetAll().ForEach(data => DisbursementModel.PayTypes.Add(new MstPayTypeModel()
            {
                Id = data.Id,
                PayType = data.PayType
            }));
        }
        public void GetDisbursementTypeList()
        {
            DisbursementModel.DisbursementTypes = new ObservableCollection<MstDisbursementTypeModel>();
            DisbursementModel.DisbursementTypes.Add(new MstDisbursementTypeModel() { DisbursementType = "DEBIT" });
            DisbursementModel.DisbursementTypes.Add(new MstDisbursementTypeModel() { DisbursementType = "CREDIT" });
        }
        public void SetDropdown()
        {
            GetArticleList();
            GetPayTypeList();
            GetDisbursementTypeList();
        }
        public void LockControls()
        {
            if (DisbursementModel.IsLocked == true)
            {
                CanLock = false;
                CanUnlock = true;
                CanRemittance = true;
                EnableInputs = false;
            }
            else
            {
                CanLock = true;
                CanUnlock = false;
                CanRemittance = false;
                EnableInputs = true;
            }
        }
        private void Unlock()
        {
            proceed = userRights.CanUnlock(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                oldRecord = auditTrail.GetObjectString(DisbursementModel);

                DisbursementModel.IsLocked = false;
                DisbursementModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                DisbursementModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                DisbursementModel.UpdatedDateTime = DateTime.Now;
                CreatedBy = SetCreatedBy();
                UpdatedBy = SetUpdatedBy();
                disbursementRepository.UpdateIsLocked(DisbursementModel.Id);

                string newRecord = auditTrail.GetObjectString(DisbursementModel);
                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "TrnDisbursement",
                    FormInformation = "TrnCashInOutDetailView",
                    ActionInformation = "Unlock",
                    PreviousRecordInformation = oldRecord,
                    NewRecordInformation = newRecord,
                };
                auditTrail.AddRecord(auditEntity);

                LockControls();
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void Lock()
        {
            if (string.IsNullOrEmpty(disbursementDetailView.cbArticle.Text)
                || string.IsNullOrEmpty(disbursementDetailView.cbDisbursementType.Text)
                || string.IsNullOrEmpty(disbursementDetailView.cbPayType.Text))
            {
                MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                proceed = userRights.CanLock(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
                if (proceed)
                {
                    if (_id != 0)
                    {
                        if (DisbursementModel.DisbursementDate != ""
                             && DisbursementModel.ArticleId != 0
                             && DisbursementModel.PayTypeId != 0
                             && DisbursementModel.DisbursementType != ""
                             && DisbursementModel.Remarks != "")
                        {
                            DisbursementModel.IsLocked = true;
                            DisbursementModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                            DisbursementModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                            DisbursementModel.UpdatedDateTime = DateTime.Now;
                            CreatedBy = SetCreatedBy();
                            UpdatedBy = SetUpdatedBy();
                            disbursementRepository.UpdateRecord(DisbursementModel);

                            string newRecord = auditTrail.GetObjectString(DisbursementModel);
                            SysAuditTrailModel auditEntity = new SysAuditTrailModel
                            {
                                UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                                Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                                AuditDateTime = DateTime.Now,
                                TableInformation = "TrnDisbursement",
                                FormInformation = "TrnCashInOutDetailView",
                                ActionInformation = "Lock",
                                PreviousRecordInformation = oldRecord,
                                NewRecordInformation = newRecord,
                            };
                            auditTrail.AddRecord(auditEntity);

                            LockControls();
                        }
                        else
                        {
                            MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                    else
                    {
                        if (DisbursementModel.DisbursementDate != ""
                            && DisbursementModel.ArticleId != 0
                            && DisbursementModel.PayTypeId != 0
                            && DisbursementModel.DisbursementType != null
                            && DisbursementModel.Remarks != "")
                        {
                            DisbursementModel.IsLocked = true;
                            DisbursementModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                            DisbursementModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                            DisbursementModel.CreatedDateTime = DateTime.Now;
                            DisbursementModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                            DisbursementModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                            DisbursementModel.UpdatedDateTime = DateTime.Now;
                            CreatedBy = SetCreatedBy();
                            UpdatedBy = SetUpdatedBy();
                            _id = disbursementRepository.AddRecord(DisbursementModel);
                            DisbursementModel.Id = _id;

                            string newRecord = auditTrail.GetObjectString(DisbursementModel);
                            SysAuditTrailModel auditEntity = new SysAuditTrailModel
                            {
                                UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                                Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                                AuditDateTime = DateTime.Now,
                                TableInformation = "TrnDisbursement",
                                FormInformation = "TrnCashInOutDetailView",
                                ActionInformation = "Lock",
                                PreviousRecordInformation = "NA",
                                NewRecordInformation = newRecord,
                            };
                            auditTrail.AddRecord(auditEntity);

                            LockControls();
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
            return "Created by :  " + DisbursementModel.CreatedByUsername + "  " + DisbursementModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + DisbursementModel.UpdatedByUsername + "  " + DisbursementModel.UpdatedDateTime;
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().companyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().programVersion;
        }
        public void ComputeAmount()
        {
            DisbursementModel.Amount = string.Format("{0:#,0.00}", 0);
            DisbursementModel.Amount = string.Format("{0:#,0.00}", Convert.ToDecimal(DisbursementModel.Amount) + (Convert.ToInt32(DisbursementModel.Amount001) * 1 / 100));
            DisbursementModel.Amount = string.Format("{0:#,0.00}", Convert.ToDecimal(DisbursementModel.Amount) + (Convert.ToInt32(DisbursementModel.Amount005) * 5 / 100));
            DisbursementModel.Amount = string.Format("{0:#,0.00}", Convert.ToDecimal(DisbursementModel.Amount) + (Convert.ToInt32(DisbursementModel.Amount010) * 10 / 100));
            DisbursementModel.Amount = string.Format("{0:#,0.00}", Convert.ToDecimal(DisbursementModel.Amount) + (Convert.ToInt32(DisbursementModel.Amount025) * 25 / 100));
            DisbursementModel.Amount = string.Format("{0:#,0.00}", Convert.ToDecimal(DisbursementModel.Amount) + (Convert.ToInt32(DisbursementModel.Amount1) * 1));
            DisbursementModel.Amount = string.Format("{0:#,0.00}", Convert.ToDecimal(DisbursementModel.Amount) + (Convert.ToInt32(DisbursementModel.Amount5) * 5));
            DisbursementModel.Amount = string.Format("{0:#,0.00}", Convert.ToDecimal(DisbursementModel.Amount) + (Convert.ToInt32(DisbursementModel.Amount10) * 10));
            DisbursementModel.Amount = string.Format("{0:#,0.00}", Convert.ToDecimal(DisbursementModel.Amount) + (Convert.ToInt32(DisbursementModel.Amount20) * 20));
            DisbursementModel.Amount = string.Format("{0:#,0.00}", Convert.ToDecimal(DisbursementModel.Amount) + (Convert.ToInt32(DisbursementModel.Amount50) * 50));
            DisbursementModel.Amount = string.Format("{0:#,0.00}", Convert.ToDecimal(DisbursementModel.Amount) + (Convert.ToInt32(DisbursementModel.Amount100) * 100));
            DisbursementModel.Amount = string.Format("{0:#,0.00}", Convert.ToDecimal(DisbursementModel.Amount) + (Convert.ToInt32(DisbursementModel.Amount200) * 200));
            DisbursementModel.Amount = string.Format("{0:#,0.00}", Convert.ToDecimal(DisbursementModel.Amount) + (Convert.ToInt32(DisbursementModel.Amount500) * 500));
            DisbursementModel.Amount = string.Format("{0:#,0.00}", Convert.ToDecimal(DisbursementModel.Amount) + (Convert.ToInt32(DisbursementModel.Amount1000) * 1000));
        }
        private void Remittance()
        {
            proceed = userRights.CanPrint(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                if(DisbursementModel.ArticleId == 17)
                {
                    new RepRemittanceReport(DisbursementModel.Id);

                    SysAuditTrailModel auditEntity = new SysAuditTrailModel
                    {
                        UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                        Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                        AuditDateTime = DateTime.Now,
                        TableInformation = "TrnDisbursement",
                        FormInformation = "TrnCashInOutDetailView",
                        ActionInformation = "Print Remittance",
                        PreviousRecordInformation = "NA",
                        NewRecordInformation = "NA",
                    };
                    auditTrail.AddRecord(auditEntity);
                }
                else
                {
                    MessageBox.Show("Cannot proceed. Wrong Article!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
