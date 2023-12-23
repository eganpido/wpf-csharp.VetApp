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
    public class TrnStockOutViewModel : ViewModelBase
    {
		public int formId;
		public bool proceed;
		public UserRights userRights;
		private string currentUser;
		private string currentBranch;
		private string startDateFilter;
		private string endDateFilter;
		private string textfilter;
		AuditTrail auditTrail;
		private TrnStockOutRepository stockOutRepository;
		private SysCurrentRepository sysCurrentRepository;
		private ICommand selectionChangedCommand;
		private ICommand editCommand;
		private ICommand addCommand;
		private ICommand deleteCommand;
		private ICommand printCommand;
		public TrnStockOutModel StockOutModel { get; set; }
		public TrnStockOutViewModel()
		{
			userRights = new UserRights();
			formId = userRights.GetFormId("TrnStockOutListView");
			stockOutRepository = new TrnStockOutRepository();
			sysCurrentRepository = new SysCurrentRepository();
			StockOutModel = new TrnStockOutModel();
			YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
			startDateFilter = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).ToShortDateString();
			endDateFilter = DateTime.Now.ToShortDateString();
			GetStockOutList(TextFilter, StartDateFilter, EndDateFilter);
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
				GetStockOutList(TextFilter, StartDateFilter, EndDateFilter);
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
				GetStockOutList(TextFilter, StartDateFilter, EndDateFilter);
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
				GetStockOutList(TextFilter, StartDateFilter, EndDateFilter);
			}
		}
		public ICommand SelectionChangedCommand
		{
			get
			{
				if (selectionChangedCommand == null)
					selectionChangedCommand = new RelayCommand(param => GetSelectedStockOut((int)param), null);

				return selectionChangedCommand;
			}
		}
		public ICommand EditCommand
		{
			get
			{
				if (editCommand == null)
					editCommand = new RelayCommand(param => ViewSelectedStockOut((int)param), null);

				return editCommand;
			}
		}
		public ICommand DeleteCommand
		{
			get
			{
				if (deleteCommand == null)
					deleteCommand = new RelayCommand(param => DeleteSelectedStockOut((int)param), null);

				return deleteCommand;
			}
		}
		public ICommand AddCommand
		{
			get
			{
				if (addCommand == null)
					addCommand = new RelayCommand(param => ViewAddStockOut(), null);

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
		public void GetStockOutList(string filter, string startDate, string endDate)
		{
			StockOutModel.StockOuts = new ObservableCollection<TrnStockOutModel>();
			if (filter != null)
			{
				stockOutRepository.GetAllFilter(filter, startDate, endDate).ForEach(data => StockOutModel.StockOuts.Add(new TrnStockOutModel()
				{
					Id = data.Id,
					BranchId = data.BranchId,
					BranchName = data.BranchName,
					OTNumber = data.OTNumber,
					OTDate = data.OTDate,
					ManualOTNumber = data.ManualOTNumber,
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
				stockOutRepository.GetAll(startDate, endDate).ForEach(data => StockOutModel.StockOuts.Add(new TrnStockOutModel()
				{
					Id = data.Id,
					BranchId = data.BranchId,
					BranchName = data.BranchName,
					OTNumber = data.OTNumber,
					OTDate = data.OTDate,
					ManualOTNumber = data.ManualOTNumber,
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
		public void GetSelectedStockOut(int id)
		{
			var selected = stockOutRepository.Get(id);
			StockOutModel.SelectedStockOut = new TrnStockOutModel();
			StockOutModel.SelectedStockOut.Id = selected.Id;
			StockOutModel.SelectedStockOut.OTNumber = selected.OTNumber;
			StockOutModel.SelectedStockOut.OTDate = selected.OTDate;
			StockOutModel.SelectedStockOut.ManualOTNumber = selected.ManualOTNumber;
			StockOutModel.SelectedStockOut.Particulars = selected.Particulars;
			StockOutModel.SelectedStockOut.IsLocked = selected.IsLocked;
			StockOutModel.SelectedStockOut.CreatedById = selected.CreatedById;
			StockOutModel.SelectedStockOut.CreatedByUsername = selected.CreatedByUsername;
			StockOutModel.SelectedStockOut.CreatedDateTime = selected.CreatedDateTime;
			StockOutModel.SelectedStockOut.UpdatedById = selected.UpdatedById;
			StockOutModel.SelectedStockOut.UpdatedByUsername = selected.UpdatedByUsername;
			StockOutModel.SelectedStockOut.UpdatedDateTime = selected.UpdatedDateTime;
		}
		private void ViewSelectedStockOut(int id)
		{
			proceed = userRights.CanEdit(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				TrnStockOutDetailView trnStockOutDetailView = new TrnStockOutDetailView(id);
				trnStockOutDetailView.Closed += (ss, ee) =>
				{
					GetStockOutList(TextFilter, StartDateFilter, EndDateFilter);
					StockOutModel.SelectedStockOut = null;
				};
				trnStockOutDetailView.ShowDialog();
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void DeleteSelectedStockOut(int id)
		{
			proceed = userRights.CanDelete(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				if (YesNoDialog("Delete record?", "Delete"))
				{
					if (StockOutModel.SelectedStockOut.IsLocked == false)
					{
						stockOutRepository.DeleteRecord(id);
						GetStockOutList(TextFilter, StartDateFilter, EndDateFilter);

						string oldRecord = auditTrail.GetObjectString(StockOutModel.SelectedStockOut);
						SysAuditTrailModel auditEntity = new SysAuditTrailModel
						{
							UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
							Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
							AuditDateTime = DateTime.Now,
							TableInformation = "TrnStockOut",
							FormInformation = "TrnStockOutListView",
							ActionInformation = "Delete Stock- Out",
							PreviousRecordInformation = oldRecord,
							NewRecordInformation = "NA",
						};
						auditTrail.AddRecord(auditEntity);

						StockOutModel.SelectedStockOut = null;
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
		private void ViewAddStockOut()
		{
			proceed = userRights.CanAdd(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				TrnStockOutDetailView trnStockOutDetailView = new TrnStockOutDetailView(0);
				trnStockOutDetailView.Closed += (ss, ee) =>
				{
					GetStockOutList(TextFilter, StartDateFilter, EndDateFilter);
					StockOutModel.SelectedStockOut = null;
				};
				trnStockOutDetailView.ShowDialog();

				SysAuditTrailModel auditEntity = new SysAuditTrailModel
				{
					UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
					AuditDateTime = DateTime.Now,
					TableInformation = "TrnStockOut",
					FormInformation = "TrnStockOutListView",
					ActionInformation = "Add Stock- Out",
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
				new RepStockOutDetailPrintOut(StockOutModel.SelectedStockOut.Id);

				SysAuditTrailModel auditEntity = new SysAuditTrailModel
				{
					UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
					AuditDateTime = DateTime.Now,
					TableInformation = "TrnStockOut",
					FormInformation = "TrnStockOutListView",
					ActionInformation = "Print Stock- Out",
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
