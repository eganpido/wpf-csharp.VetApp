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
    public class TrnDisbursementViewModel : ViewModelBase
    {
		public int formId;
		public bool proceed;
		public UserRights userRights;
		private string currentUser;
		private string currentBranch;
		private string startDateFilter;
		private string endDateFilter;
		private string textfilter;
		private TrnDisbursementRepository disbursementRepository;
		private SysCurrentRepository sysCurrentRepository;
		private ICommand selectionChangedCommand;
		private ICommand editCommand;
		private ICommand addCommand;
		private ICommand deleteCommand;
		private ICommand printCommand;
		AuditTrail auditTrail;
		public TrnDisbursementModel DisbursementModel { get; set; }
		public TrnDisbursementViewModel()
		{
			userRights = new UserRights();
			formId = userRights.GetFormId("TrnDisbursementListView");
			disbursementRepository = new TrnDisbursementRepository();
			sysCurrentRepository = new SysCurrentRepository();
			DisbursementModel = new TrnDisbursementModel();
			YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
			startDateFilter = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).ToShortDateString();
			endDateFilter = DateTime.Now.ToShortDateString();
			GetDisbursementList(TextFilter, StartDateFilter, EndDateFilter);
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
				GetDisbursementList(TextFilter, StartDateFilter, EndDateFilter);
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
				GetDisbursementList(TextFilter, StartDateFilter, EndDateFilter);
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
				GetDisbursementList(TextFilter, StartDateFilter, EndDateFilter);
			}
		}
		public ICommand SelectionChangedCommand
		{
			get
			{
				if (selectionChangedCommand == null)
					selectionChangedCommand = new RelayCommand(param => GetSelectedDisbursement((int)param), null);

				return selectionChangedCommand;
			}
		}
		public ICommand EditCommand
		{
			get
			{
				if (editCommand == null)
					editCommand = new RelayCommand(param => ViewSelectedDisbursement((int)param), null);

				return editCommand;
			}
		}
		public ICommand DeleteCommand
		{
			get
			{
				if (deleteCommand == null)
					deleteCommand = new RelayCommand(param => DeleteSelectedDisbursement((int)param), null);

				return deleteCommand;
			}
		}
		public ICommand AddCommand
		{
			get
			{
				if (addCommand == null)
					addCommand = new RelayCommand(param => ViewAddDisbursement(), null);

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
		public void GetDisbursementList(string filter, string startDate, string endDate)
		{
			DisbursementModel.Disbursements = new ObservableCollection<TrnDisbursementModel>();
			if (filter != null)
			{
				disbursementRepository.GetAllFilter(filter, startDate, endDate).ForEach(data => DisbursementModel.Disbursements.Add(new TrnDisbursementModel()
				{
					Id = data.Id,
					DisbursementNumber = data.DisbursementNumber,
					DisbursementDate = data.DisbursementDate,
					BranchId = data.BranchId,
					BranchName = data.BranchName,
					ArticleId = data.ArticleId,
					Article = data.Article,
					PayTypeId = data.PayTypeId,
					PayType = data.PayType,
					Remarks = data.Remarks,
					Amount = data.Amount,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
					CreatedDateTime = data.CreatedDateTime,
					UpdatedById = data.UpdatedById,
					UpdatedDateTime = data.UpdatedDateTime
				}));
			}
			else
			{
				disbursementRepository.GetAll(startDate, endDate).ForEach(data => DisbursementModel.Disbursements.Add(new TrnDisbursementModel()
				{
					Id = data.Id,
					DisbursementNumber = data.DisbursementNumber,
					DisbursementDate = data.DisbursementDate,
					BranchId = data.BranchId,
					BranchName = data.BranchName,
					ArticleId = data.ArticleId,
					Article = data.Article,
					PayTypeId = data.PayTypeId,
					PayType = data.PayType,
					Remarks = data.Remarks,
					Amount = data.Amount,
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
		public void GetSelectedDisbursement(int id)
		{
			var selected = disbursementRepository.Get(id);
			DisbursementModel.SelectedDisbursement = new TrnDisbursementModel();
			DisbursementModel.SelectedDisbursement.Id = selected.Id;
			DisbursementModel.SelectedDisbursement.DisbursementNumber = selected.DisbursementNumber;
			DisbursementModel.SelectedDisbursement.DisbursementDate = selected.DisbursementDate;
			DisbursementModel.SelectedDisbursement.ArticleId = selected.ArticleId;
			DisbursementModel.SelectedDisbursement.Article = selected.Article;
			DisbursementModel.SelectedDisbursement.PayTypeId = selected.PayTypeId;
			DisbursementModel.SelectedDisbursement.PayType = selected.PayType;
			DisbursementModel.SelectedDisbursement.DisbursementType = selected.DisbursementType;
			DisbursementModel.SelectedDisbursement.Amount = selected.Amount;
			DisbursementModel.SelectedDisbursement.Remarks = selected.Remarks;
			DisbursementModel.SelectedDisbursement.IsLocked = selected.IsLocked;
			DisbursementModel.SelectedDisbursement.CreatedById = selected.CreatedById;
			DisbursementModel.SelectedDisbursement.CreatedByUsername = selected.CreatedByUsername;
			DisbursementModel.SelectedDisbursement.CreatedDateTime = selected.CreatedDateTime;
			DisbursementModel.SelectedDisbursement.UpdatedById = selected.UpdatedById;
			DisbursementModel.SelectedDisbursement.UpdatedByUsername = selected.UpdatedByUsername;
			DisbursementModel.SelectedDisbursement.UpdatedDateTime = selected.UpdatedDateTime;
		}
		private void ViewSelectedDisbursement(int id)
		{
			proceed = userRights.CanEdit(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				TrnDisbursementDetailView trnDibursementDetailView = new TrnDisbursementDetailView(id);
				trnDibursementDetailView.Closed += (ss, ee) =>
				{
					GetDisbursementList(TextFilter, StartDateFilter, EndDateFilter);
					DisbursementModel.SelectedDisbursement = null;
				};
				trnDibursementDetailView.ShowDialog();
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void DeleteSelectedDisbursement(int id)
		{
			proceed = userRights.CanDelete(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				if (YesNoDialog("Delete record?", "Delete"))
				{
					if (DisbursementModel.SelectedDisbursement.IsLocked == false)
					{
						disbursementRepository.DeleteRecord(id);
						GetDisbursementList(TextFilter, StartDateFilter, EndDateFilter);

						string oldRecord = auditTrail.GetObjectString(DisbursementModel.SelectedDisbursement);
						SysAuditTrailModel auditEntity = new SysAuditTrailModel
						{
							UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
							Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
							AuditDateTime = DateTime.Now,
							TableInformation = "TrnDisbursement",
							FormInformation = "TrnCashInOutListView",
							ActionInformation = "Delete Cash In / Out",
							PreviousRecordInformation = oldRecord,
							NewRecordInformation = "NA",
						};
						auditTrail.AddRecord(auditEntity);

						DisbursementModel.SelectedDisbursement = null;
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
		private void ViewAddDisbursement()
		{
			proceed = userRights.CanAdd(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				TrnDisbursementDetailView trnDisbursementDetailView = new TrnDisbursementDetailView(0);
				trnDisbursementDetailView.Closed += (ss, ee) =>
				{
					GetDisbursementList(TextFilter, StartDateFilter, EndDateFilter);
					DisbursementModel.SelectedDisbursement = null;
				};
				trnDisbursementDetailView.ShowDialog();

				SysAuditTrailModel auditEntity = new SysAuditTrailModel
				{
					UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
					AuditDateTime = DateTime.Now,
					TableInformation = "TrnDisbursement",
					FormInformation = "TrnCashInOutListView",
					ActionInformation = "Add Cash In / Out",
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
				new RepDisbursementDetailPrintOut(DisbursementModel.SelectedDisbursement.Id);

				SysAuditTrailModel auditEntity = new SysAuditTrailModel
				{
					UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
					AuditDateTime = DateTime.Now,
					TableInformation = "TrnDisbursement",
					FormInformation = "TrnCashInOutListView",
					ActionInformation = "Print Cash In / Out",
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
