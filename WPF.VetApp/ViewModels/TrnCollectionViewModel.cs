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
    public class TrnCollectionViewModel : ViewModelBase
    {
		public int formId;
		public bool proceed;
		public UserRights userRights;
		private string textfilter;
		private int _vrId;
		private int _customerId;
		private string companyName;
		private string programVersion;
		private TrnCollectionRepository collectionRepository;
		private SysCurrentRepository sysCurrentRepository;
		private ICommand selectionChangedCommand;
		private ICommand editCommand;
		private ICommand addCommand;
		private ICommand deleteCommand;
		private ICommand printCommand;
		AuditTrail auditTrail;
		public TrnCollectionModel CollectionModel { get; set; }
		public TrnCollectionViewModel(int vrId, int customerId)
		{
			userRights = new UserRights();
			formId = userRights.GetFormId("TrnCollectionListView");
			_vrId = vrId;
			_customerId = customerId;
			collectionRepository = new TrnCollectionRepository();
			sysCurrentRepository = new SysCurrentRepository();
			CollectionModel = new TrnCollectionModel();
			YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
			GetCollectionList(TextFilter, _vrId);
			SetCurrent();
			auditTrail = new AuditTrail();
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
				GetCollectionList(TextFilter, _vrId);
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
					selectionChangedCommand = new RelayCommand(param => GetSelectedCollection((int)param), null);

				return selectionChangedCommand;
			}
		}
		public ICommand EditCommand
		{
			get
			{
				if (editCommand == null)
					editCommand = new RelayCommand(param => ViewSelectedCollection((int)param), null);

				return editCommand;
			}
		}
		public ICommand DeleteCommand
		{
			get
			{
				if (deleteCommand == null)
					deleteCommand = new RelayCommand(param => DeleteSelectedCollection((int)param), null);

				return deleteCommand;
			}
		}
		public ICommand AddCommand
		{
			get
			{
				if (addCommand == null)
					addCommand = new RelayCommand(param => ViewAddCollection(), null);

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
		public void GetCollectionList(string filter, int vrId)
		{
			CollectionModel.Collections = new ObservableCollection<TrnCollectionModel>();
			if (filter != null)
			{
				collectionRepository.GetAllFilter(filter, vrId).ForEach(data => CollectionModel.Collections.Add(new TrnCollectionModel()
				{
					Id = data.Id,
					BranchId = data.BranchId,
					BranchName = data.BranchName,
					VRId = data.VRId,
					ORNumber = data.ORNumber,
					ORDate = data.ORDate,
					VetRecordNumber = data.VetRecordNumber,
					CustomerId = data.CustomerId,
					Customer = data.Customer,
					Particulars = data.Particulars,
					ManualORNumber = data.ManualORNumber,
					BalanceAmount = data.BalanceAmount,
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
				collectionRepository.GetAll(_vrId).ForEach(data => CollectionModel.Collections.Add(new TrnCollectionModel()
				{
					Id = data.Id,
					BranchId = data.BranchId,
					BranchName = data.BranchName,
					VRId = data.VRId,
					ORNumber = data.ORNumber,
					ORDate = data.ORDate,
					VetRecordNumber = data.VetRecordNumber,
					CustomerId = data.CustomerId,
					Customer = data.Customer,
					Particulars = data.Particulars,
					ManualORNumber = data.ManualORNumber,
					BalanceAmount = data.BalanceAmount,
					Amount = data.Amount,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
					CreatedDateTime = data.CreatedDateTime,
					UpdatedById = data.UpdatedById,
					UpdatedDateTime = data.UpdatedDateTime
				}));
			}
		}
		public void GetSelectedCollection(int id)
		{
			var selected = collectionRepository.Get(id);
			CollectionModel.SelectedCollection = new TrnCollectionModel();
			CollectionModel.SelectedCollection.Id = selected.Id;
			CollectionModel.SelectedCollection.BranchId = selected.BranchId;
			CollectionModel.SelectedCollection.BranchName = selected.BranchName;
			CollectionModel.SelectedCollection.VRId = selected.VRId;
			CollectionModel.SelectedCollection.ORNumber = selected.ORNumber;
			CollectionModel.SelectedCollection.ORDate = selected.ORDate;
			CollectionModel.SelectedCollection.VetRecordNumber = selected.VetRecordNumber;
			CollectionModel.SelectedCollection.CustomerId = selected.CustomerId;
			CollectionModel.SelectedCollection.Customer = selected.Customer;
			CollectionModel.SelectedCollection.Particulars = selected.Particulars;
			CollectionModel.SelectedCollection.ManualORNumber = selected.ManualORNumber;
			CollectionModel.SelectedCollection.BalanceAmount = selected.BalanceAmount;
			CollectionModel.SelectedCollection.Amount = selected.Amount;
			CollectionModel.SelectedCollection.IsLocked = selected.IsLocked;
			CollectionModel.SelectedCollection.CreatedById = selected.CreatedById;
			CollectionModel.SelectedCollection.CreatedByUsername = selected.CreatedByUsername;
			CollectionModel.SelectedCollection.CreatedDateTime = selected.CreatedDateTime;
			CollectionModel.SelectedCollection.UpdatedById = selected.UpdatedById;
			CollectionModel.SelectedCollection.UpdatedByUsername = selected.UpdatedByUsername;
			CollectionModel.SelectedCollection.UpdatedDateTime = selected.UpdatedDateTime;
		}
		private void ViewSelectedCollection(int id)
		{
			proceed = userRights.CanEdit(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				TrnCollectionDetailView trnCollectionDetailView = new TrnCollectionDetailView(id, CollectionModel.SelectedCollection.CustomerId, CollectionModel.SelectedCollection.VRId);
				trnCollectionDetailView.Closed += (ss, ee) =>
				{
					GetCollectionList(TextFilter, _vrId);
					CollectionModel.SelectedCollection = null;
				};
				trnCollectionDetailView.ShowDialog();
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void DeleteSelectedCollection(int id)
		{
			proceed = userRights.CanDelete(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				if (YesNoDialog("Delete record?", "Delete"))
				{
					if (CollectionModel.SelectedCollection.IsLocked == false)
					{
						collectionRepository.DeleteRecord(id);
						GetCollectionList(TextFilter, _vrId);

						string oldRecord = auditTrail.GetObjectString(CollectionModel.SelectedCollection);
						SysAuditTrailModel auditEntity = new SysAuditTrailModel
						{
							UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
							Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
							AuditDateTime = DateTime.Now,
							TableInformation = "TrnCollection",
							FormInformation = "TrnCollectionListView",
							ActionInformation = "Delete Payment",
							PreviousRecordInformation = oldRecord,
							NewRecordInformation = "NA",
						};
						auditTrail.AddRecord(auditEntity);

						CollectionModel.SelectedCollection = null;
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
		private void ViewAddCollection()
		{
			proceed = userRights.CanAdd(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				TrnCollectionDetailView trnCollectionDetailView = new TrnCollectionDetailView(0, _customerId, _vrId);
				trnCollectionDetailView.Closed += (ss, ee) =>
				{
					GetCollectionList(TextFilter, _vrId);
					CollectionModel.SelectedCollection = null;
				};
				trnCollectionDetailView.ShowDialog();

				SysAuditTrailModel auditEntity = new SysAuditTrailModel
				{
					UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
					AuditDateTime = DateTime.Now,
					TableInformation = "TrnCollection",
					FormInformation = "TrnCollectionListView",
					ActionInformation = "Add Payment",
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
		public void SetCurrent()
		{
			CompanyName = sysCurrentRepository.GetCurrentSettings().CompanyName;
			ProgramVersion = sysCurrentRepository.GetCurrentSettings().ProgramVersion;
		}
		private void Print()
		{
			proceed = userRights.CanPrint(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				if (YesNoDialog("Press [Yes] for AR and [No] for AR with Payment Summary?", "Print"))
                {
					new RepCollectionPaymentSummaryPrintOut(CollectionModel.SelectedCollection.Id);
				}
                else
                {
					new RepCollectionPaymentSummaryPrintOut(CollectionModel.SelectedCollection.Id);
				}

				SysAuditTrailModel auditEntity = new SysAuditTrailModel
				{
					UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
					AuditDateTime = DateTime.Now,
					TableInformation = "TrnCollection",
					FormInformation = "TrnCollectionListView",
					ActionInformation = "Print Acknowledge Receipt",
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
