using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.ViewModels;

namespace WPF.VetApp.Models
{
    public class TrnVetRecordAttachmentModel : ViewModelBase
    {
		private int id;
		private int vrId;
		private string vetRecordNumber;
		private string attachmentDate;
		private string remarks;
		private string attachmentFileName;
		private string attachmentFilePath;
		private TrnVetRecordAttachmentModel selectedVetRecordAttachment;

		public int Id
		{
			get
			{
				return id;
			}
			set
			{
				id = value;
				OnPropertyChanged("Id");
			}
		}
		public int VRId
		{
			get
			{
				return vrId;
			}
			set
			{
				vrId = value;
				OnPropertyChanged("VRId");
			}
		}
		public string VetRecordNumber
		{
			get
			{
				return vetRecordNumber;
			}
			set
			{
				vetRecordNumber = value;
				OnPropertyChanged("VetRecordNumber");
			}
		}
		public string AttachmentDate
		{
			get
			{
				return attachmentDate;
			}
			set
			{
				attachmentDate = value;
				OnPropertyChanged("AttachmentDate");
			}
		}
		public string Remarks
		{
			get
			{
				return remarks;
			}
			set
			{
				remarks = value;
				OnPropertyChanged("Remarks");
			}
		}
		public string AttachmentFileName
		{
			get
			{
				return attachmentFileName;
			}
			set
			{
				attachmentFileName = value;
				OnPropertyChanged("AttachmentFileName");
			}
		}
		public string AttachmentFilePath
		{
			get
			{
				return attachmentFilePath;
			}
			set
			{
				attachmentFilePath = value;
				OnPropertyChanged("AttachmentFilePath");
			}
		}
		public TrnVetRecordAttachmentModel SelectedVetRecordAttachment
		{
			get
			{
				return selectedVetRecordAttachment;
			}
			set
			{
				selectedVetRecordAttachment = value;
				OnPropertyChanged("SelectedVetRecordAttachment");
			}
		}
		private ObservableCollection<TrnVetRecordAttachmentModel> vetRecordAttachments;
		public ObservableCollection<TrnVetRecordAttachmentModel> VetRecordAttachments
		{
			get
			{
				return vetRecordAttachments;
			}
			set
			{
				vetRecordAttachments = value;
				OnPropertyChanged("VetRecordAttachments");
			}
		}
		private void VetRecordAttachmentModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("VetRecordAttachments");
		}
	}
}
