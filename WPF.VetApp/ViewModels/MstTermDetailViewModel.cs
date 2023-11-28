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
    public class MstTermDetailViewModel : ViewModelBase
    {
        private bool canSave;
        private bool canEdit;
        private bool enableInputs;
        private string createdBy;
        private string updatedBy;
        private string companyName;
        private string programVersion;
        public int _id;
        private MstTermRepository termRepository;
        private SysCurrentRepository sysCurrentRepository;
        public MstTermModel TermModel { get; set; }
        private ICommand editCommand;
        private ICommand saveCommand;
        public MstTermDetailViewModel(int id)
        {
            _id = id;
            termRepository = new MstTermRepository();
            sysCurrentRepository = new SysCurrentRepository();
            TermModel = new MstTermModel();
            if (_id != 0)
            {
                GetTerm(_id);
            }
            else
            {
                TermModel.Term = "NA";
                TermModel.NumberOfDays = 0;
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
        public void GetTerm(int id)
        {
            var edit = termRepository.Get(id);
            TermModel = new MstTermModel();
            TermModel.Id = edit.Id;
            TermModel.Term = edit.Term;
            TermModel.NumberOfDays = edit.NumberOfDays;
            TermModel.IsLocked = edit.IsLocked;
            TermModel.CreatedById = edit.CreatedById;
            TermModel.CreatedByUsername = edit.CreatedByUsername;
            TermModel.CreatedDateTime = edit.CreatedDateTime;
            TermModel.UpdatedById = edit.UpdatedById;
            TermModel.UpdatedByUsername = edit.UpdatedByUsername;
            TermModel.UpdatedDateTime = edit.UpdatedDateTime;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();
        }
        public void LockControls()
        {
            if (TermModel.IsLocked == true)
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
            TermModel.IsLocked = false;
            TermModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
            TermModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
            TermModel.UpdatedDateTime = DateTime.Now;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();
            termRepository.UpdateIsLocked(TermModel.Id);
            LockControls();
        }
        private void Lock()
        {
            if (_id != 0)
            {
                if (TermModel.Term != null)
                {
                    TermModel.IsLocked = true;
                    TermModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                    TermModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                    TermModel.UpdatedDateTime = DateTime.Now;
                    CreatedBy = SetCreatedBy();
                    UpdatedBy = SetUpdatedBy();
                    termRepository.UpdateRecord(TermModel);
                    LockControls();
                }
                else
                {
                    MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                if (TermModel.Term != null)
                {
                    TermModel.IsLocked = true;
                    TermModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                    TermModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                    TermModel.CreatedDateTime = DateTime.Now;
                    TermModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                    TermModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                    TermModel.UpdatedDateTime = DateTime.Now;
                    CreatedBy = SetCreatedBy();
                    UpdatedBy = SetUpdatedBy();
                    _id = termRepository.AddRecord(TermModel);
                    TermModel.Id = _id;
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
            return "Created by :  " + TermModel.CreatedByUsername + "  " + TermModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + TermModel.UpdatedByUsername + "  " + TermModel.UpdatedDateTime;
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().CompanyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().ProgramVersion;
        }
    }
}
