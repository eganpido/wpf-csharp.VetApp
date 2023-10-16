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
    public class TrnVetRecordServiceViewModel : ViewModelBase
    {
        public int _vrId;
        private string currentUser;
        private string currentBranch;
        private string companyName;
        private string programVersion;
        private TrnVetRecordServiceRepository serviceRepository;
        private SysCurrentRepository sysCurrentRepository;
        private ICommand selectionChangedCommand;
        private ICommand editCommand;
        private ICommand addCommand;
        private ICommand deleteCommand;
        public TrnVetRecordServiceModel ServiceModel { get; set; }
        public TrnVetRecordServiceViewModel(int vrId)
        {
            _vrId = vrId;
            serviceRepository = new TrnVetRecordServiceRepository();
            sysCurrentRepository = new SysCurrentRepository();
            ServiceModel = new TrnVetRecordServiceModel();
            YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
            GetServiceList(_vrId);
            SetCurrent();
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
        public ICommand SelectionChangedCommand
        {
            get
            {
                if (selectionChangedCommand == null)
                    selectionChangedCommand = new RelayCommand(param => GetSelectedService((int)param), null);

                return selectionChangedCommand;
            }
        }
        public ICommand EditCommand
        {
            get
            {
                if (editCommand == null)
                    editCommand = new RelayCommand(param => ViewSelectedService((int)param), null);

                return editCommand;
            }
        }
        public ICommand DeleteCommand
        {
            get
            {
                if (deleteCommand == null)
                    deleteCommand = new RelayCommand(param => DeleteSelectedService((int)param), null);

                return deleteCommand;
            }
        }
        public ICommand AddCommand
        {
            get
            {
                if (addCommand == null)
                    addCommand = new RelayCommand(param => ViewAddService(), null);

                return addCommand;
            }
        }
        public void GetServiceList(int vrId)
        {
            ServiceModel.VetRecordServices = new ObservableCollection<TrnVetRecordServiceModel>();
            serviceRepository.GetAll(vrId).ForEach(data => ServiceModel.VetRecordServices.Add(new TrnVetRecordServiceModel()
            {
                Id = data.Id,
                VRId = data.VRId,
                ServiceDate = data.ServiceDate,
                Activity = data.Activity,
                ScheduleDate = data.ScheduleDate,
                CreatedById = data.CreatedById,
                CreatedDateTime = data.CreatedDateTime,
                UpdatedById = data.UpdatedById,
                UpdatedDateTime = data.UpdatedDateTime
            }));
        }
        public void SetCurrent()
        {
            CurrentUser = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
            CurrentBranch = sysCurrentRepository.GetCurrentSettings().CurrentBranchName;
            CompanyName = sysCurrentRepository.GetCurrentSettings().CompanyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().ProgramVersion;
        }
        public void GetSelectedService(int id)
        {
            var selected = serviceRepository.Get(id);
            ServiceModel.SelectedVetRecordService = new TrnVetRecordServiceModel();
            ServiceModel.SelectedVetRecordService.Id = selected.Id;
            ServiceModel.SelectedVetRecordService.VRId = selected.VRId;
            ServiceModel.SelectedVetRecordService.ServiceDate = selected.ServiceDate;
            ServiceModel.SelectedVetRecordService.Activity = selected.Activity;
            ServiceModel.SelectedVetRecordService.ScheduleDate = selected.ScheduleDate;
            ServiceModel.SelectedVetRecordService.CreatedById = selected.CreatedById;
            ServiceModel.SelectedVetRecordService.CreatedByUsername = selected.CreatedByUsername;
            ServiceModel.SelectedVetRecordService.CreatedDateTime = selected.CreatedDateTime;
            ServiceModel.SelectedVetRecordService.UpdatedById = selected.UpdatedById;
            ServiceModel.SelectedVetRecordService.UpdatedByUsername = selected.UpdatedByUsername;
            ServiceModel.SelectedVetRecordService.UpdatedDateTime = selected.UpdatedDateTime;
        }
        private void ViewSelectedService(int id)
        {
            TrnVetRecordServiceDetailView trnVetRecordServiceDetailView = new TrnVetRecordServiceDetailView(id, _vrId);
            trnVetRecordServiceDetailView.Closed += (ss, ee) =>
            {
                GetServiceList(_vrId);
                ServiceModel.SelectedVetRecordService = null;
            };
            trnVetRecordServiceDetailView.Show();
        }
        private void DeleteSelectedService(int id)
        {
            if (YesNoDialog("Delete record?", "Delete"))
            {
                serviceRepository.DeleteRecord(id);
                GetServiceList(_vrId);
                ServiceModel.SelectedVetRecordService = null;
            }
        }
        private void ViewAddService()
        {
            TrnVetRecordServiceDetailView trnVetRecordServiceDetailView = new TrnVetRecordServiceDetailView(0, _vrId);
            trnVetRecordServiceDetailView.Closed += (ss, ee) =>
            {
                GetServiceList(_vrId);
                ServiceModel.SelectedVetRecordService = null;
            };
            trnVetRecordServiceDetailView.Show();
        }
    }
}
