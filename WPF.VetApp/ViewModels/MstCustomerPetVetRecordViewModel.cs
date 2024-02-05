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
    public class MstCustomerPetVetRecordViewModel : ViewModelBase
    {
		public int formId;
		public bool proceed;
		public UserRights userRights;
		public int _customerId;
		public int _petId;
		private string currentUser;
		private string currentBranch;
		private string customer;
		private string pet;
		private string companyName;
		private string programVersion;
		private string startDateFilter;
		private string endDateFilter;
		private string textfilter;
		private MstCustomerPetVetRecordRepository vetRecordRepository;
		private MstCustomerRepository customerRepository;
		private MstCustomerPetRepository customerPetRepository;
		private SysCurrentRepository sysCurrentRepository;
		private ICommand selectionChangedCommand;
		private ICommand editCommand;
		private ICommand addCommand;
		private ICommand deleteCommand;
		private ICommand printCommand;
		AuditTrail auditTrail;
		public TrnVetRecordModel VetRecordModel { get; set; }
		public MstCustomerPetVetRecordViewModel(int customerId, int petId)
		{
			userRights = new UserRights();
			formId = userRights.GetFormId("MstCustomerPetVetRecordListView");
			_customerId = customerId;
			_petId = petId;
			vetRecordRepository = new MstCustomerPetVetRecordRepository();
			customerRepository = new MstCustomerRepository();
			customerPetRepository = new MstCustomerPetRepository();
			sysCurrentRepository = new SysCurrentRepository();
			VetRecordModel = new TrnVetRecordModel();
			auditTrail = new AuditTrail();
			YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
			startDateFilter = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).ToShortDateString();
			endDateFilter = DateTime.Now.ToShortDateString();
			GetVetRecordList(TextFilter, StartDateFilter, EndDateFilter, _customerId, _petId);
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
		public string Customer
		{
			get
			{
				return customer;
			}
			set
			{
				customer = value;
				OnPropertyChanged("Customer");
			}
		}
		public string Pet
		{
			get
			{
				return pet;
			}
			set
			{
				pet = value;
				OnPropertyChanged("Pet");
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
				GetVetRecordList(TextFilter, StartDateFilter, EndDateFilter, _customerId, _petId);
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
				GetVetRecordList(TextFilter, StartDateFilter, EndDateFilter, _customerId, _petId);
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
				GetVetRecordList(TextFilter, StartDateFilter, EndDateFilter, _customerId, _petId);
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
		public void GetVetRecordList(string filter, string startDate, string endDate, int customerId, int petId)
		{
			VetRecordModel.VetRecords = new ObservableCollection<TrnVetRecordModel>();
			if (filter != null)
			{
				vetRecordRepository.GetAllFilter(filter, startDate, endDate, customerId, petId).ForEach(data => VetRecordModel.VetRecords.Add(new TrnVetRecordModel()
				{
					Id = data.Id,
					VetRecordNumber = data.VetRecordNumber,
					VetRecordDate = data.VetRecordDate,
					Note = data.Note,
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
			else
			{
				vetRecordRepository.GetAll(startDate, endDate, customerId, petId).ForEach(data => VetRecordModel.VetRecords.Add(new TrnVetRecordModel()
				{
					Id = data.Id,
					VetRecordNumber = data.VetRecordNumber,
					VetRecordDate = data.VetRecordDate,
					Note = data.Note,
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
			CompanyName = sysCurrentRepository.GetCurrentSettings().companyName;
			ProgramVersion = sysCurrentRepository.GetCurrentSettings().programVersion;

			Customer = customerRepository.Get(_customerId).Article.ToUpper();
			Pet = customerPetRepository.Get(_petId).PetName.ToUpper();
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
		}
		private void ViewSelectedVetRecord(int id)
		{
			proceed = userRights.CanEdit(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstCustomerPetVetRecordDetailView customerPetVetRecordDetailView = new MstCustomerPetVetRecordDetailView(id, _customerId, _petId);
				customerPetVetRecordDetailView.Closed += (ss, ee) =>
				{
					GetVetRecordList(TextFilter, StartDateFilter, EndDateFilter, _customerId, _petId);
					VetRecordModel.SelectedVetRecord = null;
				};
				customerPetVetRecordDetailView.ShowDialog();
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
						GetVetRecordList(TextFilter, StartDateFilter, EndDateFilter, _customerId, _petId);

						string oldRecord = auditTrail.GetObjectString(VetRecordModel.SelectedVetRecord);
						SysAuditTrailModel auditEntity = new SysAuditTrailModel
						{
							UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
							Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
							AuditDateTime = DateTime.Now,
							TableInformation = "TrnVetRecord",
							FormInformation = "MstCustomerPetVetRecordView",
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
				MstCustomerPetVetRecordDetailView customerPetVetRecordDetailView = new MstCustomerPetVetRecordDetailView(0, _customerId, _petId);
				customerPetVetRecordDetailView.Closed += (ss, ee) =>
				{
					GetVetRecordList(TextFilter, StartDateFilter, EndDateFilter, _customerId, _petId);
					VetRecordModel.SelectedVetRecord = null;
				};
				customerPetVetRecordDetailView.ShowDialog();

				SysAuditTrailModel auditEntity = new SysAuditTrailModel
				{
					UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
					AuditDateTime = DateTime.Now,
					TableInformation = "TrnVetRecord",
					FormInformation = "MstCustomerPetVetRecordView",
					ActionInformation = "Add Vet Record",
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
		private void Print()
		{
			proceed = userRights.CanPrint(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
            {
				new RepSalesDetailPrintOut(VetRecordModel.SelectedVetRecord.Id);

				SysAuditTrailModel auditEntity = new SysAuditTrailModel
				{
					UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
					AuditDateTime = DateTime.Now,
					TableInformation = "TrnVetRecord",
					FormInformation = "MstCustomerPetVetRecordView",
					ActionInformation = "Print Vet Record",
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
