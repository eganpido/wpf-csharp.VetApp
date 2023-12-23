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
using Microsoft.Win32;
using System.IO;
using System.Drawing;
using WPF.VetApp.Business;

namespace WPF.VetApp.ViewModels
{
    public class TrnVetRecordAttachmentDetailViewModel : ViewModelBase
    {
        public int formId;
        public bool proceed;
        public UserRights userRights;
        private string companyName;
        private string programVersion;
        public int _id;
        public int _vrId;
        public TrnVetRecordAttachmentDetailView trnVetRecordAttachmentDetailView;
        private TrnVetRecordAttachmentRepository attachmentRepository;
        private SysCurrentRepository sysCurrentRepository;
        AuditTrail auditTrail;
        private string oldRecord;
        public TrnVetRecordAttachmentModel AttachmentModel { get; set; }
        private ICommand saveCommand;
        private ICommand browseCommand;
        public TrnVetRecordAttachmentDetailViewModel(int id, int vrId, TrnVetRecordAttachmentDetailView attachmentDetailView)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("TrnVetRecordAttachmentDetailView");
            _id = id;
            _vrId = vrId;
            trnVetRecordAttachmentDetailView = attachmentDetailView;
            attachmentRepository = new TrnVetRecordAttachmentRepository();
            sysCurrentRepository = new SysCurrentRepository();
            AttachmentModel = new TrnVetRecordAttachmentModel();
            auditTrail = new AuditTrail();
            if (_id != 0)
            {
                GetAttachment(_id);
            }
            else
            {
                AttachmentModel.Remarks = "NA";
                AttachmentModel.AttachmentDate = DateTime.Now.ToShortDateString();
                AttachmentModel.AttachmentFileName = "NA";
                AttachmentModel.AttachmentFilePath = "NA";
            }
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
        public ICommand SaveCommand
        {
            get
            {
                if (saveCommand == null)
                    saveCommand = new RelayCommand(param => Save(), null);

                return saveCommand;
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
        public void GetAttachment(int id)
        {
            var edit = attachmentRepository.Get(id);
            AttachmentModel = new TrnVetRecordAttachmentModel();
            AttachmentModel.Id = edit.Id;
            AttachmentModel.VRId = edit.VRId;
            AttachmentModel.AttachmentDate = edit.AttachmentDate;
            AttachmentModel.Remarks = edit.Remarks;
            AttachmentModel.AttachmentFileName = edit.AttachmentFileName;
            AttachmentModel.AttachmentFilePath = edit.AttachmentFilePath;

            oldRecord = auditTrail.GetObjectString(AttachmentModel);
        }
        private void Save()
        {
            proceed = userRights.CanSave(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                if (_id != 0)
                {
                    if (AttachmentModel.Remarks != "")
                    {
                        attachmentRepository.UpdateRecord(AttachmentModel);
                        trnVetRecordAttachmentDetailView.Close();

                        string newRecord = auditTrail.GetObjectString(AttachmentModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "TrnVetRecordAttachment",
                            FormInformation = "TrnVetRecordAttachmentDetailView",
                            ActionInformation = "Save",
                            PreviousRecordInformation = oldRecord,
                            NewRecordInformation = newRecord,
                        };
                        auditTrail.AddRecord(auditEntity);
                    }
                    else
                    {
                        MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    if (AttachmentModel.Remarks != "")
                    {
                        AttachmentModel.VRId = _vrId;
                        attachmentRepository.AddRecord(AttachmentModel);
                        trnVetRecordAttachmentDetailView.Close();

                        string newRecord = auditTrail.GetObjectString(AttachmentModel);
                        SysAuditTrailModel auditEntity = new SysAuditTrailModel
                        {
                            UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                            Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                            AuditDateTime = DateTime.Now,
                            TableInformation = "TrnVetRecordAttachment",
                            FormInformation = "TrnVetRecordAttachmentDetailView",
                            ActionInformation = "Save",
                            PreviousRecordInformation = oldRecord,
                            NewRecordInformation = newRecord,
                        };
                        auditTrail.AddRecord(auditEntity);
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
        public void SetCurrent()
        {
            CompanyName = sysCurrentRepository.GetCurrentSettings().companyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().programVersion;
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
                    string destinationFilePath = "Attachments//" + file + currentDate + extension;
                    string filePath = Directory.GetCurrentDirectory() + "//" + destinationFilePath;
                    if(File.Exists(filePath) == false)
                    {
                       File.Copy(openFileDialog.FileName, destinationFilePath, true);
                       AttachmentModel.AttachmentFileName = file + currentDate + extension;
                       AttachmentModel.AttachmentFilePath = filePath;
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
