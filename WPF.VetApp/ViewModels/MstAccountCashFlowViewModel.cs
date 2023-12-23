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
    public class MstAccountCashFlowViewModel : ViewModelBase
    {
		public int formId;
		public bool proceed;
		public UserRights userRights;
		private string currentUser;
		private string currentBranch;
		private string textfilter;
		private MstAccountCashFlowRepository accountCashFlowRepository;
		private SysCurrentRepository sysCurrentRepository;
		private ICommand selectionChangedCommand;
		private ICommand editCommand;
		private ICommand addCommand;
		private ICommand deleteCommand;
		AuditTrail auditTrail;
		public MstAccountCashFlowModel AccountCashFlowModel { get; set; }
		public MstAccountCashFlowViewModel()
		{
			userRights = new UserRights();
			formId = userRights.GetFormId("MstAccountCashFlowListView");
			accountCashFlowRepository = new MstAccountCashFlowRepository();
			sysCurrentRepository = new SysCurrentRepository();
			AccountCashFlowModel = new MstAccountCashFlowModel();
			YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
			GetAccountCashFlowList(TextFilter);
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
				GetAccountCashFlowList(TextFilter);
			}
		}
		public ICommand SelectionChangedCommand
		{
			get
			{
				if (selectionChangedCommand == null)
					selectionChangedCommand = new RelayCommand(param => GetSelectedAccountCashFlow((int)param), null);

				return selectionChangedCommand;
			}
		}
		public ICommand EditCommand
		{
			get
			{
				if (editCommand == null)
					editCommand = new RelayCommand(param => ViewSelectedAccountCashFlow((int)param), null);

				return editCommand;
			}
		}
		public ICommand DeleteCommand
		{
			get
			{
				if (deleteCommand == null)
					deleteCommand = new RelayCommand(param => DeleteSelectedAccountCashFlow((int)param), null);

				return deleteCommand;
			}
		}
		public ICommand AddCommand
		{
			get
			{
				if (addCommand == null)
					addCommand = new RelayCommand(param => ViewAddAccountCashFlow(), null);

				return addCommand;
			}
		}
		public void GetAccountCashFlowList(string filter)
		{
			AccountCashFlowModel.AccountCashFlows = new ObservableCollection<MstAccountCashFlowModel>();
			if (filter != null)
			{
				accountCashFlowRepository.GetAllFilter(filter).ForEach(data => AccountCashFlowModel.AccountCashFlows.Add(new MstAccountCashFlowModel()
				{
					Id = data.Id,
					AccountCashFlowCode = data.AccountCashFlowCode,
					AccountCashFlow = data.AccountCashFlow,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
					CreatedDateTime = data.CreatedDateTime,
					UpdatedById = data.UpdatedById,
					UpdatedDateTime = data.UpdatedDateTime
				}));
			}
			else
			{
				accountCashFlowRepository.GetAll().ForEach(data => AccountCashFlowModel.AccountCashFlows.Add(new MstAccountCashFlowModel()
				{
					Id = data.Id,
					AccountCashFlowCode = data.AccountCashFlowCode,
					AccountCashFlow = data.AccountCashFlow,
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
		public void GetSelectedAccountCashFlow(int id)
		{
			var selected = accountCashFlowRepository.Get(id);
			AccountCashFlowModel.SelectedAccountCashFlow = new MstAccountCashFlowModel();
			AccountCashFlowModel.SelectedAccountCashFlow.Id = selected.Id;
			AccountCashFlowModel.SelectedAccountCashFlow.AccountCashFlowCode = selected.AccountCashFlowCode;
			AccountCashFlowModel.SelectedAccountCashFlow.AccountCashFlow = selected.AccountCashFlow;
			AccountCashFlowModel.SelectedAccountCashFlow.IsLocked = selected.IsLocked;
			AccountCashFlowModel.SelectedAccountCashFlow.CreatedById = selected.CreatedById;
			AccountCashFlowModel.SelectedAccountCashFlow.CreatedByUsername = selected.CreatedByUsername;
			AccountCashFlowModel.SelectedAccountCashFlow.CreatedDateTime = selected.CreatedDateTime;
			AccountCashFlowModel.SelectedAccountCashFlow.UpdatedById = selected.UpdatedById;
			AccountCashFlowModel.SelectedAccountCashFlow.UpdatedByUsername = selected.UpdatedByUsername;
			AccountCashFlowModel.SelectedAccountCashFlow.UpdatedDateTime = selected.UpdatedDateTime;
		}
		private void ViewSelectedAccountCashFlow(int id)
		{
			proceed = userRights.CanEdit(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstAccountCashFlowDetailView mstAccountCashFlowDetailView = new MstAccountCashFlowDetailView(id);
				mstAccountCashFlowDetailView.Closed += (ss, ee) =>
				{
					GetAccountCashFlowList(TextFilter);
					AccountCashFlowModel.SelectedAccountCashFlow = null;
				};
				mstAccountCashFlowDetailView.ShowDialog();
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void DeleteSelectedAccountCashFlow(int id)
		{
			proceed = userRights.CanDelete(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				if (YesNoDialog("Delete record?", "Delete"))
				{
					if (AccountCashFlowModel.SelectedAccountCashFlow.IsLocked == false)
					{
						accountCashFlowRepository.DeleteRecord(id);
						GetAccountCashFlowList(TextFilter);

						string oldRecord = auditTrail.GetObjectString(AccountCashFlowModel.SelectedAccountCashFlow);
						SysAuditTrailModel auditEntity = new SysAuditTrailModel
						{
							UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
							Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
							AuditDateTime = DateTime.Now,
							TableInformation = "MstAccountCashFlow",
							FormInformation = "MstAccountCashFlowListView",
							ActionInformation = "Delete Account Cash Flow",
							PreviousRecordInformation = oldRecord,
							NewRecordInformation = "NA",
						};
						auditTrail.AddRecord(auditEntity);

						AccountCashFlowModel.SelectedAccountCashFlow = null;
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
		private void ViewAddAccountCashFlow()
		{
			proceed = userRights.CanAdd(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstAccountCashFlowDetailView mstAccountCashFlowDetailView = new MstAccountCashFlowDetailView(0);
				mstAccountCashFlowDetailView.Closed += (ss, ee) =>
				{
					GetAccountCashFlowList(TextFilter);
					AccountCashFlowModel.SelectedAccountCashFlow = null;
				};
				mstAccountCashFlowDetailView.ShowDialog();

				SysAuditTrailModel auditEntity = new SysAuditTrailModel
				{
					UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
					AuditDateTime = DateTime.Now,
					TableInformation = "MstAccountCashFlow",
					FormInformation = "MstAccountCashFlowListView",
					ActionInformation = "Delete Account Cash Flow",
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
