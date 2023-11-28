using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WPF.VetApp.DataAccess;
using WPF.VetApp.Models;

namespace WPF.VetApp.ViewModels
{
    public class MstArticleCategoryDetailViewModel : ViewModelBase
    {
        private bool canSave;
        private bool canEdit;
        private bool enableInputs;
        private string createdBy;
        private string updatedBy;
        private string companyName;
        private string programVersion;
        public int _id;
        private MstArticleCategoryRepository categoryRepository;
        private SysCurrentRepository sysCurrentRepository;
        public MstArticleCategoryModel CategoryModel { get; set; }
        private ICommand editCommand;
        private ICommand saveCommand;
        public MstArticleCategoryDetailViewModel(int id)
        {
            _id = id;
            categoryRepository = new MstArticleCategoryRepository();
            sysCurrentRepository = new SysCurrentRepository();
            CategoryModel = new MstArticleCategoryModel();
            if (_id != 0)
            {
                GetCategory(_id);
            }
            LockControls();
            SetCurrent();
        }
        public bool CanSave
        {
            get
            {
                return canSave;
            }
            set
            {
                canSave = value;
                OnPropertyChanged("CanSave");
            }
        }
        public bool CanEdit
        {
            get
            {
                return canEdit;
            }
            set
            {
                canEdit = value;
                OnPropertyChanged("CanEdit");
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
        public ICommand EditCommand
        {
            get
            {
                if (editCommand == null)
                    editCommand = new RelayCommand(param => Unlock(), null);

                return editCommand;
            }
        }
        public ICommand SaveCommand
        {
            get
            {
                if (saveCommand == null)
                    saveCommand = new RelayCommand(param => Lock(), null);

                return saveCommand;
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
        }
        public void LockControls()
        {
            if (CategoryModel.IsLocked == true)
            {
                CanSave = false;
                CanEdit = true;
                EnableInputs = false;
            }
            else
            {
                CanSave = true;
                CanEdit = false;
                EnableInputs = true;
            }
        }
        private void Unlock()
        {
            CategoryModel.IsLocked = false;
            CategoryModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
            CategoryModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
            CategoryModel.UpdatedDateTime = DateTime.Now;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();
            categoryRepository.UpdateIsLocked(CategoryModel.Id);
            LockControls();
        }
        private void Lock()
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
                    LockControls();
                }
                else
                {
                    MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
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
