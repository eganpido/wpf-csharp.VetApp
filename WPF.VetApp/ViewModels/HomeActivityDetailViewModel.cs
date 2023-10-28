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
    public class HomeActivityDetailViewModel : ViewModelBase
    {
        private string createdBy;
        private string updatedBy;
        private string companyName;
        private string programVersion;
        public int _id;
        private TrnVetRecordServiceRepository serviceRepository;
        private SysCurrentRepository sysCurrentRepository;
        public TrnVetRecordServiceModel ServiceModel { get; set; }
        public HomeActivityDetailViewModel(int id)
        {
            _id = id;
            serviceRepository = new TrnVetRecordServiceRepository();
            sysCurrentRepository = new SysCurrentRepository();
            ServiceModel = new TrnVetRecordServiceModel();
            GetService(_id);
            SetCurrent();
        }
        public string CreatedBy
        {
            get
            {
                return createdBy;
            }
            set
            {
                createdBy = value;
                OnPropertyChanged("CreatedBy");
            }
        }
        public string UpdatedBy
        {
            get
            {
                return updatedBy;
            }
            set
            {
                updatedBy = value;
                OnPropertyChanged("UpdatedBy");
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
        public void GetService(int id)
        {
            var edit = serviceRepository.Get(id);
            ServiceModel = new TrnVetRecordServiceModel();
            ServiceModel.Id = edit.Id;
            ServiceModel.VRId = edit.VRId;
            ServiceModel.VetRecordNumber = edit.VetRecordNumber;
            ServiceModel.Customer = edit.Customer;
            ServiceModel.ContactNumber = edit.ContactNumber;
            ServiceModel.PetName = edit.PetName;
            ServiceModel.ServiceDate = edit.ServiceDate;
            ServiceModel.Activity = edit.Activity;
            ServiceModel.ScheduleDate = edit.ScheduleDate;
            ServiceModel.CreatedById = edit.CreatedById;
            ServiceModel.CreatedByUsername = edit.CreatedByUsername;
            ServiceModel.CreatedDateTime = edit.CreatedDateTime;
            ServiceModel.UpdatedById = edit.UpdatedById;
            ServiceModel.UpdatedByUsername = edit.UpdatedByUsername;
            ServiceModel.UpdatedDateTime = edit.UpdatedDateTime;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();
        }
        public string SetCreatedBy()
        {
            return "Created by :  " + ServiceModel.CreatedByUsername + "  " + ServiceModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + ServiceModel.UpdatedByUsername + "  " + ServiceModel.UpdatedDateTime;
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().companyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().programVersion;
        }
    }
}
