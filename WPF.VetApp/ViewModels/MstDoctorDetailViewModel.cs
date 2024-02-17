using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WPF.VetApp.Business;
using WPF.VetApp.DataAccess;
using WPF.VetApp.Models;

namespace WPF.VetApp.ViewModels
{
    public class MstDoctorDetailViewModel : ViewModelBase
    {
        public int formId;
        public bool proceed;
        public UserRights userRights;
        private bool canLock;
        private bool canUnlock;
        private bool enableInputs;
        private string createdBy;
        private string updatedBy;
        private string companyName;
        private string programVersion;
        public int _id;
        private MstDoctorRepository doctorRepository;
        private SysCurrentRepository sysCurrentRepository;
        public MstDoctorModel DoctorModel { get; set; }
        private ICommand unlockCommand;
        private ICommand lockCommand;
        private ICommand browseCommand;
        AuditTrail auditTrail;
        private string oldRecord;
        public MstDoctorDetailViewModel(int id)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("MstUnitDetailView");
            _id = id;
            doctorRepository = new MstDoctorRepository();
            sysCurrentRepository = new SysCurrentRepository();
            DoctorModel = new MstDoctorModel();
            auditTrail = new AuditTrail();
            if (_id != 0)
            {
                GetDoctor(_id);
            }
            LockControls();
            SetCurrent();
        }
        public bool CanLock
        {
            get
            {
                return canLock;
            }
            set
            {
                canLock = value;
                OnPropertyChanged("CanLock");
            }
        }
        public bool CanUnlock
        {
            get
            {
                return canUnlock;
            }
            set
            {
                canUnlock = value;
                OnPropertyChanged("CanUnlock");
            }
        }
        public bool EnableInputs
        {
            get
            {
                return enableInputs;
            }
            set
            {
                enableInputs = value;
                OnPropertyChanged("EnableInputs");
            }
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
        public ICommand UnlockCommand
        {
            get
            {
                if (unlockCommand == null)
                    unlockCommand = new RelayCommand(param => Unlock(), null);

                return unlockCommand;
            }
        }
        public ICommand LockCommand
        {
            get
            {
                if (lockCommand == null)
                    lockCommand = new RelayCommand(param => Lock(), null);

                return lockCommand;
            }
        }
        public ICommand BrowseCommand
        {
            get
            {
                if (browseCommand == null)
                    browseCommand = new RelayCommand(param => Browse(), null);

                return browseCommand;
            }
        }
        public void GetDoctor(int id)
        {
            var edit = doctorRepository.Get(id);
            DoctorModel = new MstDoctorModel();
            DoctorModel.Id = edit.Id;
            DoctorModel.DoctorName = edit.DoctorName;
            DoctorModel.ContactNumber = edit.ContactNumber;
            DoctorModel.Address = edit.Address;
            DoctorModel.SignatureAttachmentFilePath = edit.SignatureAttachmentFilePath;
            DoctorModel.SignatureAttachmentFileName = edit.SignatureAttachmentFileName;
            DoctorModel.IsLocked = edit.IsLocked;
            DoctorModel.CreatedById = edit.CreatedById;
            DoctorModel.CreatedByUsername = edit.CreatedByUsername;
            DoctorModel.CreatedDateTime = edit.CreatedDateTime;
            DoctorModel.UpdatedById = edit.UpdatedById;
            DoctorModel.UpdatedByUsername = edit.UpdatedByUsername;
            DoctorModel.UpdatedDateTime = edit.UpdatedDateTime;
            CreatedBy = SetCreatedBy();
            UpdatedBy = SetUpdatedBy();

            oldRecord = auditTrail.GetObjectString(DoctorModel);
        }
        public void LockControls()
        {
            if (DoctorModel.IsLocked == true)
            {
                CanLock = false;
                CanUnlock = true;
                EnableInputs = false;
            }
            else
            {
                CanLock = true;
                CanUnlock = false;
                EnableInputs = true;
            }
        }
        private void Unlock()
        {
            proceed = userRights.CanUnlock(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                oldRecord = auditTrail.GetObjectString(DoctorModel);

                DoctorModel.IsLocked = false;
                DoctorModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                DoctorModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                DoctorModel.UpdatedDateTime = DateTime.Now;
                CreatedBy = SetCreatedBy();
                UpdatedBy = SetUpdatedBy();
                doctorRepository.UpdateIsLocked(DoctorModel.Id);

                string newRecord = auditTrail.GetObjectString(DoctorModel);
                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "MstDoctor",
                    FormInformation = "MstDoctorDetailView",
                    ActionInformation = "Unlock",
                    PreviousRecordInformation = oldRecord,
                    NewRecordInformation = newRecord,
                };
                auditTrail.AddRecord(auditEntity);

                LockControls();
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void Lock()
        {
            proceed = userRights.CanLock(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                if (_id != 0)
                {
                    if (DoctorModel.DoctorName != null
                        && DoctorModel.ContactNumber != null
                        && DoctorModel.Address != null)
                    {
                        DoctorModel.IsLocked = true;
                        DoctorModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        DoctorModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        DoctorModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        doctorRepository.UpdateRecord(DoctorModel);

                        string newRecord = auditTrail.GetObjectString(DoctorModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "MstDoctor",
                            FormInformation = "MstDoctorDetailView",
                            ActionInformation = "Lock",
                            PreviousRecordInformation = oldRecord,
                            NewRecordInformation = newRecord,
                        };
                        auditTrail.AddRecord(auditEntity);

                        LockControls();
                    }
                    else
                    {
                        MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    if (DoctorModel.DoctorName != null
                        && DoctorModel.ContactNumber != null
                        && DoctorModel.Address != null)
                    {
                        DoctorModel.IsLocked = true;
                        DoctorModel.CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        DoctorModel.CreatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        DoctorModel.CreatedDateTime = DateTime.Now;
                        DoctorModel.UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId;
                        DoctorModel.UpdatedByUsername = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
                        DoctorModel.UpdatedDateTime = DateTime.Now;
                        CreatedBy = SetCreatedBy();
                        UpdatedBy = SetUpdatedBy();
                        _id = doctorRepository.AddRecord(DoctorModel);
                        DoctorModel.Id = _id;

                        string newRecord = auditTrail.GetObjectString(DoctorModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "MstDoctor",
                            FormInformation = "MstDoctorDetailView",
                            ActionInformation = "Lock",
                            PreviousRecordInformation = "NA",
                            NewRecordInformation = newRecord,
                        };
                        auditTrail.AddRecord(auditEntity);

                        LockControls();
                    }
                    else
                    {
                        MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        public string SetCreatedBy()
        {
            return "Created by :  " + DoctorModel.CreatedByUsername + "  " + DoctorModel.CreatedDateTime;
        }
        public string SetUpdatedBy()
        {
            return "Updated by :  " + DoctorModel.UpdatedByUsername + "  " + DoctorModel.UpdatedDateTime;
        }
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().CompanyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().ProgramVersion;
        }
        private void Browse()
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "Image files (*.jpg, *.jpeg, *.jpe, *.jfif, *.png) | *.jpg; *.jpeg; *.jpe; *.jfif; *.png";

                if (openFileDialog.ShowDialog() == true)
                {
                    var fileStream = openFileDialog.OpenFile();

                    // Save the image to the project resources
                    string currentDate = DateTime.Now.ToString("yyyyMMddhms");
                    string fileName = Path.GetFileName(openFileDialog.FileName);
                    string extension = Path.GetExtension(fileName);
                    string file = fileName.Substring(0, fileName.Length - extension.Length);
                    string destinationFilePath = "ESignature//" + file + currentDate + extension;
                    string filePath = Directory.GetCurrentDirectory() + "//" + destinationFilePath;
                    if (File.Exists(filePath) == false)
                    {
                        File.Copy(openFileDialog.FileName, destinationFilePath, true);
                        DoctorModel.SignatureAttachmentFilePath = filePath;
                        DoctorModel.SignatureAttachmentFileName = file + currentDate + extension;
                    }
                    else
                    {
                        MessageBox.Show("Attachment already exist. Please review filename!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch
            {
                MessageBox.Show("Something went wrong!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
