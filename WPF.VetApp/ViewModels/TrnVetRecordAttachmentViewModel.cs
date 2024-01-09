using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.IO.Abstractions;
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
    public class TrnVetRecordAttachmentViewModel : ViewModelBase
    {
        public int formId;
        public bool proceed;
        public UserRights userRights;
        public int _vrId;
        private TrnVetRecordAttachmentRepository attachmentRepository;
        private SysCurrentRepository sysCurrentRepository;
        AuditTrail auditTrail;
        private ICommand editCommand;
        private ICommand addCommand;
        private ICommand deleteCommand;
        public TrnVetRecordAttachmentModel AttachmentModel { get; set; }
        public TrnVetRecordAttachmentViewModel(int vrId)
        {
            userRights = new UserRights();
            formId = userRights.GetFormId("TrnVetRecordAttachmentListView");
            _vrId = vrId;
            attachmentRepository = new TrnVetRecordAttachmentRepository();
            sysCurrentRepository = new SysCurrentRepository();
            AttachmentModel = new TrnVetRecordAttachmentModel();
            auditTrail = new AuditTrail();
            YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
            GetAttachmentList(_vrId);
        }
        public ICommand EditCommand
        {
            get
            {
                if (editCommand == null)
                    editCommand = new RelayCommand(param => ViewSelectedAttachment((int)param), null);

                return editCommand;
            }
        }
        public ICommand DeleteCommand
        {
            get
            {
                if (deleteCommand == null)
                    deleteCommand = new RelayCommand(param => DeleteSelectedAttachment((int)param), null);

                return deleteCommand;
            }
        }
        public ICommand AddCommand
        {
            get
            {
                if (addCommand == null)
                    addCommand = new RelayCommand(param => ViewAddAttachment(), null);

                return addCommand;
            }
        }
        public void GetAttachmentList(int vrId)
        {
            AttachmentModel.VetRecordAttachments = new ObservableCollection<TrnVetRecordAttachmentModel>();
            attachmentRepository.GetAll(vrId).ForEach(data => AttachmentModel.VetRecordAttachments.Add(new TrnVetRecordAttachmentModel()
            {
                Id = data.Id,
                VRId = data.VRId,
                AttachmentDate = data.AttachmentDate,
                Remarks = data.Remarks,
                AttachmentFileName = data.AttachmentFileName,
                AttachmentFilePath = data.AttachmentFilePath,
            }));
        }
        private void ViewSelectedAttachment(int id)
        {
            proceed = userRights.CanEdit(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                TrnVetRecordAttachmentDetailView trnVetRecordAttachmentDetailView = new TrnVetRecordAttachmentDetailView(id, _vrId);
                trnVetRecordAttachmentDetailView.Closed += (ss, ee) =>
                {
                    GetAttachmentList(_vrId);
                    AttachmentModel.SelectedVetRecordAttachment = null;
                };
                trnVetRecordAttachmentDetailView.ShowDialog();
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        public void GetAttachment(int id)
        {
            var edit = attachmentRepository.Get(id);
            AttachmentModel.SelectedVetRecordAttachment = new TrnVetRecordAttachmentModel();
            AttachmentModel.SelectedVetRecordAttachment.Id = edit.Id;
            AttachmentModel.SelectedVetRecordAttachment.VRId = edit.VRId;
            AttachmentModel.SelectedVetRecordAttachment.AttachmentDate = edit.AttachmentDate;
            AttachmentModel.SelectedVetRecordAttachment.Remarks = edit.Remarks;
            AttachmentModel.SelectedVetRecordAttachment.AttachmentFileName = edit.AttachmentFileName;
            AttachmentModel.SelectedVetRecordAttachment.AttachmentFilePath = edit.AttachmentFilePath;
        }
        private void DeleteSelectedAttachment(int id)
        {
            proceed = userRights.CanDelete(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                if (YesNoDialog("Delete record?", "Delete"))
                {
                    //var selected = attachmentRepository.Get(id);
                    //if (selected.AttachmentFilePath != "NA")
                    //{
                    //    DeleteAttachedImage(selected.AttachmentFilePath);
                    //}
                    GetAttachment(id);
                    attachmentRepository.DeleteRecord(id);
                    GetAttachmentList(_vrId);

                    string oldRecord = auditTrail.GetObjectString(AttachmentModel.SelectedVetRecordAttachment);
                    SysAuditTrailModel auditEntity = new SysAuditTrailModel
                    {
                        UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                        Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                        AuditDateTime = DateTime.Now,
                        TableInformation = "TrnVetRecordAttachment",
                        FormInformation = "TrnVetRecordAttachmentView",
                        ActionInformation = "Delete Attachment",
                        PreviousRecordInformation = oldRecord,
                        NewRecordInformation = "NA",
                    };
                    auditTrail.AddRecord(auditEntity);

                    AttachmentModel.SelectedVetRecordAttachment = null;
                }
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ViewAddAttachment()
        {
            proceed = userRights.CanAdd(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                TrnVetRecordAttachmentDetailView trnVetRecordAttachmentDetailView = new TrnVetRecordAttachmentDetailView(0, _vrId);
                trnVetRecordAttachmentDetailView.Closed += (ss, ee) =>
                {
                    GetAttachmentList(_vrId);
                    AttachmentModel.SelectedVetRecordAttachment = null;
                };
                trnVetRecordAttachmentDetailView.ShowDialog();

                SysAuditTrailModel auditEntity = new SysAuditTrailModel
                {
                    UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
                    AuditDateTime = DateTime.Now,
                    TableInformation = "TrnVetRecordAttachment",
                    FormInformation = "TrnVetRecordAttachmentView",
                    ActionInformation = "Add Attachment",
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
        //private void DeleteAttachedImage(string path)
        //{
        //    if (File.Exists(path) == true)
        //    {
        //        File.Delete(path);
        //    }
        //}
    }
}
