using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.ViewModels;

namespace WPF.VetApp.Models
{
    public class MstUserModel : ViewModelBase
    {
		private int _id;
		private string username;
		private string password;
		private string fullName;
		private bool isLocked;
		private int createdById;
		private string createdByUsername;
		private DateTime createdDateTime;
		private int updatedById;
		private string updatedByUsername;
		private DateTime updateDateTime;

		public int Id
		{
			get
			{
				return _id;
			}
			set
			{
				_id = value;
				OnPropertyChanged("Id");
			}
		}
		public string Username
		{
			get
			{
				return username;
			}
			set
			{
				username = value;
				OnPropertyChanged("Username");
			}
		}
		public string Password
		{
			get
			{
				return password;
			}
			set
			{
				password = value;
				OnPropertyChanged("Password");
			}
		}
		public string FullName
		{
			get
			{
				return fullName;
			}
			set
			{
				fullName = value;
				OnPropertyChanged("FullName");
			}
		}
		public bool IsLocked
		{
			get
			{
				return isLocked;
			}
			set
			{
				isLocked = value;
				OnPropertyChanged("IsLocked");
			}
		}
		public int CreatedById
		{
			get
			{
				return createdById;
			}
			set
			{
				createdById = value;
				OnPropertyChanged("CreatedById");
			}
		}
		public string CreatedByUsername
		{
			get
			{
				return createdByUsername;
			}
			set
			{
				createdByUsername = value;
				OnPropertyChanged("CreatedByUsername");
			}
		}
		public DateTime CreatedDateTime
		{
			get
			{
				return createdDateTime;
			}
			set
			{
				createdDateTime = value;
				OnPropertyChanged("CreatedDateTime");
			}
		}
		public int UpdatedById
		{
			get
			{
				return updatedById;
			}
			set
			{
				updatedById = value;
				OnPropertyChanged("UpdatedById");
			}
		}
		public string UpdatedByUsername
		{
			get
			{
				return updatedByUsername;
			}
			set
			{
				updatedByUsername = value;
				OnPropertyChanged("UpdatedByUsername");
			}
		}
		public DateTime UpdatedDateTime
		{
			get
			{
				return updateDateTime;
			}
			set
			{
				updateDateTime = value;
				OnPropertyChanged("UpdatedDateTime");
			}
		}
		private MstUserModel selectedUser;
		public MstUserModel SelectedUser
		{
			get
			{
				return selectedUser;
			}
			set
			{
				selectedUser = value;
				OnPropertyChanged("SelectedUser");
			}
		}
		private ObservableCollection<MstUserModel> users;
		public ObservableCollection<MstUserModel> Users
		{
			get
			{
				return users;
			}
			set
			{
				users = value;
				OnPropertyChanged("Users");
			}
		}

		private void UserModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("Users");
		}
		private ObservableCollection<MstBranchModel> branches;
		public ObservableCollection<MstBranchModel> Branches
		{
			get
			{
				return branches;
			}
			set
			{
				branches = value;
			}
		}
	}
}
