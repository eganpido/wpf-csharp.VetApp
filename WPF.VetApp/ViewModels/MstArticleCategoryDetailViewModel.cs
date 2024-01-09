using System;
using System.Collections.Generic;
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
    public class MstArticleCategoryDetailViewModel : ViewModelBase
    {
        public int formId;
        public bool proceed;
        public UserRights userRights;
        private bool canLock;
        private bool canUnlock;
        private bool enableInputs;
        private string createdBy;
        private string updatedBy;
        private string companyName;
        private string programVersion;
        public int _id;
        private MstArticleCategoryRepository categoryRepository;
        private SysCurrentRepository sysCurrentRepository;
        public MstArticleCategoryModel CategoryModel { get; set; }
        private ICommand unlockCommand;
        private ICommand lockCommand;
        AuditTrail auditTrail;
        private string oldRecord;
        public MstArticleCategoryDetailViewModel(int id)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("MstArticleCategoryDetailView");
            _id = id;
            categoryRepository = new MstArticleCategoryRepository();
            sysCurrentRepository = new SysCurrentRepository();
            CategoryModel = new MstArticleCategoryModel();
            auditTrail = new AuditTrail();
            if (_id != 0)
            {
                GetCategory(_id);
            }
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
        public void GetCategory(int id)
        {
            var edit = categoryRepository.Get(id);
            CategoryModel = new MstArticleCategoryModel();
            CategoryModel.Id = edit.Id;
            CategoryModel.Category = edit.Category;
            CategoryModel.IsLocked = edit.IsLocked;
            CategoryModel.CreatedById = edit.CreatedById;
            CategoryModel.CreatedByUsername = edit.CreatedByUsername;
            CategoryModel.CreatedDateTime = edit.CreatedDateTime;
            CategoryModel.UpdatedById = edit.UpdatedById;
            CategoryModel.UpdatedByUsername = edit.UpdatedByUsername;
            CategoryModel.UpdatedDateTime = edit.UpdatedDateTime;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();

            oldRecord = auditTrail.GetObjectString(CategoryModel);
        }
        public void LockControls()
        {
            if (CategoryModel.IsLocked == true)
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
            proceed = userRights.CanUnlock(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                oldRecord = auditTrail.GetObjectString(CategoryModel);

                CategoryModel.IsLocked = false;
                CategoryModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                CategoryModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                CategoryModel.UpdatedDateTime = DateTime.Now;
                CreatedBy = SetCreatedBy();
                UpdatedBy = SetUpdatedBy();
                categoryRepository.UpdateIsLocked(CategoryModel.Id);

                string newRecord = auditTrail.GetObjectString(CategoryModel);
                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "MstArticleCategory",
                    FormInformation = "MstArticleCategoryDetailView",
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
            proceed = userRights.CanLock(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                if (_id != 0)
                {
                    if (CategoryModel.Category != null)
                    {
                        CategoryModel.IsLocked = true;
                        CategoryModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        CategoryModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        CategoryModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        categoryRepository.UpdateRecord(CategoryModel);

                        string newRecord = auditTrail.GetObjectString(CategoryModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "MstArticleCategory",
                            FormInformation = "MstArticleCategoryDetailView",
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
                    if (CategoryModel.Category != null)
                    {
                        CategoryModel.IsLocked = true;
                        CategoryModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        CategoryModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        CategoryModel.CreatedDateTime = DateTime.Now;
                        CategoryModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        CategoryModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        CategoryModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        _id = categoryRepository.AddRecord(CategoryModel);
                        CategoryModel.Id = _id;

                        string newRecord = auditTrail.GetObjectString(CategoryModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "MstArticleCategory",
                            FormInformation = "MstArticleCategoryDetailView",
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
            return "Created by :  " + CategoryModel.CreatedByUsername + "  " + CategoryModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + CategoryModel.UpdatedByUsername + "  " + CategoryModel.UpdatedDateTime;
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().CompanyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().ProgramVersion;
        }
    }
}
