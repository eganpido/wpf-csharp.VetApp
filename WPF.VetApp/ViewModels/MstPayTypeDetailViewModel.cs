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
    public class MstPayTypeDetailViewModel : ViewModelBase
    {
        private bool canSave;
        private bool canEdit;
        private bool enableInputs;
        private string createdBy;
        private string updatedBy;
        private string companyName;
        private string programVersion;
        public int _id;
        private MstPayTypeRepository payTypeRepository;
        private MstAccountRepository accountRepository;
        private SysCurrentRepository sysCurrentRepository;
        public MstPayTypeModel PayTypeModel { get; set; }
        private ICommand editCommand;
        private ICommand saveCommand;
        public MstPayTypeDetailViewModel(int id)
        {
            _id = id;
            payTypeRepository = new MstPayTypeRepository();
            accountRepository = new MstAccountRepository();
            sysCurrentRepository = new SysCurrentRepository();
            PayTypeModel = new MstPayTypeModel();
            if (_id != 0)
            {
                GetPayType(_id);
            }
            GetAccountList();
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
        public void GetPayType(int id)
        {
            var edit = payTypeRepository.Get(id);
            PayTypeModel = new MstPayTypeModel();
            PayTypeModel.Id = edit.Id;
            PayTypeModel.PayType = edit.PayType;
            PayTypeModel.AccountId = edit.AccountId;
            PayTypeModel.Account = edit.Account;
            PayTypeModel.IsLocked = edit.IsLocked;
            PayTypeModel.CreatedById = edit.CreatedById;
            PayTypeModel.CreatedByUsername = edit.CreatedByUsername;
            PayTypeModel.CreatedDateTime = edit.CreatedDateTime;
            PayTypeModel.UpdatedById = edit.UpdatedById;
            PayTypeModel.UpdatedByUsername = edit.UpdatedByUsername;
            PayTypeModel.UpdatedDateTime = edit.UpdatedDateTime;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();
        }
        public void GetAccountList()
        {
            PayTypeModel.Accounts = new ObservableCollection<MstAccountModel>();
            accountRepository.GetAll().ForEach(data => PayTypeModel.Accounts.Add(new MstAccountModel()
            {
                Id = data.Id,
                Account = data.Account
            }));
        }
        public void LockControls()
        {
            if (PayTypeModel.IsLocked == true)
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
            PayTypeModel.IsLocked = false;
            PayTypeModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
            PayTypeModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
            PayTypeModel.UpdatedDateTime = DateTime.Now;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();
            payTypeRepository.UpdateIsLocked(PayTypeModel.Id);
            LockControls();
        }
        private void Lock()
        {
            if (_id != 0)
            {
                if (PayTypeModel.PayType != null
                    && PayTypeModel.AccountId != 0)
                {
                    PayTypeModel.IsLocked = true;
                    PayTypeModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                    PayTypeModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                    PayTypeModel.UpdatedDateTime = DateTime.Now;
                    CreatedBy = SetCreatedBy();
                    UpdatedBy = SetUpdatedBy();
                    payTypeRepository.UpdateRecord(PayTypeModel);
                    LockControls();
                }
                else
                {
                    MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                if (PayTypeModel.PayType != null
                    && PayTypeModel.AccountId != 0)
                {
                    PayTypeModel.IsLocked = true;
                    PayTypeModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                    PayTypeModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                    PayTypeModel.CreatedDateTime = DateTime.Now;
                    PayTypeModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                    PayTypeModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                    PayTypeModel.UpdatedDateTime = DateTime.Now;
                    CreatedBy = SetCreatedBy();
                    UpdatedBy = SetUpdatedBy();
                    _id = payTypeRepository.AddRecord(PayTypeModel);
                    PayTypeModel.Id = _id;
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
            return "Created by :  " + PayTypeModel.CreatedByUsername + "  " + PayTypeModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + PayTypeModel.UpdatedByUsername + "  " + PayTypeModel.UpdatedDateTime;
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().CompanyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().ProgramVersion;
        }
    }
}
