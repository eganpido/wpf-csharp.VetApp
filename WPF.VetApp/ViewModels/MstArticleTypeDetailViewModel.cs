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
    public class MstArticleTypeDetailViewModel : ViewModelBase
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
        private MstArticleTypeRepository articleTypeRepository;
        private SysCurrentRepository sysCurrentRepository;
        public MstArticleTypeModel ArticleTypeModel { get; set; }
        private ICommand unlockCommand;
        private ICommand lockCommand;
        public MstArticleTypeDetailViewModel(int id)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("MstArticleTypeDetailView");
            _id = id;
            articleTypeRepository = new MstArticleTypeRepository();
            sysCurrentRepository = new SysCurrentRepository();
            ArticleTypeModel = new MstArticleTypeModel();
            if (_id != 0)
            {
                GetArticleType(_id);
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
        public void GetArticleType(int id)
        {
            var edit = articleTypeRepository.Get(id);
            ArticleTypeModel = new MstArticleTypeModel();
            ArticleTypeModel.Id = edit.Id;
            ArticleTypeModel.ArticleType = edit.ArticleType;
            ArticleTypeModel.IsLocked = edit.IsLocked;
            ArticleTypeModel.CreatedById = edit.CreatedById;
            ArticleTypeModel.CreatedByUsername = edit.CreatedByUsername;
            ArticleTypeModel.CreatedDateTime = edit.CreatedDateTime;
            ArticleTypeModel.UpdatedById = edit.UpdatedById;
            ArticleTypeModel.UpdatedByUsername = edit.UpdatedByUsername;
            ArticleTypeModel.UpdatedDateTime = edit.UpdatedDateTime;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();
        }
        public void LockControls()
        {
            if (ArticleTypeModel.IsLocked == true)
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
                ArticleTypeModel.IsLocked = false;
                ArticleTypeModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                ArticleTypeModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                ArticleTypeModel.UpdatedDateTime = DateTime.Now;
                CreatedBy = SetCreatedBy();
                UpdatedBy = SetUpdatedBy();
                articleTypeRepository.UpdateIsLocked(ArticleTypeModel.Id);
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
                    if (ArticleTypeModel.ArticleType != null)
                    {
                        ArticleTypeModel.IsLocked = true;
                        ArticleTypeModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        ArticleTypeModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        ArticleTypeModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        articleTypeRepository.UpdateRecord(ArticleTypeModel);
                        LockControls();
                    }
                    else
                    {
                        MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    if (ArticleTypeModel.ArticleType != null)
                    {
                        ArticleTypeModel.IsLocked = true;
                        ArticleTypeModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        ArticleTypeModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        ArticleTypeModel.CreatedDateTime = DateTime.Now;
                        ArticleTypeModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        ArticleTypeModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        ArticleTypeModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        _id = articleTypeRepository.AddRecord(ArticleTypeModel);
                        ArticleTypeModel.Id = _id;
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
            return "Created by :  " + ArticleTypeModel.CreatedByUsername + "  " + ArticleTypeModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + ArticleTypeModel.UpdatedByUsername + "  " + ArticleTypeModel.UpdatedDateTime;
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().CompanyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().ProgramVersion;
        }
    }
}
