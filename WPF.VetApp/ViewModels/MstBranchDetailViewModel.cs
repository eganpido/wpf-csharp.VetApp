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

namespace WPF.VetApp.ViewModels
{
    public class MstBranchDetailViewModel : ViewModelBase
    {
        public int formId;
        public bool proceed;
        public UserRights userRights;
        private ICommand unlockCommand;
        private ICommand lockCommand;
        private MstBranchRepository branchRepository;
        private SysCurrentRepository syscurrentrepository;
        public MstBranchModel BranchModel { get; set; }
        private bool canLock;
        private bool canUnlock;
        private bool enableInputs;
        private string createdBy;
        private string updatedBy;
        private string companyName;
        private string programVersion;
        public int _id;
        public int _companyId;
        AuditTrail auditTrail;
        private string oldRecord;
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

        public MstBranchDetailViewModel(int id, int companyId)
        {
            _id = id;
            _companyId = companyId;
            userRights = new UserRights();
            formId = userRights.GetFormId("MstBranchDetailView");
            branchRepository = new MstBranchRepository();
            syscurrentrepository = new SysCurrentRepository();
            BranchModel = new MstBranchModel();
            auditTrail = new AuditTrail();
            if (_id != 0)
            {
                GetBranch(_id);
            }
            else
            {
                BranchModel.CompanyId = _companyId;
                BranchModel.BranchCode = branchRepository.BranchCode();
                BranchModel.Branch = "NA";
                BranchModel.Address = "NA";
                BranchModel.ContactNumber = "NA";
            }
            LockControls();
            SetCurrent();
        }
        public void GetBranch(int id)
        {
            var edit = branchRepository.Get(id);
            BranchModel = new MstBranchModel();
            BranchModel.Id = edit.Id;
            BranchModel.CompanyId = edit.CompanyId;
            BranchModel.BranchCode = edit.BranchCode;
            BranchModel.Branch = edit.Branch;
            BranchModel.Address = edit.Address;
            BranchModel.ContactNumber = edit.ContactNumber;
            BranchModel.IsLocked = edit.IsLocked;
            BranchModel.CreatedById = edit.CreatedById;
            BranchModel.CreatedByUsername = edit.CreatedByUsername;
            BranchModel.CreatedDateTime = edit.CreatedDateTime;
            BranchModel.UpdatedById = edit.UpdatedById;
            BranchModel.UpdatedByUsername = edit.UpdatedByUsername;
            BranchModel.UpdatedDateTime = edit.UpdatedDateTime;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();

            oldRecord = auditTrail.GetObjectString(BranchModel);
        }
        public void LockControls()
        {
            if (BranchModel.IsLocked == true)
            {
                CanLock = false;
                CanUnlock = true;
                EnableInputs = false;
            }
            else
            {
                CanLock = true;
                CanUnlock = false;
                EnableInputs = true;
            }
        }
        private void Unlock()
        {
            proceed = userRights.CanUnlock(syscurrentrepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                oldRecord = auditTrail.GetObjectString(BranchModel);

                BranchModel.IsLocked = false;
                BranchModel.UpdatedById = syscurrentrepository.GetCurrentSettings().CurrentUserId;
                BranchModel.UpdatedByUsername = syscurrentrepository.GetCurrentSettings().CurrentUserName;
                BranchModel.UpdatedDateTime = DateTime.Now;
                CreatedBy = SetCreatedBy();
                UpdatedBy = SetUpdatedBy();
                branchRepository.UpdateIsLocked(BranchModel.Id);

                string newRecord = auditTrail.GetObjectString(BranchModel);
                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = syscurrentrepository.GetCurrentSettings().CurrentUserId,
                    Username = syscurrentrepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "MstBranch",
                    FormInformation = "MstBranchDetailView",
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
            proceed = userRights.CanLock(syscurrentrepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                if (_id != 0)
                {
                    if (BranchModel.Branch != null
                      && BranchModel.Address != null
                      && BranchModel.ContactNumber != null)
                    {
                        BranchModel.IsLocked = true;
                        BranchModel.UpdatedById = syscurrentrepository.GetCurrentSettings().CurrentUserId;
                        BranchModel.UpdatedByUsername = syscurrentrepository.GetCurrentSettings().CurrentUserName;
                        BranchModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        branchRepository.UpdateRecord(BranchModel);

                        string newRecord = auditTrail.GetObjectString(BranchModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = syscurrentrepository.GetCurrentSettings().CurrentUserId,
                            Username = syscurrentrepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "MstBranch",
                            FormInformation = "MstBranchDetailView",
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
                    if (BranchModel.Branch != null
                      && BranchModel.Address != null
                      && BranchModel.ContactNumber != null)
                    {
                        BranchModel.IsLocked = true;
                        BranchModel.CreatedById = syscurrentrepository.GetCurrentSettings().CurrentUserId;
                        BranchModel.CreatedByUsername = syscurrentrepository.GetCurrentSettings().CurrentUserName;
                        BranchModel.CreatedDateTime = DateTime.Now;
                        BranchModel.UpdatedById = syscurrentrepository.GetCurrentSettings().CurrentUserId;
                        BranchModel.UpdatedByUsername = syscurrentrepository.GetCurrentSettings().CurrentUserName;
                        BranchModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        _id = branchRepository.AddRecord(BranchModel);
                        BranchModel.Id = _id;

                        string newRecord = auditTrail.GetObjectString(BranchModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = syscurrentrepository.GetCurrentSettings().CurrentUserId,
                            Username = syscurrentrepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "MstBranch",
                            FormInformation = "MstBranchDetailView",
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
        public string SetCreatedBy()
        {
            return "Created by :  " + BranchModel.CreatedByUsername + "  " + BranchModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + BranchModel.UpdatedByUsername + "  " + BranchModel.UpdatedDateTime;
        }
        public void SetCurrent()
        {
            CompanyName = syscurrentrepository.GetCurrentSettings().CompanyName;
            ProgramVersion = syscurrentrepository.GetCurrentSettings().ProgramVersion;
        }
    }
}
