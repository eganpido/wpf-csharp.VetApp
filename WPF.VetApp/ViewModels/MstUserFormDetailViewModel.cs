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
    public class MstUserFormDetailViewModel : ViewModelBase
    {
        public int formId;
        public bool proceed;
        public UserRights userRights;
        private bool canSave;
        private bool canAdd;
        private string companyName;
        private string programVersion;
        public int _id;
        public int _userId;
        public MstUserFormDetailView mstUserFormDetailView;
        private SysFormRepository formRepository;
        private MstUserFormRepository userFormRepository;
        private MstUserFormFunctionRepository userFormFunctionRepository;
        private SysCurrentRepository sysCurrentRepository;
        public MstUserFormModel FormModel { get; set; }
        public MstUserFormFunctionModel FunctionModel { get; set; }
        private ICommand saveCommand;
        private ICommand addCommand;
        private ICommand editCommand;
        private ICommand deleteCommand;
        private ICommand selectionChangedCommand;
        AuditTrail auditTrail;
        private string oldRecord;
        public MstUserFormDetailViewModel(int id, int userId, MstUserFormDetailView userFormDetailView)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("MstUserFormDetailView");
            _id = id;
            _userId = userId;
            mstUserFormDetailView = userFormDetailView;
            formRepository = new SysFormRepository();
            userFormRepository = new MstUserFormRepository();
            userFormFunctionRepository = new MstUserFormFunctionRepository();
            sysCurrentRepository = new SysCurrentRepository();
            FormModel = new MstUserFormModel();
            FunctionModel = new MstUserFormFunctionModel();
            auditTrail = new AuditTrail();
            YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
            if (_id != 0)
            {
                GetUserForm(_id);
                GetUserFormFunctionList();
            }
            else
            {
                FormModel.UserId = _userId;
            }
            GetFormList();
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
        public ICommand SaveCommand
        {
            get
            {
                if (saveCommand == null)
                    saveCommand = new RelayCommand(param => Save(), null);

                return saveCommand;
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
        public void GetUserForm(int id)
        {
            var edit = userFormRepository.Get(id);
            FormModel = new MstUserFormModel();
            FormModel.Id = edit.Id;
            FormModel.UserId = edit.UserId;
            FormModel.FormId = edit.FormId;
            FormModel.FormName = edit.FormName;
            FormModel.FormDescription = edit.FormDescription;

            oldRecord = auditTrail.GetObjectString(FormModel);
        }
        public void GetFormList()
        {
            FormModel.Forms = new ObservableCollection<SysFormModel>();
            formRepository.GetAll().ForEach(data => FormModel.Forms.Add(new SysFormModel()
            {
                Id = data.Id,
                FormName = data.FormName,
                FormDescription = data.FormDescription
            }));
        }
        public void GetUserFormFunctionList()
        {
            FunctionModel.UserFormFunctions = new ObservableCollection<MstUserFormFunctionModel>();
            userFormFunctionRepository.GetAll(_id).ForEach(data => FunctionModel.UserFormFunctions.Add(new MstUserFormFunctionModel()
            {
                Id = data.Id,
                UserFormId = data.UserFormId,
                FunctionId = data.FunctionId,
                Function = data.Function
            }));
        }
        private void Save()
        {
            if (string.IsNullOrEmpty(mstUserFormDetailView.cbForm.Text))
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
                        if (FormModel.FormId != 0)
                        {
                            userFormRepository.UpdateRecord(FormModel);

                            mstUserFormDetailView.Close();

                            string newRecord = auditTrail.GetObjectString(FormModel);
                            SysAuditTrailModel auditEntity = new SysAuditTrailModel
                            {
                                UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                                Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                                AuditDateTime = DateTime.Now,
                                TableInformation = "MstUserForm",
                                FormInformation = "MstUserFormDetailView",
                                ActionInformation = "Save",
                                PreviousRecordInformation = oldRecord != null ? oldRecord : "NA" ,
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
                        if (FormModel.FormId != 0)
                        {
                            userFormRepository.AddRecord(FormModel);

                            mstUserFormDetailView.Close();

                            string newRecord = auditTrail.GetObjectString(FormModel);
                            SysAuditTrailModel auditEntity = new SysAuditTrailModel
                            {
                                UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                                Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                                AuditDateTime = DateTime.Now,
                                TableInformation = "MstUserForm",
                                FormInformation = "MstUserFormDetailView",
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
        private void ViewAdd()
        {
            int newId;
            proceed = userRights.CanAddLine(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                if (_id == 0)
                {
                    if (FormModel.FormId != 0)
                    {
                        FormModel.UserId = _userId;
                        newId = userFormRepository.AddRecord(FormModel);

                        MstUserFormFunctionDetailView mstUserFormFunctionDetailView = new MstUserFormFunctionDetailView(0, newId);
                        mstUserFormFunctionDetailView.Closed += (ss, ee) =>
                        {
                            _id = newId;
                            FormModel.Id = _id;
                            GetUserFormFunctionList();
                        };
                        mstUserFormFunctionDetailView.ShowDialog();

                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "MstUserForm",
                            FormInformation = "MstUserFormDetailView",
                            ActionInformation = "Add Function",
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
                    MstUserFormFunctionDetailView mstUserFormFunctionDetailView = new MstUserFormFunctionDetailView(0, _id);
                    mstUserFormFunctionDetailView.Closed += (ss, ee) =>
                    {
                        GetUserFormFunctionList();
                        FunctionModel.SelectedFunction = null;
                    };
                    mstUserFormFunctionDetailView.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        public void GetSelected(int id)
        {
            var selected = userFormFunctionRepository.Get(id);
            FunctionModel.SelectedFunction = new MstUserFormFunctionModel();
            FunctionModel.SelectedFunction.Id = selected.Id;
            FunctionModel.SelectedFunction.UserFormId = selected.UserFormId;
            FunctionModel.SelectedFunction.FunctionId = selected.FunctionId;
            FunctionModel.SelectedFunction.Function = selected.Function;
        }
        private void ViewSelected(int id)
        {
            proceed = userRights.CanEditLine(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                MstUserFormFunctionDetailView mstUserFormFunctionDetailView = new MstUserFormFunctionDetailView(id, FunctionModel.SelectedFunction.UserFormId);
                mstUserFormFunctionDetailView.Closed += (ss, ee) =>
                {
                    GetUserFormFunctionList();
                    FunctionModel.SelectedFunction = null;
                };
                mstUserFormFunctionDetailView.ShowDialog();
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
                    userFormFunctionRepository.DeleteRecord(id);
                    GetUserFormFunctionList();

                    string oldRecord = auditTrail.GetObjectString(FunctionModel.SelectedFunction);
                    SysAuditTrailModel auditEntity = new SysAuditTrailModel
                    {
                        UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                        Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                        AuditDateTime = DateTime.Now,
                        TableInformation = "MstUserForm",
                        FormInformation = "MstUserFormDetailView",
                        ActionInformation = "Delete User Form Function",
                        PreviousRecordInformation = oldRecord,
                        NewRecordInformation = "",
                    };
                    auditTrail.AddRecord(auditEntity);

                    FunctionModel.SelectedFunction = null;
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
