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
    public class TrnReturnViewModel : ViewModelBase
    {
		public int formId;
		public bool proceed;
		public UserRights userRights;
		private string textfilter;
		private int _vrId;
		private int _customerId;
		private string companyName;
		private string programVersion;
		private TrnReturnRepository returnRepository;
		private SysCurrentRepository sysCurrentRepository;
		private ICommand selectionChangedCommand;
		private ICommand editCommand;
		private ICommand addCommand;
		private ICommand deleteCommand;
		AuditTrail auditTrail;
		public TrnReturnModel ReturnModel { get; set; }
		public TrnReturnViewModel(int vrId, int customerId)
		{
			userRights = new UserRights();
			formId = userRights.GetFormId("TrnReturnListView");
			_vrId = vrId;
			_customerId = customerId;
			returnRepository = new TrnReturnRepository();
			sysCurrentRepository = new SysCurrentRepository();
			ReturnModel = new TrnReturnModel();
			YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
			GetReturnList(TextFilter);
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
				GetReturnList(TextFilter);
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
					selectionChangedCommand = new RelayCommand(param => GetSelectedReturn((int)param), null);

				return selectionChangedCommand;
			}
		}
		public ICommand EditCommand
		{
			get
			{
				if (editCommand == null)
					editCommand = new RelayCommand(param => ViewSelectedReturn((int)param), null);

				return editCommand;
			}
		}
		public ICommand DeleteCommand
		{
			get
			{
				if (deleteCommand == null)
					deleteCommand = new RelayCommand(param => DeleteSelectedReturn((int)param), null);

				return deleteCommand;
			}
		}
		public ICommand AddCommand
		{
			get
			{
				if (addCommand == null)
					addCommand = new RelayCommand(param => ViewAddReturn(), null);

				return addCommand;
			}
		}
		public void GetReturnList(string filter)
		{
			ReturnModel.Returns = new ObservableCollection<TrnReturnModel>();
			if (filter != null)
			{
				returnRepository.GetAllFilter(filter, _vrId).ForEach(data => ReturnModel.Returns.Add(new TrnReturnModel()
				{
					Id = data.Id,
					VRId = data.VRId,
					BranchId = data.BranchId,
					BranchName = data.BranchName,
					ReturnNumber = data.ReturnNumber,
					ReturnDate = data.ReturnDate,
					VetRecordNumber = data.VetRecordNumber,
					CustomerId = data.CustomerId,
					Customer = data.Customer,
					Particulars = data.Particulars,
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
				returnRepository.GetAll(_vrId).ForEach(data => ReturnModel.Returns.Add(new TrnReturnModel()
				{
					Id = data.Id,
					VRId = data.VRId,
					BranchId = data.BranchId,
					BranchName = data.BranchName,
					ReturnNumber = data.ReturnNumber,
					ReturnDate = data.ReturnDate,
					VetRecordNumber = data.VetRecordNumber,
					CustomerId = data.CustomerId,
					Customer = data.Customer,
					Particulars = data.Particulars,
					Amount = data.Amount,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
					CreatedDateTime = data.CreatedDateTime,
					UpdatedById = data.UpdatedById,
					UpdatedDateTime = data.UpdatedDateTime
				}));
			}
		}
		public void GetSelectedReturn(int id)
		{
			var selected = returnRepository.Get(id);
			ReturnModel.SelectedReturn = new TrnReturnModel();
			ReturnModel.SelectedReturn.Id = selected.Id;
			ReturnModel.SelectedReturn.VRId = selected.VRId;
			ReturnModel.SelectedReturn.BranchId = selected.BranchId;
			ReturnModel.SelectedReturn.BranchName = selected.BranchName;
			ReturnModel.SelectedReturn.ReturnNumber = selected.ReturnNumber;
			ReturnModel.SelectedReturn.ReturnDate = selected.ReturnDate;
			ReturnModel.SelectedReturn.VetRecordNumber = selected.VetRecordNumber;
			ReturnModel.SelectedReturn.CustomerId = selected.CustomerId;
			ReturnModel.SelectedReturn.Customer = selected.Customer;
			ReturnModel.SelectedReturn.Particulars = selected.Particulars;
			ReturnModel.SelectedReturn.Amount = selected.Amount;
			ReturnModel.SelectedReturn.IsLocked = selected.IsLocked;
			ReturnModel.SelectedReturn.CreatedById = selected.CreatedById;
			ReturnModel.SelectedReturn.CreatedByUsername = selected.CreatedByUsername;
			ReturnModel.SelectedReturn.CreatedDateTime = selected.CreatedDateTime;
			ReturnModel.SelectedReturn.UpdatedById = selected.UpdatedById;
			ReturnModel.SelectedReturn.UpdatedByUsername = selected.UpdatedByUsername;
			ReturnModel.SelectedReturn.UpdatedDateTime = selected.UpdatedDateTime;
		}
		private void ViewSelectedReturn(int id)
		{
			proceed = userRights.CanEdit(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				TrnReturnDetailView trnReturnDetailView = new TrnReturnDetailView(id, ReturnModel.SelectedReturn.CustomerId, ReturnModel.SelectedReturn.VRId);
				trnReturnDetailView.Closed += (ss, ee) =>
				{
					GetReturnList(TextFilter);
					ReturnModel.SelectedReturn = null;
				};
				trnReturnDetailView.ShowDialog();
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void DeleteSelectedReturn(int id)
		{
			proceed = userRights.CanDelete(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				if (YesNoDialog("Delete record?", "Delete"))
				{
					if (ReturnModel.SelectedReturn.IsLocked == false)
					{
						returnRepository.DeleteRecord(id);
						GetReturnList(TextFilter);

						string oldRecord = auditTrail.GetObjectString(ReturnModel.SelectedReturn);
						SysAuditTrailModel auditEntity = new SysAuditTrailModel
						{
							UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
							Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
							AuditDateTime = DateTime.Now,
							TableInformation = "TrnReturn",
							FormInformation = "TrnReturnListView",
							ActionInformation = "Delete Return",
							PreviousRecordInformation = oldRecord,
							NewRecordInformation = "NA",
						};
						auditTrail.AddRecord(auditEntity);

						ReturnModel.SelectedReturn = null;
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
		private void ViewAddReturn()
		{
			proceed = userRights.CanAdd(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				TrnReturnDetailView trnReturnDetailView = new TrnReturnDetailView(0, _customerId, _vrId);
				trnReturnDetailView.Closed += (ss, ee) =>
				{
					GetReturnList(TextFilter);
					ReturnModel.SelectedReturn = null;
				};
				trnReturnDetailView.ShowDialog();

				SysAuditTrailModel auditEntity = new SysAuditTrailModel
				{
					UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
					AuditDateTime = DateTime.Now,
					TableInformation = "TrnReturn",
					FormInformation = "TrnReturnListView",
					ActionInformation = "Add Return",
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
	}
}
