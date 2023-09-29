using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WPF.VetApp.DataAccess;
using WPF.VetApp.Models;

namespace WPF.VetApp.ViewModels
{
    public class MstAccountDetailViewModel : ViewModelBase
    {
        private bool canSave;
        private bool canEdit;
        private bool enableInputs;
        private string createdBy;
        private string updatedBy;
        public int _id;
        private MstAccountRepository itemRepository;
        private MstArticleGroupRepository articleGroupRepository;
        private MstUnitRepository unitRepository;
        private MstTaxTypeRepository taxRepository;
        private SysCurrentRepository sysCurrentRepository;
        public MstArticleModel ArticleModel { get; set; }
        private ICommand editCommand;
        private ICommand saveCommand;
    }
}
