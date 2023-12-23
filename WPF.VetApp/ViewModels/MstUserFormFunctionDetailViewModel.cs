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
    public class MstUserFormFunctionDetailViewModel : ViewModelBase
    {
        public int formId;
        public bool proceed;
        public UserRights userRights;
        private bool canSave;
        private string companyName;
        private string programVersion;
        public int _id;
        public int _userFormId;
        public MstUserFormFunctionDetailView mstUserFormFunctionDetailView;
        private MstUserFormFunctionRepository userFormFunctionRepository;
        private MstFunctionRepository functionRepository;
        private SysCurrentRepository sysCurrentRepository;
        public MstUserFormFunctionModel FunctionModel { get; set; }
        private ICommand saveCommand;
        AuditTrail auditTrail;
        private string oldRecord;
        public MstUserFormFunctionDetailViewModel(int id, int userFormId, MstUserFormFunctionDetailView userFormFunctionDetailView)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("MstUserFormFunctionDetailView");
            _id = id;
            _userFormId = userFormId;
            mstUserFormFunctionDetailView = userFormFunctionDetailView;
            userFormFunctionRepository = new MstUserFormFunctionRepository();
            functionRepository = new MstFunctionRepository();
            sysCurrentRepository = new SysCurrentRepository();
            FunctionModel = new MstUserFormFunctionModel();
            auditTrail = new AuditTrail();
            YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
            if (_id != 0)
            {
                GetUserFormFunction(_id);
            }
            GetFunctionList();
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
        public void GetUserFormFunction(int id)
        {
            var edit = userFormFunctionRepository.Get(id);
            FunctionModel = new MstUserFormFunctionModel();
            FunctionModel.Id = edit.Id;
            FunctionModel.UserFormId = edit.UserFormId;
            FunctionModel.FunctionId = edit.FunctionId;
            FunctionModel.Function = edit.Function;

            oldRecord = auditTrail.GetObjectString(FunctionModel);
        }
        public void GetFunctionList()
        {
            FunctionModel.Functions = new ObservableCollection<MstFunctionModel>();
            functionRepository.GetAll().ForEach(data => FunctionModel.Functions.Add(new MstFunctionModel()
            {
                Id = data.Id,
                UserFunction = data.UserFunction
            }));
        }
        private void Save()
        {
            if (string.IsNullOrEmpty(mstUserFormFunctionDetailView.cbFunction.Text))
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
                        if (FunctionModel.FunctionId != 0)
                        {
                            userFormFunctionRepository.UpdateRecord(FunctionModel);

                            mstUserFormFunctionDetailView.Close();

                            string newRecord = auditTrail.GetObjectString(FunctionModel);
                            SysAuditTrailModel auditEntity = new SysAuditTrailModel
                            {
                                UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                                Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                                AuditDateTime = DateTime.Now,
                                TableInformation = "MstUserFormFunction",
                                FormInformation = "MstUserFormFunctionDetailView",
                                ActionInformation = "Save",
                                PreviousRecordInformation = oldRecord,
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
                        if (FunctionModel.FunctionId != 0)
                        {
                            FunctionModel.Id = _id;
                            FunctionModel.UserFormId = _userFormId;
                            userFormFunctionRepository.AddRecord(FunctionModel);

                            mstUserFormFunctionDetailView.Close();

                            string newRecord = auditTrail.GetObjectString(FunctionModel);
                            SysAuditTrailModel auditEntity = new SysAuditTrailModel
                            {
                                UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                                Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                                AuditDateTime = DateTime.Now,
                                TableInformation = "MstUserFormFunction",
                                FormInformation = "MstUserFormFunctionDetailView",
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
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().companyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().programVersion;
        }
    }
}
