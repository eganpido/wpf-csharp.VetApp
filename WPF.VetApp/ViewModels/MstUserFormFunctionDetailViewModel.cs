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
        private bool canSave;
        private string companyName;
        private string programVersion;
        public int _id;
        public int _userId;
        public int _formId;
        public MstUserFormFunctionDetailView mstUserFormFunctionDetailView;
        private MstUserFormFunctionRepository userFormFunctionRepository;
        private MstFunctionRepository functionRepository;
        private SysCurrentRepository sysCurrentRepository;
        public MstUserFormFunctionModel FunctionModel { get; set; }
        private ICommand saveCommand;
        public MstUserFormFunctionDetailViewModel(int id , int userId, int formId, MstUserFormFunctionDetailView userFormFunctionDetailView)
        {
            _id = id;
            _userId = userId;
            _formId = formId;
            mstUserFormFunctionDetailView = userFormFunctionDetailView;
            userFormFunctionRepository = new MstUserFormFunctionRepository();
            functionRepository = new MstFunctionRepository();
            sysCurrentRepository = new SysCurrentRepository();
            FunctionModel = new MstUserFormFunctionModel();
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
            FunctionModel.UserId = edit.UserId;
            FunctionModel.FormId = edit.FormId;
            FunctionModel.FunctionId = edit.FunctionId;
            FunctionModel.Function = edit.Function;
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
            if (_id != 0)
            {
                if (FunctionModel.FunctionId != 0)
                {
                    userFormFunctionRepository.UpdateRecord(FunctionModel);

                    mstUserFormFunctionDetailView.Close();

                }
                else
                {
                    MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                FunctionModel.FormId = _formId;
                FunctionModel.UserId = _userId;
                userFormFunctionRepository.AddRecord(FunctionModel);

                mstUserFormFunctionDetailView.Close();

            }
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().companyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().programVersion;
        }
    }
}
