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
    public class MstUserDetailViewModel : ViewModelBase
    {
        public int formId;
        public bool proceed;
        public UserRights userRights;
        private bool canLock;
        private bool canUnlock;
        private bool canAdd;
        private bool enableInputs;
        private string textfilter;
        private string createdBy;
        private string updatedBy;
        private string companyName;
        private string programVersion;
        public int _id;
        private MstUserRepository userRepository;
        private MstUserFormRepository userFormRepository;
        private MstUserFormFunctionRepository userFormFunctionRepository;
        private SysCurrentRepository sysCurrentRepository;
        public MstUserModel UserModel { get; set; }
        public MstUserFormModel FormModel { get; set; }
        public MstUserFormFunctionModel FunctionModel { get; set; }
        private ICommand lockCommand;
        private ICommand unlockCommand;
        private ICommand addCommand;
        private ICommand editCommand;
        private ICommand deleteCommand;
        private ICommand selectionChangedCommand;
        AuditTrail auditTrail;
        private string oldRecord;
        public MstUserDetailViewModel(int id)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("MstUserDetailView");
            _id = id;
            userRepository = new MstUserRepository();
            userFormRepository = new MstUserFormRepository();
            userFormFunctionRepository = new MstUserFormFunctionRepository();
            sysCurrentRepository = new SysCurrentRepository();
            UserModel = new MstUserModel();
            FormModel = new MstUserFormModel();
            FunctionModel = new MstUserFormFunctionModel();
            auditTrail = new AuditTrail();
            YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
            if (_id != 0)
            {
                GetUser(_id);
                GetUserFormList(TextFilter, _id);
            }
            else
            {
                UserModel.Username = "NA";
                UserModel.FullName = "NA";
            }
            LockControls();
            SetCurrent();
        }
        public string TextFilter
        {
            get
            {
                return textfilter;
            }
            set
            {
                textfilter = value;
                OnPropertyChanged("TextFilter");
                GetUserFormList(TextFilter, _id);
            }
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
        public bool CanAdd
        {
            get
            {
                return canAdd;
            }
            set
            {
                canAdd = value;
                OnPropertyChanged("CanAdd");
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
        public ICommand AddCommand
        {
            get
            {
                if (addCommand == null)
                    addCommand = new RelayCommand(param => ViewAdd(), null);

                return addCommand;
            }
        }
        public ICommand SelectionChangedCommand
        {
            get
            {
                if (selectionChangedCommand == null)
                    selectionChangedCommand = new RelayCommand(param => GetSelected((int)param), null);

                return selectionChangedCommand;
            }
        }
        public ICommand EditCommand
        {
            get
            {
                if (editCommand == null)
                    editCommand = new RelayCommand(param => ViewSelected((int)param), null);

                return editCommand;
            }
        }
        public ICommand DeleteCommand
        {
            get
            {
                if (deleteCommand == null)
                    deleteCommand = new RelayCommand(param => DeleteSelected((int)param), null);

                return deleteCommand;
            }
        }
        public void GetUser(int id)
        {
            var edit = userRepository.Get(id);
            UserModel = new MstUserModel();
            UserModel.Id = edit.Id;
            UserModel.Username = edit.Username;
            UserModel.Password = edit.Password;
            UserModel.FullName = edit.FullName;
            UserModel.IsLocked = edit.IsLocked;
            UserModel.CreatedById = edit.CreatedById;
            UserModel.CreatedByUsername = edit.CreatedByUsername;
            UserModel.CreatedDateTime = edit.CreatedDateTime;
            UserModel.UpdatedById = edit.UpdatedById;
            UserModel.UpdatedByUsername = edit.UpdatedByUsername;
            UserModel.UpdatedDateTime = edit.UpdatedDateTime;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();

            oldRecord = auditTrail.GetObjectString(UserModel);
        }
        public void LockControls()
        {
            if (UserModel.IsLocked == true)
            {
                CanLock = false;
                CanUnlock = true;
                CanAdd = false;
                EnableInputs = false;
            }
            else
            {
                CanLock = true;
                CanUnlock = false;
                CanAdd = true;
                EnableInputs = true;
            }
        }
        private void Unlock()
        {
            proceed = userRights.CanUnlock(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                oldRecord = auditTrail.GetObjectString(UserModel);

                UserModel.IsLocked = false;
                UserModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                UserModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                UserModel.UpdatedDateTime = DateTime.Now;
                CreatedBy = SetCreatedBy();
                UpdatedBy = SetUpdatedBy();
                userRepository.UpdateIsLocked(UserModel.Id);

                string newRecord = auditTrail.GetObjectString(UserModel);
                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "MstUser",
                    FormInformation = "MstUserDetailView",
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
                if (UserModel.Username != ""
                    && UserModel.Password != null
                    && UserModel.Password != ""
                    && UserModel.FullName != "")
                {
                    if (UserModel.Id != 0)
                    {
                        UserModel.IsLocked = true;
                        UserModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        UserModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        UserModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        userRepository.UpdateRecord(UserModel);

                        string newRecord = auditTrail.GetObjectString(UserModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "MstUser",
                            FormInformation = "MstUserDetailView",
                            ActionInformation = "Lock",
                            PreviousRecordInformation = oldRecord,
                            NewRecordInformation = newRecord,
                        };
                        auditTrail.AddRecord(auditEntity);

                        LockControls();
                    }
                    else
                    {
                        UserModel.IsLocked = true;
                        UserModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        UserModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        UserModel.CreatedDateTime = DateTime.Now;
                        UserModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        UserModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        UserModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        _id = userRepository.AddRecord(UserModel);
                        UserModel.Id = _id;

                        string newRecord = auditTrail.GetObjectString(UserModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "MstUser",
                            FormInformation = "MstUserDetailView",
                            ActionInformation = "Lock",
                            PreviousRecordInformation = "NA",
                            NewRecordInformation = newRecord,
                        };
                        auditTrail.AddRecord(auditEntity);

                        LockControls();
                    }
                }
                else
                {
                    MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ViewAdd()
        {
            int newId;
            proceed = userRights.CanAddLine(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                if (_id == 0)
                {
                    if (UserModel.Username != ""
                      && UserModel.Password != null
                      && UserModel.Password != ""
                      && UserModel.FullName != "")
                    {
                        UserModel.IsLocked = false;
                        UserModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        UserModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        UserModel.CreatedDateTime = DateTime.Now;
                        UserModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        UserModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        UserModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        newId = userRepository.AddRecord(UserModel);

                        MstUserFormDetailView mstUserFormDetailView = new MstUserFormDetailView(0, newId);
                        mstUserFormDetailView.Closed += (ss, ee) =>
                        {
                            _id = newId;
                            UserModel.Id = _id;
                            GetUserFormList(TextFilter, _id);
                        };
                        mstUserFormDetailView.ShowDialog();

                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "MstUser",
                            FormInformation = "MstUserDetailView",
                            ActionInformation = "Add User Form",
                            PreviousRecordInformation = "NA",
                            NewRecordInformation = "NA",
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
                    MstUserFormDetailView mstUserFormDetailView = new MstUserFormDetailView(0, _id);
                    mstUserFormDetailView.Closed += (ss, ee) =>
                    {
                        GetUserFormList(TextFilter, _id);
                    };
                    mstUserFormDetailView.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        public void GetUserFormList(string filter, int userId)
        {
            FormModel.UserForms = new ObservableCollection<MstUserFormModel>();
            if (filter != null)
            {
                userFormRepository.GetAllFilter(filter, userId).ForEach(data => FormModel.UserForms.Add(new MstUserFormModel()
                {
                    Id = data.Id,
                    UserId = data.UserId,
                    FormId = data.FormId,
                    FormName = data.FormName,
                    FormDescription = data.FormDescription
                }));
            }
            else
            {
                userFormRepository.GetAll(userId).ForEach(data => FormModel.UserForms.Add(new MstUserFormModel()
                {
                    Id = data.Id,
                    UserId = data.UserId,
                    FormId = data.FormId,
                    FormName = data.FormName,
                    FormDescription = data.FormDescription
                }));
            }
        }
        public void GetUserFormFunctionList(int userId, int formId)
        {
            FunctionModel.UserFormFunctions = new ObservableCollection<MstUserFormFunctionModel>();
            userFormFunctionRepository.GetAll(FormModel.SelectedForm.Id).ForEach(data => FunctionModel.UserFormFunctions.Add(new MstUserFormFunctionModel()
            {
                Id = data.Id,
                UserFormId = data.UserFormId,
                Function = data.Function
            }));
        }
        public string SetCreatedBy()
        {
            return "Created by :  " + UserModel.CreatedByUsername + "  " + UserModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + UserModel.UpdatedByUsername + "  " + UserModel.UpdatedDateTime;
        }
        public void GetSelected(int id)
        {
            var selected = userFormRepository.Get(id);
            FormModel.SelectedForm = new MstUserFormModel();
            FormModel.SelectedForm.Id = selected.Id;
            FormModel.SelectedForm.UserId = selected.UserId;
            FormModel.SelectedForm.FormId = selected.FormId;
            FormModel.SelectedForm.FormName = selected.FormName;
            FormModel.SelectedForm.FormDescription = selected.FormDescription;

            GetUserFormFunctionList(selected.UserId, selected.FormId);
        }
        private void ViewSelected(int id)
        {
            proceed = userRights.CanEditLine(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                MstUserFormDetailView mstUserFormDetailView = new MstUserFormDetailView(id, FormModel.SelectedForm.UserId);
                mstUserFormDetailView.Closed += (ss, ee) =>
                {
                    GetUserFormList(TextFilter, _id);
                    FormModel.SelectedForm = null;
                };
                mstUserFormDetailView.ShowDialog();
                FormModel.SelectedForm = null;
                FunctionModel.UserFormFunctions = null;
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void DeleteSelected(int id)
        {
            proceed = userRights.CanDeleteLine(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                if (YesNoDialog("Delete record?", "Delete"))
                {
                    userFormRepository.DeleteRecord(id);
                    GetUserFormList(TextFilter, _id);

                    string oldRecord = auditTrail.GetObjectString(FormModel.SelectedForm);
                    SysAuditTrailModel auditEntity = new SysAuditTrailModel
                    {
                        UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                        Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                        AuditDateTime = DateTime.Now,
                        TableInformation = "MstUser",
                        FormInformation = "MstUserDetailView",
                        ActionInformation = "Delete User Form",
                        PreviousRecordInformation = oldRecord,
                        NewRecordInformation = "",
                    };
                    auditTrail.AddRecord(auditEntity);

                    FormModel.SelectedForm = null;
                }
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().companyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().programVersion;
        }
    }
}
