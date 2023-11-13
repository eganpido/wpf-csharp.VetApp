using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.DataAccess;

namespace WPF.VetApp.ViewModels
{
    public class MstCustomerPetVetRecordDetailMainViewModel : ViewModelBase
    {
        private string companyName;
        private string programVersion;
        private SysCurrentRepository sysCurrentRepository;
        public MstCustomerPetVetRecordDetailMainViewModel()
        {
            sysCurrentRepository = new SysCurrentRepository();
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
