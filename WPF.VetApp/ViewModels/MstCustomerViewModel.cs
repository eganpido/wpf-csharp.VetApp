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
    public class MstCustomerViewModel : ViewModelBase
    {
		public int formId;
		public bool proceed;
		public UserRights userRights;
		private ICommand _selectionChangedCommand;
		private ICommand petselectionChangedCommand;
		private ICommand editCommand;
		private ICommand addCommand;
		private ICommand deleteCommand;
		private ICommand editPetCommand;
		private ICommand addPetCommand;
		private ICommand addVetRecordCommand;
		private ICommand deletePetCommand;
		private MstCustomerRepository _repository;
		private MstCustomerPetRepository petrepository;
		private SysCurrentRepository syscurrentrepository;
		AuditTrail auditTrail;
		private string currentUser;
		private string currentBranch;
		public MstArticleModel ArticleModel { get; set; }
        public MstArticlePetModel ArticlePetModel { get; set; }
		private string textfilter;
		public MstCustomerViewModel(MstCustomerListView mstCustomerListView)
		{
			userRights = new UserRights();
			formId = userRights.GetFormId("MstCustomerListView");
			_repository = new MstCustomerRepository();
			petrepository = new MstCustomerPetRepository();
			syscurrentrepository = new SysCurrentRepository();
			auditTrail = new AuditTrail();
			ArticleModel = new MstArticleModel();
			ArticlePetModel = new MstArticlePetModel();
			YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
			GetCustomerList(TextFilter);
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
				GetCustomerList(TextFilter);
			}
		}
		public ICommand SelectionChangedCommand
		{
			get
			{
				if (_selectionChangedCommand == null)
					_selectionChangedCommand = new RelayCommand(param => GetSelectedArticle((int)param), null);

				return _selectionChangedCommand;
			}
		}
		public ICommand PetSelectionChangedCommand
		{
			get
			{
				if (petselectionChangedCommand == null)
					petselectionChangedCommand = new RelayCommand(param => GetSelectedPetArticle((int)param), null);

				return petselectionChangedCommand;
			}
		}
		public ICommand EditCommand
		{
			get
			{
				if (editCommand == null)
					editCommand = new RelayCommand(param => ViewSelectedArticle((int)param), null);

				return editCommand;
			}
		}
		public ICommand DeleteCommand
		{
			get
			{
				if (deleteCommand == null)
					deleteCommand = new RelayCommand(param => DeleteSelectedArticle((int)param), null);

				return deleteCommand;
			}
		}
        public ICommand AddCommand
		{
			get
			{
				if (addCommand == null)
					addCommand = new RelayCommand(param => ViewAddArticle(), null);

				return addCommand;
			}
		}
		public ICommand EditPetCommand
		{
			get
			{
				if (editPetCommand == null)
					editPetCommand = new RelayCommand(param => ViewSelectedPetArticle((int)param), null);

				return editPetCommand;
			}
		}
		public ICommand DeletePetCommand
		{
			get
			{
				if (deletePetCommand == null)
					deletePetCommand = new RelayCommand(param => DeleteSelectedPetArticle((int)param), null);

				return deletePetCommand;
			}
		}
		public ICommand AddPetCommand
		{
			get
			{
				if (addPetCommand == null)
					addPetCommand = new RelayCommand(param => ViewAddPetArticle(), null);

				return addPetCommand;
			}
		}
		public ICommand AddVetRecordCommand
		{
			get
			{
				if (addVetRecordCommand == null)
					addVetRecordCommand = new RelayCommand(param => ViewAddVetRecordArticle(), null);

				return addVetRecordCommand;
			}
		}
		private void ViewSelectedArticle(int id)
		{
			proceed = userRights.CanEdit(syscurrentrepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
				MstCustomerDetailView mstCustomerDetailView = new MstCustomerDetailView(id);
				mstCustomerDetailView.Closed += (ss, ee) =>
				{
					GetCustomerList(TextFilter);
					ArticleModel.SelectedArticle = null;
					ArticlePetModel.ArticlePetRecords = null;
				};
				mstCustomerDetailView.ShowDialog();
			}
            else
            {
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void ViewAddArticle()
		{
			proceed = userRights.CanAdd(syscurrentrepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
				MstCustomerDetailView mstCustomerDetailView = new MstCustomerDetailView(0);
				mstCustomerDetailView.Closed += (ss, ee) =>
				{
					GetCustomerList(TextFilter);
					ArticleModel.SelectedArticle = null;
					ArticlePetModel.ArticlePetRecords = null;
				};
				mstCustomerDetailView.ShowDialog();

				SysAuditTrailModel auditEntity = new SysAuditTrailModel
				{
					UserId = syscurrentrepository.GetCurrentSettings().CurrentUserId,
					Username = syscurrentrepository.GetCurrentSettings().CurrentUserName,
					AuditDateTime = DateTime.Now,
					TableInformation = "MstArticle - Customer",
					FormInformation = "MstCustomerListView",
					ActionInformation = "Add Customer",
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
		private void DeleteSelectedArticle(int id)
		{
			proceed = userRights.CanDelete(syscurrentrepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
				if (YesNoDialog("Delete record?", "Delete"))
				{
					if (ArticleModel.SelectedArticle.IsLocked == false)
					{
						_repository.DeleteRecord(id);
						GetCustomerList(TextFilter);

						string oldRecord = auditTrail.GetObjectString(ArticleModel.SelectedArticle);
						SysAuditTrailModel auditEntity = new SysAuditTrailModel
						{
							UserId = syscurrentrepository.GetCurrentSettings().CurrentUserId,
							Username = syscurrentrepository.GetCurrentSettings().CurrentUserName,
							AuditDateTime = DateTime.Now,
							TableInformation = "MstArticle - Customer",
							FormInformation = "MstCustomerListView",
							ActionInformation = "Delete Customer",
							PreviousRecordInformation = oldRecord,
							NewRecordInformation = "NA",
                        };
						auditTrail.AddRecord(auditEntity);

						ArticleModel.SelectedArticle = null;
						ArticlePetModel.ArticlePetRecords = null;
					}
					else
					{
						MessageBox.Show("Cannot proceed! Please unlock first before deleting.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
					}
				}
			}
            else
            {
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void ViewSelectedPetArticle(int petId)
		{
			proceed = userRights.CanEdit(syscurrentrepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
				MstCustomerPetDetailView mstCustomerPetDetailView = new MstCustomerPetDetailView(petId, ArticleModel.SelectedArticle.Id);
				mstCustomerPetDetailView.Closed += (ss, ee) =>
				{
					GetPetList(ArticleModel.SelectedArticle.Id);
					ArticlePetModel.SelectedArticlePet = null;
				};
				mstCustomerPetDetailView.ShowDialog();
			}
            else
            {
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void ViewAddPetArticle()
		{
			proceed = userRights.CanAdd(syscurrentrepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
				MstCustomerPetDetailView mstCustomerPetDetailView = new MstCustomerPetDetailView(0, ArticleModel.SelectedArticle.Id);
				mstCustomerPetDetailView.Closed += (ss, ee) =>
				{
					GetPetList(ArticleModel.SelectedArticle.Id);
					ArticlePetModel.SelectedArticlePet = null;
				};
				mstCustomerPetDetailView.ShowDialog();

				SysAuditTrailModel auditEntity = new SysAuditTrailModel
				{
					UserId = syscurrentrepository.GetCurrentSettings().CurrentUserId,
					Username = syscurrentrepository.GetCurrentSettings().CurrentUserName,
					AuditDateTime = DateTime.Now,
					TableInformation = "MstArticlePet",
					FormInformation = "MstCustomerListView",
					ActionInformation = "Add Pet",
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
		private void ViewAddVetRecordArticle()
		{
			int vetFormId = userRights.GetFormId("MstCustomerPetVetRecordListView");
			proceed = userRights.CanView(syscurrentrepository.GetCurrentSettings().CurrentUserId, vetFormId);
            if (proceed)
            {
				MstCustomerPetVetRecordListView mstCustomerPetVetRecordListView = new MstCustomerPetVetRecordListView(ArticleModel.SelectedArticle.Id, ArticlePetModel.SelectedArticlePet.Id);
				mstCustomerPetVetRecordListView.ShowDialog();
			}
            else
            {
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void DeleteSelectedPetArticle(int petId)
		{
			proceed = userRights.CanDelete(syscurrentrepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
				if (YesNoDialog("Delete record?", "Delete"))
				{
					if (ArticlePetModel.SelectedArticlePet.IsLocked == false)
					{
						petrepository.DeleteRecord(petId);
						GetPetList(ArticleModel.SelectedArticle.Id);

						string oldRecord = auditTrail.GetObjectString(ArticlePetModel.SelectedArticlePet);
						SysAuditTrailModel auditEntity = new SysAuditTrailModel
						{
							UserId = syscurrentrepository.GetCurrentSettings().CurrentUserId,
							Username = syscurrentrepository.GetCurrentSettings().CurrentUserName,
							AuditDateTime = DateTime.Now,
							TableInformation = "MstArticlePet",
							FormInformation = "MstCustomerListView",
							ActionInformation = "Delete Pet",
							PreviousRecordInformation = oldRecord,
							NewRecordInformation = "NA",
						};
						auditTrail.AddRecord(auditEntity);

						ArticlePetModel.SelectedArticlePet = null;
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
		public void GetCustomerList(string filter)
        {
            ArticleModel.ArticleRecords = new ObservableCollection<MstArticleModel>();
			if(filter != null)
            {
				_repository.GetAllFilter(filter).ForEach(data => ArticleModel.ArticleRecords.Add(new MstArticleModel()
				{
					Id = data.Id,
					ArticleCode = data.ArticleCode,
					ManualArticleCode = data.ManualArticleCode,
					Article = data.Article,
					Category = data.Category,
					ArticleTypeId = data.ArticleTypeId,
					ArticleGroupId = data.ArticleGroupId,
					AccountId = data.AccountId,
					SalesAccountId = data.SalesAccountId,
					CostAccountId = data.CostAccountId,
					AssetAccountId = data.AssetAccountId,
					ExpenseAccountId = data.ExpenseAccountId,
					UnitId = data.UnitId,
					OutputTaxId = data.OutputTaxId,
					InputTaxId = data.InputTaxId,
					WTaxTypeId = data.WTaxTypeId,
					Price = data.Price,
					Cost = data.Cost,
					IsInventory = data.IsInventory,
					Particulars = data.Particulars,
					Address = data.Address,
					TermId = data.TermId,
					ContactNumber = data.ContactNumber,
					ContactPerson = data.ContactPerson,
					TaxNumber = data.TaxNumber,
					CreditLimit = data.CreditLimit,
					DateAcquired = data.DateAcquired,
					UsefulLife = data.UsefulLife,
					SalvageValue = data.SalvageValue,
					ManualArticleOldCode = data.ManualArticleOldCode,
					ArticleImage = data.ArticleImage,
					OldArticleImage = data.OldArticleImage,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
					CreatedDateTime = data.CreatedDateTime,
					UpdatedById = data.UpdatedById,
					UpdatedDateTime = data.UpdatedDateTime
				}));
			}
            else
            {
				_repository.GetAll().ForEach(data => ArticleModel.ArticleRecords.Add(new MstArticleModel()
				{
					Id = data.Id,
					ArticleCode = data.ArticleCode,
					ManualArticleCode = data.ManualArticleCode,
					Article = data.Article,
					Category = data.Category,
					ArticleTypeId = data.ArticleTypeId,
					ArticleGroupId = data.ArticleGroupId,
					AccountId = data.AccountId,
					SalesAccountId = data.SalesAccountId,
					CostAccountId = data.CostAccountId,
					AssetAccountId = data.AssetAccountId,
					ExpenseAccountId = data.ExpenseAccountId,
					UnitId = data.UnitId,
					OutputTaxId = data.OutputTaxId,
					InputTaxId = data.InputTaxId,
					WTaxTypeId = data.WTaxTypeId,
					Price = data.Price,
					Cost = data.Cost,
					IsInventory = data.IsInventory,
					Particulars = data.Particulars,
					Address = data.Address,
					TermId = data.TermId,
					ContactNumber = data.ContactNumber,
					ContactPerson = data.ContactPerson,
					TaxNumber = data.TaxNumber,
					CreditLimit = data.CreditLimit,
					DateAcquired = data.DateAcquired,
					UsefulLife = data.UsefulLife,
					SalvageValue = data.SalvageValue,
					ManualArticleOldCode = data.ManualArticleOldCode,
					ArticleImage = data.ArticleImage,
					OldArticleImage = data.OldArticleImage,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
					CreatedDateTime = data.CreatedDateTime,
					UpdatedById = data.UpdatedById,
					UpdatedDateTime = data.UpdatedDateTime
				}));
			}
		}
        public void GetSelectedArticle(int id)
		{
			var selected = _repository.Get(id);
			ArticleModel.SelectedArticle = new MstArticleModel();
			ArticleModel.SelectedArticle.Id = selected.Id;
			ArticleModel.SelectedArticle.ArticleCode = selected.ArticleCode;
			ArticleModel.SelectedArticle.ManualArticleCode = selected.ManualArticleCode;
			ArticleModel.SelectedArticle.Article = selected.Article;
			ArticleModel.SelectedArticle.Category = selected.Category;
			ArticleModel.SelectedArticle.ArticleTypeId = selected.ArticleTypeId;
			ArticleModel.SelectedArticle.ArticleGroupId = selected.ArticleGroupId;
			ArticleModel.SelectedArticle.ArticleGroup = selected.ArticleGroup;
			ArticleModel.SelectedArticle.AccountId = selected.AccountId;
			ArticleModel.SelectedArticle.Account = selected.Account;
			ArticleModel.SelectedArticle.SalesAccountId = selected.SalesAccountId;
			ArticleModel.SelectedArticle.SalesAccount = selected.SalesAccount;
			ArticleModel.SelectedArticle.CostAccountId = selected.CostAccountId;
			ArticleModel.SelectedArticle.CostAccount = selected.CostAccount;
			ArticleModel.SelectedArticle.AssetAccountId = selected.AssetAccountId;
			ArticleModel.SelectedArticle.AssetAccount = selected.AssetAccount;
			ArticleModel.SelectedArticle.ExpenseAccountId = selected.ExpenseAccountId;
			ArticleModel.SelectedArticle.ExpenseAccount = selected.ExpenseAccount;
			ArticleModel.SelectedArticle.UnitId = selected.UnitId;
			ArticleModel.SelectedArticle.Unit = selected.Unit;
			ArticleModel.SelectedArticle.OutputTaxId = selected.OutputTaxId;
			ArticleModel.SelectedArticle.OutputTax = selected.OutputTax;
			ArticleModel.SelectedArticle.InputTaxId = selected.InputTaxId;
			ArticleModel.SelectedArticle.InputTax = selected.InputTax;
			ArticleModel.SelectedArticle.WTaxTypeId = selected.WTaxTypeId;
			ArticleModel.SelectedArticle.WTaxType = selected.WTaxType;
			ArticleModel.SelectedArticle.Price = selected.Price;
			ArticleModel.SelectedArticle.Cost = selected.Cost;
			ArticleModel.SelectedArticle.IsInventory = selected.IsInventory;
			ArticleModel.SelectedArticle.Particulars = selected.Particulars;
			ArticleModel.SelectedArticle.Address = selected.Address;
			ArticleModel.SelectedArticle.TermId = selected.TermId;
			ArticleModel.SelectedArticle.Term = selected.Term;
			ArticleModel.SelectedArticle.ContactNumber = selected.ContactNumber;
			ArticleModel.SelectedArticle.ContactPerson = selected.ContactPerson;
			ArticleModel.SelectedArticle.TaxNumber = selected.TaxNumber;
			ArticleModel.SelectedArticle.CreditLimit = selected.CreditLimit;
			ArticleModel.SelectedArticle.DateAcquired = selected.DateAcquired;
			ArticleModel.SelectedArticle.UsefulLife = selected.UsefulLife;
			ArticleModel.SelectedArticle.SalvageValue = selected.SalvageValue;
			ArticleModel.SelectedArticle.ManualArticleOldCode = selected.ManualArticleOldCode;
			ArticleModel.SelectedArticle.ArticleImage = selected.ArticleImage;
			ArticleModel.SelectedArticle.OldArticleImage = selected.OldArticleImage;
			ArticleModel.SelectedArticle.IsLocked = selected.IsLocked;
			ArticleModel.SelectedArticle.CreatedById = selected.CreatedById;
			ArticleModel.SelectedArticle.CreatedByUsername = selected.CreatedByUsername;
			ArticleModel.SelectedArticle.CreatedDateTime = selected.CreatedDateTime;
			ArticleModel.SelectedArticle.UpdatedById = selected.UpdatedById;
			ArticleModel.SelectedArticle.UpdatedByUsername = selected.UpdatedByUsername;
			ArticleModel.SelectedArticle.UpdatedDateTime = selected.UpdatedDateTime;

			ArticlePetModel.SelectedArticlePet = null;
			GetPetList(id);
		}
		public void GetSelectedPetArticle(int id)
		{
			var selected = petrepository.Get(id);
			ArticlePetModel.SelectedArticlePet = new MstArticlePetModel();
			ArticlePetModel.SelectedArticlePet.Id = selected.Id;
			ArticlePetModel.SelectedArticlePet.CustomerId = selected.CustomerId;
			ArticlePetModel.SelectedArticlePet.PetName = selected.PetName;
			ArticlePetModel.SelectedArticlePet.Species = selected.Species;
			ArticlePetModel.SelectedArticlePet.Breed = selected.Breed;
			ArticlePetModel.SelectedArticlePet.DateOfBirth = selected.DateOfBirth;
			ArticlePetModel.SelectedArticlePet.Gender = selected.Gender;
			ArticlePetModel.SelectedArticlePet.IsLocked = selected.IsLocked;
			ArticlePetModel.SelectedArticlePet.CreatedById = selected.CreatedById;
			ArticlePetModel.SelectedArticlePet.CreatedByUsername = selected.CreatedByUsername;
			ArticlePetModel.SelectedArticlePet.CreatedDateTime = selected.CreatedDateTime;
			ArticlePetModel.SelectedArticlePet.UpdatedById = selected.UpdatedById;
			ArticlePetModel.SelectedArticlePet.UpdatedByUsername = selected.UpdatedByUsername;
			ArticlePetModel.SelectedArticlePet.UpdatedDateTime = selected.UpdatedDateTime;
		}
		public void GetPetList(int customerId)
		{
			ArticlePetModel.ArticlePetRecords = new ObservableCollection<MstArticlePetModel>();
			petrepository.GetAll(customerId).ForEach(data => ArticlePetModel.ArticlePetRecords.Add(new MstArticlePetModel()
			{
				Id = data.Id,
				CustomerId = data.CustomerId,
				PetName = data.PetName,
				Species = data.Species,
				Breed = data.Breed,
				DateOfBirth  = data.DateOfBirth != null ? Convert.ToDateTime(data.DateOfBirth).ToShortDateString() : "",
				Gender = data.Gender,
				IsLocked = data.IsLocked,
				CreatedById = data.CreatedById,
				CreatedDateTime = data.CreatedDateTime,
				UpdatedById = data.UpdatedById,
				UpdatedDateTime = data.UpdatedDateTime
			}));
		}
		public void SetCurrent()
        {
			CurrentUser = syscurrentrepository.GetCurrentSettings().CurrentUserName;
			CurrentBranch = syscurrentrepository.GetCurrentSettings().CurrentBranchName;
		}
	}
}
