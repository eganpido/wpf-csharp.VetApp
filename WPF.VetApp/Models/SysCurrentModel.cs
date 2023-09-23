using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.ViewModels;

namespace WPF.VetApp.Models
{
    public class SysCurrentModel : ViewModelBase
    {
		public string companyName;
		public string supportContactNumber;
		public string programVersion;
		private int currentUserId;
		private string currentUserName;
		private int currentBranchId;
		private string currentBranchName;
		private int currentCompanyId;
		private string currentCompanyName;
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
		public string SupportContactNumber
		{
			get
			{
				return supportContactNumber;
			}
			set
			{
				supportContactNumber = value;
				OnPropertyChanged("SupportContactNumber");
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
		public int CurrentUserId
		{
			get
			{
				return currentUserId;
			}
			set
			{
				currentUserId = value;
				OnPropertyChanged("CurrentUserId");
			}
		}
		public string CurrentUserName
		{
			get
			{
				return currentUserName;
			}
			set
			{
				currentUserName = value;
				OnPropertyChanged("CurrentUserName");
			}
		}
		public int CurrentBranchId
		{
			get
			{
				return currentBranchId;
			}
			set
			{
				currentBranchId = value;
				OnPropertyChanged("CurrentBranchId");
			}
		}
		public string CurrentBranchName
		{
			get
			{
				return currentBranchName;
			}
			set
			{
				currentBranchName = value;
				OnPropertyChanged("CurrentBranchName");
			}
		}
		public int CurrentCompanyId
		{
			get
			{
				return currentCompanyId;
			}
			set
			{
				currentCompanyId = value;
				OnPropertyChanged("CurrentCompanyId");
			}
		}
		public string CurrentCompanyName
		{
			get
			{
				return currentCompanyName;
			}
			set
			{
				currentCompanyName = value;
				OnPropertyChanged("CurrentCompanyName");
			}
		}
	}
}
