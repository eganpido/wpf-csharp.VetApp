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
using WPF.VetApp.Reports;
using WPF.VetApp.Views;

namespace WPF.VetApp.ViewModels
{
    public class TrnVetRecordViewModel : ViewModelBase
    {
		public int formId;
		public bool proceed;
		public UserRights userRights;
		private string currentUser;
		private string currentBranch;
		private string startDateFilter;
		private string endDateFilter;
		private string textfilter;
		private TrnVetRecordRepository vetRecordRepository;
		private SysCurrentRepository sysCurrentRepository;
		private ICommand selectionChangedCommand;
		private ICommand editCommand;
		private ICommand addCommand;
		private ICommand deleteCommand;
		private ICommand printCommand;
		AuditTrail auditTrail;
		public TrnVetRecordModel VetRecordModel { get; set; }
		public TrnVetRecordViewModel()
		{
			userRights = new UserRights();
			formId = userRights.GetFormId("TrnVetRecordListView");
			vetRecordRepository = new TrnVetRecordRepository();
			sysCurrentRepository = new SysCurrentRepository();
			VetRecordModel = new TrnVetRecordModel();
			YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
			startDateFilter = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).ToShortDateString();
			endDateFilter = DateTime.Now.ToShortDateString();
			GetVetRecordList(TextFilter, StartDateFilter, EndDateFilter);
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
		public string StartDateFilter
		{
			get
			{
				return startDateFilter;
			}
			set
			{
				startDateFilter = value;
				OnPropertyChanged("StartDateFilter");
				GetVetRecordList(TextFilter, StartDateFilter, EndDateFilter);
			}
		}
		public string EndDateFilter
		{
			get
			{
				return endDateFilter;
			}
			set
			{
				endDateFilter = value;
				OnPropertyChanged("EndDateFilter");
				GetVetRecordList(TextFilter, StartDateFilter, EndDateFilter);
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
				GetVetRecordList(TextFilter, StartDateFilter, EndDateFilter);
			}
		}
		public ICommand SelectionChangedCommand
		{
			get
			{
				if (selectionChangedCommand == null)
					selectionChangedCommand = new RelayCommand(param => GetSelectedVetRecord((int)param), null);

				return selectionChangedCommand;
			}
		}
		public ICommand EditCommand
		{
			get
			{
				if (editCommand == null)
					editCommand = new RelayCommand(param => ViewSelectedVetRecord((int)param), null);

				return editCommand;
			}
		}
		public ICommand DeleteCommand
		{
			get
			{
				if (deleteCommand == null)
					deleteCommand = new RelayCommand(param => DeleteSelectedVetRecord((int)param), null);

				return deleteCommand;
			}
		}
		public ICommand AddCommand
		{
			get
			{
				if (addCommand == null)
					addCommand = new RelayCommand(param => ViewAddVetRecord(), null);

				return addCommand;
			}
		}
		public ICommand PrintCommand
		{
			get
			{
				if (printCommand == null)
					printCommand = new RelayCommand(param => Print(), null);

				return printCommand;
			}
		}
		public void GetVetRecordList(string filter, string startDate, string endDate)
		{
			VetRecordModel.VetRecords = new ObservableCollection<TrnVetRecordModel>();
			if (filter != null)
			{
				vetRecordRepository.GetAllFilter(filter, startDate, endDate).ForEach(data => VetRecordModel.VetRecords.Add(new TrnVetRecordModel()
				{
					Id = data.Id,
					VetRecordNumber = data.VetRecordNumber,
					VetRecordDate = data.VetRecordDate,
					CustomerId = data.CustomerId,
					Customer = data.Customer,
					PetId = data.PetId,
					PetName = data.PetName,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
					CreatedDateTime = data.CreatedDateTime,
					UpdatedById = data.UpdatedById,
					UpdatedDateTime = data.UpdatedDateTime,
					BilledAmount = data.BilledAmount,
					PaidAmount = data.PaidAmount,
					ReturnAmount = data.ReturnAmount,
					BalanceAmount = data.BalanceAmount,
				}));
			}
			else
			{
				vetRecordRepository.GetAll(startDate, endDate).ForEach(data => VetRecordModel.VetRecords.Add(new TrnVetRecordModel()
				{
					Id = data.Id,
					VetRecordNumber = data.VetRecordNumber,
					VetRecordDate = data.VetRecordDate,
					CustomerId = data.CustomerId,
					Customer = data.Customer,
					PetId = data.PetId,
					PetName = data.PetName,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
					CreatedDateTime = data.CreatedDateTime,
					UpdatedById = data.UpdatedById,
					UpdatedDateTime = data.UpdatedDateTime,
					BilledAmount = data.BilledAmount,
					PaidAmount = data.PaidAmount,
					ReturnAmount = data.ReturnAmount,
					BalanceAmount = data.BalanceAmount
				}));
			}
		}
		public void SetCurrent()
		{
			CurrentUser = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
			CurrentBranch = sysCurrentRepository.GetCurrentSettings().CurrentBranchName;
		}
		public void GetSelectedVetRecord(int id)
		{
			var selected = vetRecordRepository.Get(id);
			VetRecordModel.SelectedVetRecord = new TrnVetRecordModel();
			VetRecordModel.SelectedVetRecord.Id = selected.Id;
			VetRecordModel.SelectedVetRecord.VetRecordNumber = selected.VetRecordNumber;
			VetRecordModel.SelectedVetRecord.VetRecordDate = selected.VetRecordDate;
			VetRecordModel.SelectedVetRecord.CustomerId = selected.CustomerId;
			VetRecordModel.SelectedVetRecord.Customer = selected.Customer;
			VetRecordModel.SelectedVetRecord.PetId = selected.PetId;
			VetRecordModel.SelectedVetRecord.PetName = selected.PetName;
			VetRecordModel.SelectedVetRecord.Weight = selected.Weight;
			VetRecordModel.SelectedVetRecord.Temperature = selected.Temperature;
			VetRecordModel.SelectedVetRecord.Note = selected.Note;
			VetRecordModel.SelectedVetRecord.DoctorNotes = selected.DoctorNotes;
			VetRecordModel.SelectedVetRecord.Diagnosis = selected.Diagnosis;
			VetRecordModel.SelectedVetRecord.AssignedVetId = selected.AssignedVetId;
			VetRecordModel.SelectedVetRecord.AssignedVet = selected.AssignedVet;
			VetRecordModel.SelectedVetRecord.IsPrinted = selected.IsPrinted;
			VetRecordModel.SelectedVetRecord.IsLocked = selected.IsLocked;
			VetRecordModel.SelectedVetRecord.CreatedById = selected.CreatedById;
			VetRecordModel.SelectedVetRecord.CreatedByUsername = selected.CreatedByUsername;
			VetRecordModel.SelectedVetRecord.CreatedDateTime = selected.CreatedDateTime;
			VetRecordModel.SelectedVetRecord.UpdatedById = selected.UpdatedById;
			VetRecordModel.SelectedVetRecord.UpdatedByUsername = selected.UpdatedByUsername;
			VetRecordModel.SelectedVetRecord.UpdatedDateTime = selected.UpdatedDateTime;
			VetRecordModel.SelectedVetRecord.BilledAmount = selected.BilledAmount;
			VetRecordModel.SelectedVetRecord.PaidAmount = selected.PaidAmount;
			VetRecordModel.SelectedVetRecord.ReturnAmount = selected.ReturnAmount;
			VetRecordModel.SelectedVetRecord.BalanceAmount = selected.BalanceAmount;
			VetRecordModel.SelectedVetRecord.ReturnOn = selected.ReturnOn;
			VetRecordModel.SelectedVetRecord.DoctorId = selected.DoctorId;
			VetRecordModel.SelectedVetRecord.Doctor = selected.Doctor;
		}
		private void ViewSelectedVetRecord(int id)
		{
			proceed = userRights.CanEdit(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				TrnVetRecordDetailView trnVetRecordDetailView = new TrnVetRecordDetailView(id, VetRecordModel.SelectedVetRecord.CustomerId);
				trnVetRecordDetailView.Closed += (ss, ee) =>
				{
					GetVetRecordList(TextFilter, StartDateFilter, EndDateFilter);
					VetRecordModel.SelectedVetRecord = null;
				};
				trnVetRecordDetailView.ShowDialog();
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
        }
		private void DeleteSelectedVetRecord(int id)
		{
			proceed = userRights.CanDelete(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				if (YesNoDialog("Delete record?", "Delete"))
				{
					if (VetRecordModel.SelectedVetRecord.IsLocked == false)
					{
						vetRecordRepository.DeleteRecord(id);
						GetVetRecordList(TextFilter, StartDateFilter, EndDateFilter);

						string oldRecord = auditTrail.GetObjectString(VetRecordModel.SelectedVetRecord);
						SysAuditTrailModel auditEntity = new SysAuditTrailModel
						{
							UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
							Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
							AuditDateTime = DateTime.Now,
							TableInformation = "TrnVetRecord",
							FormInformation = "TrnVetRecordListView",
							ActionInformation = "Delete Vet Record",
							PreviousRecordInformation = oldRecord,
							NewRecordInformation = "NA",
						};
						auditTrail.AddRecord(auditEntity);

						VetRecordModel.SelectedVetRecord = null;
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
		private void ViewAddVetRecord()
		{
			proceed = userRights.CanAdd(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				TrnVetRecordDetailView trnVetRecordDetailView = new TrnVetRecordDetailView(0, 0);
				trnVetRecordDetailView.Closed += (ss, ee) =>
				{
					GetVetRecordList(TextFilter, StartDateFilter, EndDateFilter);

					SysAuditTrailModel auditEntity = new SysAuditTrailModel
					{
						UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
						Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
						AuditDateTime = DateTime.Now,
						TableInformation = "TrnVetRecord",
						FormInformation = "TrnVetRecordListView",
						ActionInformation = "Add Vet Record",
						PreviousRecordInformation = "NA",
						NewRecordInformation = "NA",
					};
					auditTrail.AddRecord(auditEntity);

					VetRecordModel.SelectedVetRecord = null;
				};
				trnVetRecordDetailView.ShowDialog();
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
        }
        private void Print()
		{
			proceed = userRights.CanPrint(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				new RepSalesDetailPrintOut(VetRecordModel.SelectedVetRecord.Id);
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
	}
}
