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
    public class MstUserViewModel: ViewModelBase
    {
		public int formId;
		public bool proceed;
		public UserRights userRights;
		private string currentUser;
		private string currentBranch;
		private string textfilter;
		private MstUserRepository userRepository;
		private SysCurrentRepository sysCurrentRepository;
		private ICommand selectionChangedCommand;
		private ICommand editCommand;
		private ICommand addCommand;
		private ICommand deleteCommand;
		AuditTrail auditTrail;
		public MstUserModel UserModel { get; set; }
		public MstUserViewModel()
		{
			userRights = new UserRights();
			formId = userRights.GetFormId("MstUserListView");
			userRepository = new MstUserRepository();
			sysCurrentRepository = new SysCurrentRepository();
			UserModel = new MstUserModel();
			YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
			GetUserList(TextFilter);
			SetCurrent();
			auditTrail = new AuditTrail();
		}
		public string CurrentUser
		{
			get
			{
				return currentUser;
			}
			set
			{
				currentUser = value;
				OnPropertyChanged("CurrentUser");
			}
		}
		public string CurrentBranch
		{
			get
			{
				return currentBranch;
			}
			set
			{
				currentBranch = value;
				OnPropertyChanged("CurrentBranch");
			}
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
				GetUserList(TextFilter);
			}
		}
		public ICommand SelectionChangedCommand
		{
			get
			{
				if (selectionChangedCommand == null)
					selectionChangedCommand = new RelayCommand(param => GetSelectedUser((int)param), null);

				return selectionChangedCommand;
			}
		}
		public ICommand EditCommand
		{
			get
			{
				if (editCommand == null)
					editCommand = new RelayCommand(param => ViewSelectedUser((int)param), null);

				return editCommand;
			}
		}
		public ICommand DeleteCommand
		{
			get
			{
				if (deleteCommand == null)
					deleteCommand = new RelayCommand(param => DeleteSelectedUser((int)param), null);

				return deleteCommand;
			}
		}
		public ICommand AddCommand
		{
			get
			{
				if (addCommand == null)
					addCommand = new RelayCommand(param => ViewAddUser(), null);

				return addCommand;
			}
		}
		public void GetUserList(string filter)
		{
			UserModel.Users = new ObservableCollection<MstUserModel>();
			if (filter != null)
			{
				userRepository.GetAllFilter(filter).ForEach(data => UserModel.Users.Add(new MstUserModel()
				{
					Id = data.Id,
					Username = data.Username,
					Password = data.Password,
					FullName = data.FullName,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
					CreatedDateTime = data.CreatedDateTime,
					UpdatedById = data.UpdatedById,
					UpdatedDateTime = data.UpdatedDateTime
				}));
			}
			else
			{
				userRepository.GetAll().ForEach(data => UserModel.Users.Add(new MstUserModel()
				{
					Id = data.Id,
					Username = data.Username,
					Password = data.Password,
					FullName = data.FullName,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
					CreatedDateTime = data.CreatedDateTime,
					UpdatedById = data.UpdatedById,
					UpdatedDateTime = data.UpdatedDateTime
				}));
			}
		}
		public void SetCurrent()
		{
			CurrentUser = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
			CurrentBranch = sysCurrentRepository.GetCurrentSettings().CurrentBranchName;
		}
		public void GetSelectedUser(int id)
		{
			var selected = userRepository.Get(id);
			UserModel.SelectedUser = new MstUserModel();
			UserModel.SelectedUser.Id = selected.Id;
			UserModel.SelectedUser.Username = selected.Username;
			UserModel.SelectedUser.Password = selected.Password;
			UserModel.SelectedUser.FullName = selected.FullName;
			UserModel.SelectedUser.IsLocked = selected.IsLocked;
			UserModel.SelectedUser.CreatedById = selected.CreatedById;
			UserModel.SelectedUser.CreatedByUsername = selected.CreatedByUsername;
			UserModel.SelectedUser.CreatedDateTime = selected.CreatedDateTime;
			UserModel.SelectedUser.UpdatedById = selected.UpdatedById;
			UserModel.SelectedUser.UpdatedByUsername = selected.UpdatedByUsername;
			UserModel.SelectedUser.UpdatedDateTime = selected.UpdatedDateTime;
		}
		private void ViewSelectedUser(int id)
		{
			proceed = userRights.CanEdit(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstUserDetailView mstUserDetailView = new MstUserDetailView(id);
				mstUserDetailView.Closed += (ss, ee) =>
				{
					GetUserList(TextFilter);
					UserModel.SelectedUser = null;
				};
				mstUserDetailView.ShowDialog();
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
        }
		private void DeleteSelectedUser(int id)
		{
			proceed = userRights.CanDelete(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				if (YesNoDialog("Delete record?", "Delete"))
				{
					if (UserModel.SelectedUser.IsLocked == false)
					{
						userRepository.DeleteRecord(id);
						GetUserList(TextFilter);

						string oldRecord = auditTrail.GetObjectString(UserModel.SelectedUser);
						SysAuditTrailModel auditEntity = new SysAuditTrailModel
						{
							UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
							Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
							AuditDateTime = DateTime.Now,
							TableInformation = "MstUser",
							FormInformation = "MstUserListView",
							ActionInformation = "Delete User",
							PreviousRecordInformation = oldRecord,
							NewRecordInformation = "NA",
						};
						auditTrail.AddRecord(auditEntity);

						UserModel.SelectedUser = null;
					}
					else
					{
						MessageBox.Show("Cannot proceed! Please unlock first before deleting.", "Delete", MessageBoxButton.OK, MessageBoxImage.Error);
					}
				}
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void ViewAddUser()
		{
			proceed = userRights.CanAdd(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstUserDetailView mstUserDetailView = new MstUserDetailView(0);
				mstUserDetailView.Closed += (ss, ee) =>
				{
					GetUserList(TextFilter);

					SysAuditTrailModel auditEntity = new SysAuditTrailModel
					{
						UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
						Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
						AuditDateTime = DateTime.Now,
						TableInformation = "MstUser",
						FormInformation = "MstUserListView",
						ActionInformation = "Add User",
						PreviousRecordInformation = "NA",
						NewRecordInformation = "NA",
					};
					auditTrail.AddRecord(auditEntity);

					UserModel.SelectedUser = null;
				};
				mstUserDetailView.ShowDialog();
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
        }
	}
}
