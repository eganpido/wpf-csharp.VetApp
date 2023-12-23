using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using WPF.VetApp.Business;
using WPF.VetApp.DataAccess;
using WPF.VetApp.Models;
using WPF.VetApp.Views;

namespace WPF.VetApp.ViewModels
{
    public class MstCompanyViewModel : ViewModelBase
    {
		public int formId;
		public bool proceed;
		public UserRights userRights;
		private ICommand _selectionChangedCommand;
		private ICommand branchSelectionChangedCommand;
		private ICommand editCommand;
		private ICommand addCommand;
		private ICommand deleteCommand;
		private ICommand editBranchCommand;
		private ICommand addBranchCommand;
		private ICommand deleteBranchCommand;
		private MstCompanyRepository companyRepository;
		private MstBranchRepository branchRepository;
		private SysCurrentRepository syscurrentrepository;
		private string currentUser;
		private string currentBranch;
		AuditTrail auditTrail;
		public MstCompanyModel CompanyModel { get; set; }
        public MstBranchModel BranchModel { get; set; }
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
		public ICommand SelectionChangedCommand
		{
			get
			{
				if (_selectionChangedCommand == null)
					_selectionChangedCommand = new RelayCommand(param => GetSelectedCompany((int)param), null);

				return _selectionChangedCommand;
			}
		}
		public ICommand BranchSelectionChangedCommand
		{
			get
			{
				if (branchSelectionChangedCommand == null)
					branchSelectionChangedCommand = new RelayCommand(param => GetSelectedBranch((int)param), null);

				return branchSelectionChangedCommand;
			}
		}
		public ICommand EditCommand
		{
			get
			{
				if (editCommand == null)
					editCommand = new RelayCommand(param => ViewSelectedCompany((int)param), null);

				return editCommand;
			}
		}
		public ICommand DeleteCommand
		{
			get
			{
				if (deleteCommand == null)
					deleteCommand = new RelayCommand(param => DeleteSelectedCompany((int)param), null);

				return deleteCommand;
			}
		}
        public ICommand AddCommand
		{
			get
			{
				if (addCommand == null)
					addCommand = new RelayCommand(param => ViewAddCompany(), null);

				return addCommand;
			}
		}
		public ICommand EditBranchCommand
		{
			get
			{
				if (editBranchCommand == null)
					editBranchCommand = new RelayCommand(param => ViewSelectedBranch((int)param), null);

				return editBranchCommand;
			}
		}
		public ICommand DeleteBranchCommand
		{
			get
			{
				if (deleteBranchCommand == null)
					deleteBranchCommand = new RelayCommand(param => DeleteSelectedBranch((int)param), null);

				return deleteBranchCommand;
			}
		}
		public ICommand AddBranchCommand
		{
			get
			{
				if (addBranchCommand == null)
					addBranchCommand = new RelayCommand(param => ViewAddBranch(), null);

				return addBranchCommand;
			}
		}
		private void ViewSelectedCompany(int id)
		{
			proceed = userRights.CanEdit(syscurrentrepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstCompanyDetailView mstCompanyDetailView = new MstCompanyDetailView(id);
				mstCompanyDetailView.Closed += (ss, ee) =>
				{
					GetCompanyList(TextFilter);
					CompanyModel.SelectedCompany = null;
					BranchModel.Branches = null;
				};
				mstCompanyDetailView.ShowDialog();
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void ViewAddCompany()
		{
			proceed = userRights.CanAdd(syscurrentrepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstCompanyDetailView mstCompanyDetailView = new MstCompanyDetailView(0);
				mstCompanyDetailView.Closed += (ss, ee) =>
				{
					GetCompanyList(TextFilter);
					BranchModel.SelectedBranch = null;
					CompanyModel.SelectedCompany = null;
					BranchModel.Branches = null;
				};
				mstCompanyDetailView.ShowDialog();

				SysAuditTrailModel auditEntity = new SysAuditTrailModel
				{
					UserId = syscurrentrepository.GetCurrentSettings().CurrentUserId,
					Username = syscurrentrepository.GetCurrentSettings().CurrentUserName,
					AuditDateTime = DateTime.Now,
					TableInformation = "MstCompany",
					FormInformation = "MstCompanyListView",
					ActionInformation = "Add Company",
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
		private void DeleteSelectedCompany(int id)
		{
			proceed = userRights.CanDelete(syscurrentrepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				if (YesNoDialog("Delete record?", "Delete"))
				{
					if (CompanyModel.SelectedCompany.IsLocked == false)
					{
						companyRepository.DeleteRecord(id);
						GetCompanyList(TextFilter);

						string oldRecord = auditTrail.GetObjectString(CompanyModel.SelectedCompany);
						SysAuditTrailModel auditEntity = new SysAuditTrailModel
						{
							UserId = syscurrentrepository.GetCurrentSettings().CurrentUserId,
							Username = syscurrentrepository.GetCurrentSettings().CurrentUserName,
							AuditDateTime = DateTime.Now,
							TableInformation = "MstCompany",
							FormInformation = "MstCompanyListView",
							ActionInformation = "Delete Company",
							PreviousRecordInformation = oldRecord,
							NewRecordInformation = "NA",
						};
						auditTrail.AddRecord(auditEntity);

						CompanyModel.SelectedCompany = null;
						BranchModel.SelectedBranch = null;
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
		private void ViewSelectedBranch(int branchId)
		{
			proceed = userRights.CanEdit(syscurrentrepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstBranchDetailView mstBranchDetailView = new MstBranchDetailView(branchId, CompanyModel.SelectedCompany.Id);
				mstBranchDetailView.Closed += (ss, ee) =>
				{
					GetBranchList(TextBranchFilter, CompanyModel.SelectedCompany.Id);
					BranchModel.SelectedBranch = null;
				};
				mstBranchDetailView.ShowDialog();
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void ViewAddBranch()
		{
			proceed = userRights.CanAdd(syscurrentrepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstBranchDetailView mstBranchDetailView = new MstBranchDetailView(0, CompanyModel.SelectedCompany.Id);
				mstBranchDetailView.Closed += (ss, ee) =>
				{
					GetBranchList(TextBranchFilter, CompanyModel.SelectedCompany.Id);
					BranchModel.SelectedBranch = null;
				};
				mstBranchDetailView.ShowDialog();

				SysAuditTrailModel auditEntity = new SysAuditTrailModel
				{
					UserId = syscurrentrepository.GetCurrentSettings().CurrentUserId,
					Username = syscurrentrepository.GetCurrentSettings().CurrentUserName,
					AuditDateTime = DateTime.Now,
					TableInformation = "MstCompany",
					FormInformation = "MstCompanyListView",
					ActionInformation = "Add Branch",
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
		private void DeleteSelectedBranch(int branchId)
		{
			proceed = userRights.CanDelete(syscurrentrepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				if (YesNoDialog("Delete record?", "Delete"))
				{
					if (BranchModel.SelectedBranch.IsLocked == false)
					{
						branchRepository.DeleteRecord(branchId);
						GetBranchList(TextBranchFilter, CompanyModel.SelectedCompany.Id);

						string oldRecord = auditTrail.GetObjectString(BranchModel.SelectedBranch);
						SysAuditTrailModel auditEntity = new SysAuditTrailModel
						{
							UserId = syscurrentrepository.GetCurrentSettings().CurrentUserId,
							Username = syscurrentrepository.GetCurrentSettings().CurrentUserName,
							AuditDateTime = DateTime.Now,
							TableInformation = "MstBranch",
							FormInformation = "MstCompanyListView",
							ActionInformation = "Delete Branch",
							PreviousRecordInformation = oldRecord,
							NewRecordInformation = "NA",
						};
						auditTrail.AddRecord(auditEntity);

						BranchModel.SelectedBranch = null;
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
		private string textfilter;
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
				CompanyModel.SelectedCompany = null;
				BranchModel.Branches = null;
				GetCompanyList(TextFilter);
			}
		}
		private string textbranchfilter;
		public string TextBranchFilter
		{
			get
			{
				return textbranchfilter;
			}
			set
			{
				textbranchfilter = value;
				OnPropertyChanged("TextBranchFilter");
				GetBranchList(TextBranchFilter, CompanyModel.SelectedCompany.Id);
			}
		}
		public MstCompanyViewModel()
        {
			userRights = new UserRights();
			formId = userRights.GetFormId("MstCompanyListView");
			companyRepository = new MstCompanyRepository();
            branchRepository = new MstBranchRepository();
            syscurrentrepository = new SysCurrentRepository();
            CompanyModel = new MstCompanyModel();
            BranchModel = new MstBranchModel();
			YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo,MessageBoxImage.Question) == MessageBoxResult.Yes;
			GetCompanyList(TextFilter);
			SetCurrent();
			auditTrail = new AuditTrail();
		}
		public void GetCompanyList(string filter)
        {
            CompanyModel.Companies = new ObservableCollection<MstCompanyModel>();
			if(filter != null)
            {
				companyRepository.GetAllFilter(filter).ForEach(data => CompanyModel.Companies.Add(new MstCompanyModel()
				{
					Id = data.Id,
					Company = data.Company,
					Address = data.Address,
					ContactNumber = data.ContactNumber,
					TaxNumber = data.TaxNumber,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
					CreatedDateTime = data.CreatedDateTime,
					UpdatedById = data.UpdatedById,
					UpdatedDateTime = data.UpdatedDateTime
				}));
			}
            else
            {
				companyRepository.GetAll().ForEach(data => CompanyModel.Companies.Add(new MstCompanyModel()
				{
					Id = data.Id,
					Company = data.Company,
					Address = data.Address,
					ContactNumber = data.ContactNumber,
					TaxNumber = data.TaxNumber,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
					CreatedDateTime = data.CreatedDateTime,
					UpdatedById = data.UpdatedById,
					UpdatedDateTime = data.UpdatedDateTime
				}));
			}
		}
        public void GetSelectedCompany(int id)
		{
			var selected = companyRepository.Get(id);
			CompanyModel.SelectedCompany = new MstCompanyModel();
			CompanyModel.SelectedCompany.Id = selected.Id;
			CompanyModel.SelectedCompany.Company = selected.Company;
			CompanyModel.SelectedCompany.Address = selected.Address;
			CompanyModel.SelectedCompany.ContactNumber = selected.ContactNumber;
			CompanyModel.SelectedCompany.TaxNumber = selected.TaxNumber;
			CompanyModel.SelectedCompany.IsLocked = selected.IsLocked;
			CompanyModel.SelectedCompany.CreatedById = selected.CreatedById;
			CompanyModel.SelectedCompany.CreatedByUsername = selected.CreatedByUsername;
			CompanyModel.SelectedCompany.CreatedDateTime = selected.CreatedDateTime;
			CompanyModel.SelectedCompany.UpdatedById = selected.UpdatedById;
			CompanyModel.SelectedCompany.UpdatedByUsername = selected.UpdatedByUsername;
			CompanyModel.SelectedCompany.UpdatedDateTime = selected.UpdatedDateTime;

			GetBranchList(TextBranchFilter, id);
		}
		public void GetSelectedBranch(int id)
		{
			var selected = branchRepository.Get(id);
			BranchModel.SelectedBranch = new MstBranchModel();
			BranchModel.SelectedBranch.Id = selected.Id;
			BranchModel.SelectedBranch.CompanyId = selected.CompanyId;
			BranchModel.SelectedBranch.BranchCode = selected.BranchCode;
			BranchModel.SelectedBranch.Branch = selected.Branch;
			BranchModel.SelectedBranch.Address = selected.Address;
			BranchModel.SelectedBranch.ContactNumber = selected.ContactNumber;
			BranchModel.SelectedBranch.IsLocked = selected.IsLocked;
			BranchModel.SelectedBranch.CreatedById = selected.CreatedById;
			BranchModel.SelectedBranch.CreatedByUsername = selected.CreatedByUsername;
			BranchModel.SelectedBranch.CreatedDateTime = selected.CreatedDateTime;
			BranchModel.SelectedBranch.UpdatedById = selected.UpdatedById;
			BranchModel.SelectedBranch.UpdatedByUsername = selected.UpdatedByUsername;
			BranchModel.SelectedBranch.UpdatedDateTime = selected.UpdatedDateTime;
		}
		public void GetBranchList(string filter, int companyId)
		{
			BranchModel.Branches = new ObservableCollection<MstBranchModel>();
			if (filter != null)
			{
				branchRepository.GetAllFilter(filter, companyId).ForEach(data => BranchModel.Branches.Add(new MstBranchModel()
				{
					Id = data.Id,
					CompanyId = data.CompanyId,
					BranchCode = data.BranchCode,
					Branch = data.Branch,
					Address = data.Address,
					ContactNumber = data.ContactNumber,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
					CreatedDateTime = data.CreatedDateTime,
					UpdatedById = data.UpdatedById,
					UpdatedDateTime = data.UpdatedDateTime
				}));
			}
			else
			{
				branchRepository.GetAll(companyId).ForEach(data => BranchModel.Branches.Add(new MstBranchModel()
				{
					Id = data.Id,
					CompanyId = data.CompanyId,
					BranchCode = data.BranchCode,
					Branch = data.Branch,
					Address = data.Address,
					ContactNumber = data.ContactNumber,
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
			CurrentUser = syscurrentrepository.GetCurrentSettings().CurrentUserName;
			CurrentBranch = syscurrentrepository.GetCurrentSettings().CurrentBranchName;
		}
	}
}
