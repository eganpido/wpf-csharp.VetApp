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
    public class MstTaxTypeViewModel: ViewModelBase
    {
		public int formId;
		public bool proceed;
		public UserRights userRights;
		private string currentUser;
		private string currentBranch;
		private string textfilter;
		private MstTaxTypeRepository taxTypeRepository;
		private SysCurrentRepository sysCurrentRepository;
		private ICommand selectionChangedCommand;
		private ICommand editCommand;
		private ICommand addCommand;
		private ICommand deleteCommand;
		AuditTrail auditTrail;
		public MstTaxTypeModel TaxTypeModel { get; set; }
		public MstTaxTypeViewModel()
		{
			userRights = new UserRights();
			formId = userRights.GetFormId("MstTaxTypeListView");
			taxTypeRepository = new MstTaxTypeRepository();
			sysCurrentRepository = new SysCurrentRepository();
			TaxTypeModel = new MstTaxTypeModel();
			YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
			GetTaxTypeList(TextFilter);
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
				GetTaxTypeList(TextFilter);
			}
		}
		public ICommand SelectionChangedCommand
		{
			get
			{
				if (selectionChangedCommand == null)
					selectionChangedCommand = new RelayCommand(param => GetSelectedTaxType((int)param), null);

				return selectionChangedCommand;
			}
		}
		public ICommand EditCommand
		{
			get
			{
				if (editCommand == null)
					editCommand = new RelayCommand(param => ViewSelectedTaxType((int)param), null);

				return editCommand;
			}
		}
		public ICommand DeleteCommand
		{
			get
			{
				if (deleteCommand == null)
					deleteCommand = new RelayCommand(param => DeleteSelectedTaxType((int)param), null);

				return deleteCommand;
			}
		}
		public ICommand AddCommand
		{
			get
			{
				if (addCommand == null)
					addCommand = new RelayCommand(param => ViewAddTaxType(), null);

				return addCommand;
			}
		}
		public void GetTaxTypeList(string filter)
		{
			TaxTypeModel.TaxTypes = new ObservableCollection<MstTaxTypeModel>();
			if (filter != null)
			{
				taxTypeRepository.GetAllFilter(filter).ForEach(data => TaxTypeModel.TaxTypes.Add(new MstTaxTypeModel()
				{
					Id = data.Id,
					TaxType = data.TaxType,
					TaxRate = data.TaxRate,
					IsInclusive = data.IsInclusive,
					AccountId = data.AccountId,
					Account = data.Account,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
					CreatedDateTime = data.CreatedDateTime,
					UpdatedById = data.UpdatedById,
					UpdatedDateTime = data.UpdatedDateTime
				}));
			}
			else
			{
				taxTypeRepository.GetAll().ForEach(data => TaxTypeModel.TaxTypes.Add(new MstTaxTypeModel()
				{
					Id = data.Id,
					TaxType = data.TaxType,
					TaxRate = data.TaxRate,
					IsInclusive = data.IsInclusive,
					AccountId = data.AccountId,
					Account = data.Account,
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
		public void GetSelectedTaxType(int id)
		{
			var selected = taxTypeRepository.Get(id);
			TaxTypeModel.SelectedTax = new MstTaxTypeModel();
			TaxTypeModel.SelectedTax.Id = selected.Id;
			TaxTypeModel.SelectedTax.TaxType = selected.TaxType;
			TaxTypeModel.SelectedTax.TaxRate = selected.TaxRate;
			TaxTypeModel.SelectedTax.IsInclusive = selected.IsInclusive;
			TaxTypeModel.SelectedTax.AccountId = selected.AccountId;
			TaxTypeModel.SelectedTax.Account = selected.Account;
			TaxTypeModel.SelectedTax.IsLocked = selected.IsLocked;
			TaxTypeModel.SelectedTax.CreatedById = selected.CreatedById;
			TaxTypeModel.SelectedTax.CreatedByUsername = selected.CreatedByUsername;
			TaxTypeModel.SelectedTax.CreatedDateTime = selected.CreatedDateTime;
			TaxTypeModel.SelectedTax.UpdatedById = selected.UpdatedById;
			TaxTypeModel.SelectedTax.UpdatedByUsername = selected.UpdatedByUsername;
			TaxTypeModel.SelectedTax.UpdatedDateTime = selected.UpdatedDateTime;
		}
		private void ViewSelectedTaxType(int id)
		{
			proceed = userRights.CanEdit(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstTaxTypeDetailView mstTaxTypeDetailView = new MstTaxTypeDetailView(id);
				mstTaxTypeDetailView.Closed += (ss, ee) =>
				{
					GetTaxTypeList(TextFilter);
					TaxTypeModel.SelectedTax = null;
				};
				mstTaxTypeDetailView.ShowDialog();
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void DeleteSelectedTaxType(int id)
		{
			proceed = userRights.CanDelete(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				if (YesNoDialog("Delete record?", "Delete"))
				{
					if (TaxTypeModel.SelectedTax.IsLocked == false)
					{
						taxTypeRepository.DeleteRecord(id);
						GetTaxTypeList(TextFilter);

						string oldRecord = auditTrail.GetObjectString(TaxTypeModel.SelectedTax);
						SysAuditTrailModel auditEntity = new SysAuditTrailModel
						{
							UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
							Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
							AuditDateTime = DateTime.Now,
							TableInformation = "MstTaxType",
							FormInformation = "MstTaxTypeListView",
							ActionInformation = "Delete Tax Type",
							PreviousRecordInformation = oldRecord,
							NewRecordInformation = "NA",
						};
						auditTrail.AddRecord(auditEntity);

						TaxTypeModel.SelectedTax = null;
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
		private void ViewAddTaxType()
		{
			proceed = userRights.CanAdd(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstTaxTypeDetailView mstTaxTypeDetailView = new MstTaxTypeDetailView(0);
				mstTaxTypeDetailView.Closed += (ss, ee) =>
				{
					GetTaxTypeList(TextFilter);
					TaxTypeModel.SelectedTax = null;
				};
				mstTaxTypeDetailView.ShowDialog();

				string oldRecord = auditTrail.GetObjectString(TaxTypeModel.SelectedTax);
				SysAuditTrailModel auditEntity = new SysAuditTrailModel
				{
					UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
					AuditDateTime = DateTime.Now,
					TableInformation = "MstTaxType",
					FormInformation = "MstTaxTypeListView",
					ActionInformation = "Add Tax Type",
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
