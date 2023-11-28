using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WPF.VetApp.DataAccess;
using WPF.VetApp.Models;

namespace WPF.VetApp.ViewModels
{
    public class MstBranchDetailViewModel : ViewModelBase
    {
        private ICommand editCommand;
        private ICommand saveCommand;
        private MstBranchRepository branchRepository;
        private SysCurrentRepository syscurrentrepository;
        public MstBranchModel BranchModel { get; set; }
        private bool canSave;
        private bool canEdit;
        private bool enableInputs;
        private string createdBy;
        private string updatedBy;
        private string companyName;
        private string programVersion;
        public int _id;
        public int _companyId;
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

        public MstBranchDetailViewModel(int id, int companyId)
        {
            _id = id;
            _companyId = companyId;
            branchRepository = new MstBranchRepository();
            syscurrentrepository = new SysCurrentRepository();
            BranchModel = new MstBranchModel();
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
        }
        public void LockControls()
        {
            if (BranchModel.IsLocked == true)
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
            BranchModel.IsLocked = false;
            BranchModel.UpdatedById = syscurrentrepository.GetCurrentSettings().CurrentUserId;
            BranchModel.UpdatedByUsername = syscurrentrepository.GetCurrentSettings().CurrentUserName;
            BranchModel.UpdatedDateTime = DateTime.Now;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();
            branchRepository.UpdateIsLocked(BranchModel.Id);
            LockControls();
        }
        private void Lock()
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
