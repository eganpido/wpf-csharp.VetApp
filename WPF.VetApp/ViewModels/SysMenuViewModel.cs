using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.DataAccess;
using WPF.VetApp.Models;

namespace WPF.VetApp.ViewModels
{
    public class SysMenuViewModel : ViewModelBase
    {
		private string companyName;
		private string programVersion;
        private SysCurrentRepository sysCurrentRepository;
        public SysCurrentModel SysCurrentModel { get; set; }
        public SysMenuViewModel()
        {
            sysCurrentRepository = new SysCurrentRepository();
            SysCurrentModel = new SysCurrentModel();
			SetCurrent();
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
		public void SetCurrent()
		{
			CompanyName = sysCurrentRepository.GetCurrentSettings().CompanyName;
			ProgramVersion = sysCurrentRepository.GetCurrentSettings().ProgramVersion;
		}
	}
}
