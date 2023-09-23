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
		private string _username;
		private string _password;
		private string _fullname;
		private bool _islocked;
		private int _createdbyid;
		private DateTime _createdatetime;
		private int _updatedbyid;
		private DateTime _updatedatetime;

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
		public string UserName
		{
			get
			{
				return _username;
			}
			set
			{
				_username = value;
				OnPropertyChanged("UserName");
			}
		}
		public string Password
		{
			get
			{
				return _password;
			}
			set
			{
				_password = value;
				OnPropertyChanged("Password");
			}
		}
		public string FullName
		{
			get
			{
				return _fullname;
			}
			set
			{
				_fullname = value;
				OnPropertyChanged("FullName");
			}
		}
		public bool IsLocked
		{
			get
			{
				return _islocked;
			}
			set
			{
				_islocked = value;
				OnPropertyChanged("IsLocked");
			}
		}
		public int CreatedById
		{
			get
			{
				return _createdbyid;
			}
			set
			{
				_createdbyid = value;
				OnPropertyChanged("CreatedById");
			}
		}
		public DateTime CreatedDateTime
		{
			get
			{
				return _createdatetime;
			}
			set
			{
				_createdatetime = value;
				OnPropertyChanged("CreatedDateTime");
			}
		}
		public int UpdatedById
		{
			get
			{
				return _updatedbyid;
			}
			set
			{
				_updatedbyid = value;
				OnPropertyChanged("UpdatedById");
			}
		}
		public DateTime UpdatedDateTime
		{
			get
			{
				return _updatedatetime;
			}
			set
			{
				_updatedatetime = value;
				OnPropertyChanged("UpdatedDateTime");
			}
		}
		private ObservableCollection<MstUserModel> _users;
		public ObservableCollection<MstUserModel> Users
		{
			get
			{
				return _users;
			}
			set
			{
				_users = value;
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
