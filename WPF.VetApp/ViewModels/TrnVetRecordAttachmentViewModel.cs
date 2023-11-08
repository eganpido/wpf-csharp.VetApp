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
    public class TrnVetRecordAttachmentViewModel : ViewModelBase
    {
        public int _vrId;
        private string currentUser;
        private string currentBranch;
        private string companyName;
        private string programVersion;
        private TrnVetRecordAttachmentRepository attachmentRepository;
        private SysCurrentRepository sysCurrentRepository;
        private ICommand selectionChangedCommand;
        private ICommand editCommand;
        private ICommand addCommand;
        private ICommand deleteCommand;
        public TrnVetRecordAttachmentModel AttachmentModel { get; set; }
        public TrnVetRecordAttachmentViewModel(int vrId)
        {
            _vrId = vrId;
            attachmentRepository = new TrnVetRecordAttachmentRepository();
            sysCurrentRepository = new SysCurrentRepository();
            AttachmentModel = new TrnVetRecordAttachmentModel();
            YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
            GetAttachmentList(_vrId);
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
                    selectionChangedCommand = new RelayCommand(param => GetSelectedAttachment((int)param), null);

                return selectionChangedCommand;
            }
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
        public void SetCurrent()
        {
            CurrentUser = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
            CurrentBranch = sysCurrentRepository.GetCurrentSettings().CurrentBranchName;
            CompanyName = sysCurrentRepository.GetCurrentSettings().CompanyName;
            ProgramVersion = sysCurrentRepository.GetCurrentSettings().ProgramVersion;
        }
        public void GetSelectedAttachment(int id)
        {
            var selected = attachmentRepository.Get(id);
            AttachmentModel.SelectedVetRecordAttachment = new TrnVetRecordAttachmentModel();
            AttachmentModel.SelectedVetRecordAttachment.Id = selected.Id;
            AttachmentModel.SelectedVetRecordAttachment.VRId = selected.VRId;
            AttachmentModel.SelectedVetRecordAttachment.AttachmentDate = selected.AttachmentDate;
            AttachmentModel.SelectedVetRecordAttachment.Remarks = selected.Remarks;
            AttachmentModel.SelectedVetRecordAttachment.AttachmentFileName = selected.AttachmentFileName;
            AttachmentModel.SelectedVetRecordAttachment.AttachmentFilePath = selected.AttachmentFilePath;
        }
        private void ViewSelectedAttachment(int id)
        {
            TrnVetRecordAttachmentDetailView trnVetRecordAttachmentDetailView = new TrnVetRecordAttachmentDetailView(id, _vrId);
            trnVetRecordAttachmentDetailView.Closed += (ss, ee) =>
            {
                GetAttachmentList(_vrId);
                AttachmentModel.SelectedVetRecordAttachment = null;
            };
            trnVetRecordAttachmentDetailView.Show();
        }
        private void DeleteSelectedAttachment(int id)
        {
            if (YesNoDialog("Delete record?", "Delete"))
            {
                attachmentRepository.DeleteRecord(id);
                GetAttachmentList(_vrId);
                AttachmentModel.SelectedVetRecordAttachment = null;
            }
        }
        private void ViewAddAttachment()
        {
            TrnVetRecordAttachmentDetailView trnVetRecordAttachmentDetailView = new TrnVetRecordAttachmentDetailView(0, _vrId);
            trnVetRecordAttachmentDetailView.Closed += (ss, ee) =>
            {
                GetAttachmentList(_vrId);
                AttachmentModel.SelectedVetRecordAttachment = null;
            };
            trnVetRecordAttachmentDetailView.Show();
        }
    }
}
