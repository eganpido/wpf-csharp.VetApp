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
    public class HomeViewModel : ViewModelBase
    {
        private string currentUser;
        private string currentBranch;
        public DateTime _filterDate;
        private TrnVetRecordServiceRepository serviceRepository;
        private SysCurrentRepository sysCurrentRepository;
        private ICommand selectionChangedCommand;
        public TrnVetRecordServiceModel ServiceModel { get; set; }
        public HomeViewModel(DateTime filterDate)
        {
            _filterDate = filterDate;
            serviceRepository = new TrnVetRecordServiceRepository();
            sysCurrentRepository = new SysCurrentRepository();
            ServiceModel = new TrnVetRecordServiceModel();
            YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
            GetServiceList(_filterDate, TextFilter);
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
        private string textfilter;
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
                GetServiceList(_filterDate, TextFilter);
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
        public void GetServiceList(DateTime filterDate, string filter)
        {
            ServiceModel.VetRecordServices = new ObservableCollection<TrnVetRecordServiceModel>();
            if (filter != null)
            {
                serviceRepository.GetAllByDateFilter(filterDate, filter).ForEach(data => ServiceModel.VetRecordServices.Add(new TrnVetRecordServiceModel()
                {
                    Id = data.Id,
                    VRId = data.VRId,
                    VetRecordNumber = data.VetRecordNumber,
                    Customer = data.Customer,
                    ContactNumber = data.ContactNumber,
                    PetName = data.PetName,
                    ServiceDate = data.ServiceDate,
                    Activity = data.Activity,
                    ScheduleDate = data.ScheduleDate,
                    CreatedById = data.CreatedById,
                    CreatedByUsername = data.CreatedByUsername,
                    CreatedDateTime = data.CreatedDateTime,
                    UpdatedById = data.UpdatedById,
                    UpdatedDateTime = data.UpdatedDateTime
                }));
            }
            else
            {
                serviceRepository.GetAllByDate(filterDate).ForEach(data => ServiceModel.VetRecordServices.Add(new TrnVetRecordServiceModel()
                {
                    Id = data.Id,
                    VRId = data.VRId,
                    VetRecordNumber = data.VetRecordNumber,
                    Customer = data.Customer,
                    ContactNumber = data.ContactNumber,
                    PetName = data.PetName,
                    ServiceDate = data.ServiceDate,
                    Activity = data.Activity,
                    ScheduleDate = data.ScheduleDate,
                    CreatedById = data.CreatedById,
                    CreatedByUsername = data.CreatedByUsername,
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
        public void GetSelectedService(int id)
        {
            var selected = serviceRepository.Get(id);
            ServiceModel.SelectedVetRecordService = new TrnVetRecordServiceModel();
            ServiceModel.SelectedVetRecordService.Id = selected.Id;
            ServiceModel.SelectedVetRecordService.VRId = selected.VRId;
            ServiceModel.SelectedVetRecordService.VetRecordNumber = selected.VetRecordNumber;
            ServiceModel.SelectedVetRecordService.Customer = selected.Customer;
            ServiceModel.SelectedVetRecordService.PetName = selected.PetName;
            ServiceModel.SelectedVetRecordService.ServiceDate = selected.ServiceDate;
            ServiceModel.SelectedVetRecordService.Activity = selected.Activity;
            ServiceModel.SelectedVetRecordService.ScheduleDate = selected.ScheduleDate;
            ServiceModel.SelectedVetRecordService.CreatedById = selected.CreatedById;
            ServiceModel.SelectedVetRecordService.CreatedByUsername = selected.CreatedByUsername;
            ServiceModel.SelectedVetRecordService.CreatedDateTime = selected.CreatedDateTime;
            ServiceModel.SelectedVetRecordService.UpdatedById = selected.UpdatedById;
            ServiceModel.SelectedVetRecordService.UpdatedByUsername = selected.UpdatedByUsername;
            ServiceModel.SelectedVetRecordService.UpdatedDateTime = selected.UpdatedDateTime;

            HomeActivityDetailView homeActivityDetailView = new HomeActivityDetailView(id);
            homeActivityDetailView.ShowDialog();
        }
    }
}
