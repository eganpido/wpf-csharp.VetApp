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
    public class MstDoctorViewModel: ViewModelBase
    {
		public int formId;
		public bool proceed;
		public UserRights userRights;
		private string currentUser;
		private string currentBranch;
		private string textfilter;
		private MstDoctorRepository doctorRepository;
		private SysCurrentRepository sysCurrentRepository;
		private ICommand selectionChangedCommand;
		private ICommand editCommand;
		private ICommand addCommand;
		private ICommand deleteCommand;
		AuditTrail auditTrail;
		public MstDoctorModel DoctorModel { get; set; }
		public MstDoctorViewModel()
		{
			userRights = new UserRights();
			formId = userRights.GetFormId("MstDoctorListView");
			doctorRepository = new MstDoctorRepository();
			sysCurrentRepository = new SysCurrentRepository();
			DoctorModel = new MstDoctorModel();
			YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
			GetDoctorList(TextFilter);
			SetCurrent();
			auditTrail = new AuditTrail();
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
				GetDoctorList(TextFilter);
			}
		}
		public ICommand SelectionChangedCommand
		{
			get
			{
				if (selectionChangedCommand == null)
					selectionChangedCommand = new RelayCommand(param => GetSelectedDoctor((int)param), null);

				return selectionChangedCommand;
			}
		}
		public ICommand EditCommand
		{
			get
			{
				if (editCommand == null)
					editCommand = new RelayCommand(param => ViewSelectedDoctor((int)param), null);

				return editCommand;
			}
		}
		public ICommand DeleteCommand
		{
			get
			{
				if (deleteCommand == null)
					deleteCommand = new RelayCommand(param => DeleteSelectedDoctor((int)param), null);

				return deleteCommand;
			}
		}
		public ICommand AddCommand
		{
			get
			{
				if (addCommand == null)
					addCommand = new RelayCommand(param => ViewAddDoctor(), null);

				return addCommand;
			}
		}
		public void GetDoctorList(string filter)
		{
			DoctorModel.Doctors = new ObservableCollection<MstDoctorModel>();
			if (filter != null)
			{
				doctorRepository.GetAllFilter(filter).ForEach(data => DoctorModel.Doctors.Add(new MstDoctorModel()
				{
					Id = data.Id,
					DoctorName = data.DoctorName,
					ContactNumber = data.ContactNumber,
					Address = data.Address,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
					CreatedDateTime = data.CreatedDateTime,
					UpdatedById = data.UpdatedById,
					UpdatedDateTime = data.UpdatedDateTime
				}));
			}
			else
			{
				doctorRepository.GetAll().ForEach(data => DoctorModel.Doctors.Add(new MstDoctorModel()
				{
					Id = data.Id,
					DoctorName = data.DoctorName,
					ContactNumber = data.ContactNumber,
					Address = data.Address,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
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
		public void GetSelectedDoctor(int id)
		{
			var selected = doctorRepository.Get(id);
			DoctorModel.SelectedDoctor = new MstDoctorModel();
			DoctorModel.SelectedDoctor.Id = selected.Id;
			DoctorModel.SelectedDoctor.DoctorName = selected.DoctorName;
			DoctorModel.SelectedDoctor.ContactNumber = selected.ContactNumber;
			DoctorModel.SelectedDoctor.Address = selected.Address;
			DoctorModel.SelectedDoctor.IsLocked = selected.IsLocked;
			DoctorModel.SelectedDoctor.CreatedById = selected.CreatedById;
			DoctorModel.SelectedDoctor.CreatedByUsername = selected.CreatedByUsername;
			DoctorModel.SelectedDoctor.CreatedDateTime = selected.CreatedDateTime;
			DoctorModel.SelectedDoctor.UpdatedById = selected.UpdatedById;
			DoctorModel.SelectedDoctor.UpdatedByUsername = selected.UpdatedByUsername;
			DoctorModel.SelectedDoctor.UpdatedDateTime = selected.UpdatedDateTime;
		}
		private void ViewSelectedDoctor(int id)
		{
			proceed = userRights.CanEdit(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstDoctorDetailView mstDoctorDetailView = new MstDoctorDetailView(id);
				mstDoctorDetailView.Closed += (ss, ee) =>
				{
					GetDoctorList(TextFilter);
					DoctorModel.SelectedDoctor = null;
				};
				mstDoctorDetailView.ShowDialog();
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void DeleteSelectedDoctor(int id)
		{
			proceed = userRights.CanDelete(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				if (YesNoDialog("Delete record?", "Delete"))
				{
					if (DoctorModel.SelectedDoctor.IsLocked == false)
					{
						doctorRepository.DeleteRecord(id);
						GetDoctorList(TextFilter);

						string oldRecord = auditTrail.GetObjectString(DoctorModel.SelectedDoctor);
						SysAuditTrailModel auditEntity = new SysAuditTrailModel
						{
							UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
							Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
							AuditDateTime = DateTime.Now,
							TableInformation = "MstDoctor",
							FormInformation = "MstDoctorListView",
							ActionInformation = "Delete Doctor",
							PreviousRecordInformation = oldRecord,
							NewRecordInformation = "NA",
						};
						auditTrail.AddRecord(auditEntity);

						DoctorModel.SelectedDoctor = null;
					}
					else
					{
						MessageBox.Show("Cannot proceed! Please unlock first before deleting.", "Delete", MessageBoxButton.OK, MessageBoxImage.Error);
					}
				}
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void ViewAddDoctor()
		{
			proceed = userRights.CanAdd(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstDoctorDetailView mstDoctorDetailView = new MstDoctorDetailView(0);
				mstDoctorDetailView.Closed += (ss, ee) =>
				{
					GetDoctorList(TextFilter);
					DoctorModel.SelectedDoctor = null;
				};
				mstDoctorDetailView.ShowDialog();

				SysAuditTrailModel auditEntity = new SysAuditTrailModel
				{
					UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
					AuditDateTime = DateTime.Now,
					TableInformation = "MstDoctor",
					FormInformation = "MstDoctorListView",
					ActionInformation = "Add Doctor",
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
