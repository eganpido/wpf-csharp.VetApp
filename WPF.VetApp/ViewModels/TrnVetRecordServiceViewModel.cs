using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WPF.VetApp.Business;
using WPF.VetApp.DataAccess;
using WPF.VetApp.Models;
using WPF.VetApp.Views;

namespace WPF.VetApp.ViewModels
{
    public class TrnVetRecordServiceViewModel : ViewModelBase
    {
        public int formId;
        public bool proceed;
        public UserRights userRights;
        public int _vrId;
        private TrnVetRecordServiceRepository serviceRepository;
        private SysCurrentRepository sysCurrentRepository;
        private ICommand selectionChangedCommand;
        private ICommand editCommand;
        private ICommand addCommand;
        private ICommand deleteCommand;
        AuditTrail auditTrail;
        public TrnVetRecordServiceModel ServiceModel { get; set; }
        public TrnVetRecordServiceViewModel(int vrId)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("TrnVetRecordServiceListView");
            _vrId = vrId;
            serviceRepository = new TrnVetRecordServiceRepository();
            sysCurrentRepository = new SysCurrentRepository();
            ServiceModel = new TrnVetRecordServiceModel();
            auditTrail = new AuditTrail();
            YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
            GetServiceList(_vrId);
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
            proceed = userRights.CanEdit(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                TrnVetRecordServiceDetailView trnVetRecordServiceDetailView = new TrnVetRecordServiceDetailView(id, _vrId);
                trnVetRecordServiceDetailView.Closed += (ss, ee) =>
                {
                    GetServiceList(_vrId);
                    ServiceModel.SelectedVetRecordService = null;
                };
                trnVetRecordServiceDetailView.ShowDialog();
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void DeleteSelectedService(int id)
        {
            proceed = userRights.CanDelete(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                if (YesNoDialog("Delete record?", "Delete"))
                {
                    serviceRepository.DeleteRecord(id);
                    GetServiceList(_vrId);

                    string oldRecord = auditTrail.GetObjectString(ServiceModel.SelectedVetRecordService);
                    SysAuditTrailModel auditEntity = new SysAuditTrailModel
                    {
                        UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                        Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                        AuditDateTime = DateTime.Now,
                        TableInformation = "TrnVetRecordService",
                        FormInformation = "TrnVetRecordServiceListView",
                        ActionInformation = "Delete Service",
                        PreviousRecordInformation = oldRecord,
                        NewRecordInformation = "NA",
                    };
                    auditTrail.AddRecord(auditEntity);

                    ServiceModel.SelectedVetRecordService = null;
                }
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ViewAddService()
        {
            proceed = userRights.CanAdd(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                TrnVetRecordServiceDetailView trnVetRecordServiceDetailView = new TrnVetRecordServiceDetailView(0, _vrId);
                trnVetRecordServiceDetailView.Closed += (ss, ee) =>
                {
                    GetServiceList(_vrId);
                    ServiceModel.SelectedVetRecordService = null;
                };
                trnVetRecordServiceDetailView.ShowDialog();

                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "TrnVetRecordService",
                    FormInformation = "TrnVetRecordServiceListView",
                    ActionInformation = "Add Service",
                    PreviousRecordInformation = "NA",
                    NewRecordInformation = "NA",
                };
                auditTrail.AddRecord(auditEntity);
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
