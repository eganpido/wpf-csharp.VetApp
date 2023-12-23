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
    public class TrnStockInViewModel : ViewModelBase
    {
		public int formId;
		public bool proceed;
		public UserRights userRights;
		private string currentUser;
		private string currentBranch;
		private string startDateFilter;
		private string endDateFilter;
		private string textfilter;
		private TrnStockInRepository stockInRepository;
		private SysCurrentRepository sysCurrentRepository;
		private ICommand selectionChangedCommand;
		private ICommand editCommand;
		private ICommand addCommand;
		private ICommand deleteCommand;
		private ICommand printCommand;
		AuditTrail auditTrail;
		public TrnStockInModel StockInModel { get; set; }
		public TrnStockInViewModel()
		{
			userRights = new UserRights();
			formId = userRights.GetFormId("TrnStockInListView");
			stockInRepository = new TrnStockInRepository();
			sysCurrentRepository = new SysCurrentRepository();
			StockInModel = new TrnStockInModel();
			YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
			startDateFilter = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).ToShortDateString();
			endDateFilter = DateTime.Now.ToShortDateString();
			GetStockInList(TextFilter, StartDateFilter, EndDateFilter);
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
				GetStockInList(TextFilter, StartDateFilter, EndDateFilter);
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
				GetStockInList(TextFilter, StartDateFilter, EndDateFilter);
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
				GetStockInList(TextFilter, StartDateFilter, EndDateFilter);
			}
		}
		public ICommand SelectionChangedCommand
		{
			get
			{
				if (selectionChangedCommand == null)
					selectionChangedCommand = new RelayCommand(param => GetSelectedStockIn((int)param), null);

				return selectionChangedCommand;
			}
		}
		public ICommand EditCommand
		{
			get
			{
				if (editCommand == null)
					editCommand = new RelayCommand(param => ViewSelectedStockIn((int)param), null);

				return editCommand;
			}
		}
		public ICommand DeleteCommand
		{
			get
			{
				if (deleteCommand == null)
					deleteCommand = new RelayCommand(param => DeleteSelectedStockIn((int)param), null);

				return deleteCommand;
			}
		}
		public ICommand AddCommand
		{
			get
			{
				if (addCommand == null)
					addCommand = new RelayCommand(param => ViewAddStockIn(), null);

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
		public void GetStockInList(string filter, string startDate, string endDate)
		{
			StockInModel.StockIns = new ObservableCollection<TrnStockInModel>();
			if (filter != null)
			{
				stockInRepository.GetAllFilter(filter, startDate, endDate).ForEach(data => StockInModel.StockIns.Add(new TrnStockInModel()
				{
					Id = data.Id,
					BranchId = data.BranchId,
					BranchName = data.BranchName,
					INNumber = data.INNumber,
					INDate = data.INDate,
					ManualINNumber = data.ManualINNumber,
					Particulars = data.Particulars,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
					CreatedDateTime = data.CreatedDateTime,
					UpdatedById = data.UpdatedById,
					UpdatedDateTime = data.UpdatedDateTime
				}));
			}
			else
			{
				stockInRepository.GetAll(startDate, endDate).ForEach(data => StockInModel.StockIns.Add(new TrnStockInModel()
				{
					Id = data.Id,
					BranchId = data.BranchId,
					BranchName = data.BranchName,
					INNumber = data.INNumber,
					INDate = data.INDate,
					ManualINNumber = data.ManualINNumber,
					Particulars = data.Particulars,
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
		public void GetSelectedStockIn(int id)
		{
			var selected = stockInRepository.Get(id);
			StockInModel.SelectedStockIn = new TrnStockInModel();
			StockInModel.SelectedStockIn.Id = selected.Id;
			StockInModel.SelectedStockIn.INNumber = selected.INNumber;
			StockInModel.SelectedStockIn.INDate = selected.INDate;
			StockInModel.SelectedStockIn.ManualINNumber = selected.ManualINNumber;
			StockInModel.SelectedStockIn.Particulars = selected.Particulars;
			StockInModel.SelectedStockIn.IsLocked = selected.IsLocked;
			StockInModel.SelectedStockIn.CreatedById = selected.CreatedById;
			StockInModel.SelectedStockIn.CreatedByUsername = selected.CreatedByUsername;
			StockInModel.SelectedStockIn.CreatedDateTime = selected.CreatedDateTime;
			StockInModel.SelectedStockIn.UpdatedById = selected.UpdatedById;
			StockInModel.SelectedStockIn.UpdatedByUsername = selected.UpdatedByUsername;
			StockInModel.SelectedStockIn.UpdatedDateTime = selected.UpdatedDateTime;
		}
		private void ViewSelectedStockIn(int id)
		{
			proceed = userRights.CanEdit(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				TrnStockInDetailView trnStockInDetailView = new TrnStockInDetailView(id);
				trnStockInDetailView.Closed += (ss, ee) =>
				{
					GetStockInList(TextFilter, StartDateFilter, EndDateFilter);
					StockInModel.SelectedStockIn = null;
				};
				trnStockInDetailView.ShowDialog();
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void DeleteSelectedStockIn(int id)
		{
			proceed = userRights.CanDelete(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				if (YesNoDialog("Delete record?", "Delete"))
				{
					if (StockInModel.SelectedStockIn.IsLocked == false)
					{
						stockInRepository.DeleteRecord(id);
						GetStockInList(TextFilter, StartDateFilter, EndDateFilter);

						string oldRecord = auditTrail.GetObjectString(StockInModel.SelectedStockIn);
						SysAuditTrailModel auditEntity = new SysAuditTrailModel
						{
							UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
							Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
							AuditDateTime = DateTime.Now,
							TableInformation = "TrnStockIn",
							FormInformation = "TrnStockInListView",
							ActionInformation = "Delete Stock - In",
							PreviousRecordInformation = oldRecord,
							NewRecordInformation = "NA",
						};
						auditTrail.AddRecord(auditEntity);

						StockInModel.SelectedStockIn = null;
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
		private void ViewAddStockIn()
		{
			proceed = userRights.CanAdd(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				TrnStockInDetailView trnStockInDetailView = new TrnStockInDetailView(0);
				trnStockInDetailView.Closed += (ss, ee) =>
				{
					GetStockInList(TextFilter, StartDateFilter, EndDateFilter);
					StockInModel.SelectedStockIn = null;
				};
				trnStockInDetailView.ShowDialog();

				SysAuditTrailModel auditEntity = new SysAuditTrailModel
				{
					UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
					AuditDateTime = DateTime.Now,
					TableInformation = "TrnStockIn",
					FormInformation = "TrnStockInListView",
					ActionInformation = "Add Stock- In",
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
				new RepStockInDetailPrintOut(StockInModel.SelectedStockIn.Id);

				SysAuditTrailModel auditEntity = new SysAuditTrailModel
				{
					UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
					AuditDateTime = DateTime.Now,
					TableInformation = "TrnStockIn",
					FormInformation = "TrnStockInListView",
					ActionInformation = "Print Stock- In",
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
