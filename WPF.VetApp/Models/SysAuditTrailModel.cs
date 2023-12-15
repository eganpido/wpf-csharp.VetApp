using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.ViewModels;

namespace WPF.VetApp.Models
{
    public class SysAuditTrailModel : ViewModelBase
    {
		public int Id;
		public int UserId;
		public string Username;
		public DateTime AuditDateTime;
		public string TableInformation;
		public string FormInformation;
		public string ActionInformation;
		public string PreviousRecordInformation;
		public string NewRecordInformation;
	}
}
