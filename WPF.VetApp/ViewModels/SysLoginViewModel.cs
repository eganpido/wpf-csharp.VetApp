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
using WPF.VetApp.Views;

namespace WPF.VetApp.ViewModels
{
    public class SysLoginViewModel
    {
        private ICommand loginCommand;
        private MstUserRepository userRepository;
        private SysCurrentRepository sysCurrentRepository;
        public SysLoginView sysLoginView;
        public MstUserModel UserModel { get; set; }
        public SysCurrentModel SysCurrentModel { get; set; }
        public ICommand LoginCommand
        {
            get
            {
                if (loginCommand == null)
                    loginCommand = new RelayCommand(param => AuthenticateUser(), null);

                return loginCommand;
            }
        }
        public SysLoginViewModel(SysLoginView loginView)
        {
            userRepository = new MstUserRepository();
            sysCurrentRepository = new SysCurrentRepository();
            UserModel = new MstUserModel();
            SysCurrentModel = new SysCurrentModel();
            sysLoginView = loginView;
            GetBranchList();
            GetSysCurrent();
        }
        public void AuthenticateUser()
        {
            if (string.IsNullOrEmpty(sysLoginView.cbBranch.Text))
            {
                MessageBox.Show("Please select branch!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                var user = userRepository.GetUser(UserModel.Username, UserModel.Password);
                if (user != null)
                {
                    if (user.IsLocked == true)
                    {
                        UserModel.Id = user.Id;
                        UserModel.Username = user.Username;
                        UpdateSysCurrentLogin();
                        SysMenuView sysMenuView = new SysMenuView();
                        sysMenuView.Show();
                        sysLoginView.Hide();
                    }
                    else
                    {
                        MessageBox.Show("User is not active!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Invalid username/password", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        public void GetBranchList()
        {
            UserModel.Branches = new ObservableCollection<MstBranchModel>();
            userRepository.GetBranches().ForEach(data => UserModel.Branches.Add(new MstBranchModel()
            {
                Id = data.Id,
                CompanyId = data.CompanyId,
                BranchCode = data.BranchCode,
                Branch = data.Branch,
                Address = data.Address,
                ContactNumber = data.ContactNumber,
                IsLocked = data.IsLocked,
                CreatedById = data.CreatedById,
                CreatedDateTime = data.CreatedDateTime,
                UpdatedById = data.UpdatedById,
                UpdatedDateTime = data.UpdatedDateTime
            }));
        }
        public void GetSysCurrent()
        {
            var currentSettings = sysCurrentRepository.GetCurrentSettings();
            SysCurrentModel.CompanyName = currentSettings.CompanyName;
            SysCurrentModel.SupportContactNumber = currentSettings.SupportContactNumber;
            SysCurrentModel.ProgramVersion = currentSettings.ProgramVersion;
            SysCurrentModel.CurrentUserId = currentSettings.CurrentUserId;
            SysCurrentModel.CurrentUserName = currentSettings.CurrentUserName;
            SysCurrentModel.CurrentBranchId = currentSettings.CurrentBranchId;
            SysCurrentModel.CurrentBranchName = currentSettings.CurrentBranchName;
            SysCurrentModel.CurrentCompanyId = currentSettings.CurrentCompanyId;
            SysCurrentModel.CurrentCompanyName = currentSettings.CurrentCompanyName;
        }
        public void UpdateSysCurrentLogin()
        {
            sysCurrentRepository.UpdateCurrentSettingsLogin(UserModel.Id,
                                                            UserModel.Username,
                                                            SysCurrentModel.CurrentBranchId);
        }
    }
}
