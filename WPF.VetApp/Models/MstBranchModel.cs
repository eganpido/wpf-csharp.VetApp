using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.ViewModels;

namespace WPF.VetApp.Models
{
    public class MstBranchModel : ViewModelBase
    {
		private int id;
		private int companyId;
		private string branchCode;
		private string branch;
		private string address;
		private string contactNumber;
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
				return id;
			}
			set
			{
				id = value;
				OnPropertyChanged("Id");
			}
		}
		public int CompanyId
		{
			get
			{
				return companyId;
			}
			set
			{
				companyId = value;
				OnPropertyChanged("CompanyId");
			}
		}
		public string BranchCode
		{
			get
			{
				return branchCode;
			}
			set
			{
				branchCode = value;
				OnPropertyChanged("BranchCode");
			}
		}
		public string Branch
		{
			get
			{
				return branch;
			}
			set
			{
				branch = value;
				OnPropertyChanged("Branch");
			}
		}
		public string Address
		{
			get
			{
				return address;
			}
			set
			{
				address = value;
				OnPropertyChanged("Address");
			}
		}
		public string ContactNumber
		{
			get
			{
				return contactNumber;
			}
			set
			{
				contactNumber = value;
				OnPropertyChanged("ContactNumber");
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
		private MstBranchModel selectedBranch;
		public MstBranchModel SelectedBranch
		{
			get
			{
				return selectedBranch;
			}
			set
			{
				selectedBranch = value;
				OnPropertyChanged("SelectedBranch");
			}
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
				OnPropertyChanged("Branches");
			}
		}

		private void BranchModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("Branches");
		}
	}
}
