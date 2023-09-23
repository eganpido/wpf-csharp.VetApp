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
using WPF.VetApp.DataAccess;
using WPF.VetApp.Models;
using WPF.VetApp.Views;

namespace WPF.VetApp.ViewModels
{
    public class MstCustomerViewModel : ViewModelBase
    {
		private ICommand _selectionChangedCommand;
		private ICommand editCommand;
		private ICommand addCommand;
		private ICommand deleteCommand;
		private ICommand editPetCommand;
		private ICommand addPetCommand;
		private ICommand deletePetCommand;
		private MstCustomerRepository _repository;
		private MstCustomerPetRepository petrepository;
        public MstArticleModel ArticleModel { get; set; }
        public MstArticlePetModel ArticlePetModel { get; set; }
		public ICommand SelectionChangedCommand
		{
			get
			{
				if (_selectionChangedCommand == null)
					_selectionChangedCommand = new RelayCommand(param => GetSelectedArticle((int)param), null);

				return _selectionChangedCommand;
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
		private void ViewSelectedArticle(int id)
		{
			MstCustomerDetailView mstCustomerDetailView = new MstCustomerDetailView(id);
			mstCustomerDetailView.Closed += (ss, ee) =>
            {
                GetCustomerList(TextFilter);
				ArticleModel.SelectedArticle = null;
				ArticlePetModel.ArticlePetRecords = null;
			};
            mstCustomerDetailView.Show();
		}
		private void ViewAddArticle()
		{
			MstCustomerDetailView mstCustomerDetailView = new MstCustomerDetailView(0);
			mstCustomerDetailView.Closed += (ss, ee) =>
			{
				GetCustomerList(TextFilter);
				ArticleModel.SelectedArticle = null;
				ArticlePetModel.ArticlePetRecords = null;
			};
			mstCustomerDetailView.Show();
		}
		private void DeleteSelectedArticle(int id)
		{
			if(YesNoDialog("Delete record?", "Delete"))
            {
				_repository.DeleteRecord(id);
				GetCustomerList(TextFilter);
				ArticleModel.SelectedArticle = null;
				ArticlePetModel.ArticlePetRecords = null;
			}
		}
		private void ViewSelectedPetArticle(int petId)
		{
			MstCustomerPetDetailView mstCustomerPetDetailView = new MstCustomerPetDetailView(petId);
			mstCustomerPetDetailView.Closed += (ss, ee) =>
			{
				GetPetList(ArticleModel.SelectedArticle.Id);
			};
			mstCustomerPetDetailView.Show();
		}
		private void ViewAddPetArticle()
		{
			MstCustomerPetDetailView mstCustomerPetDetailView = new MstCustomerPetDetailView(0);
			mstCustomerPetDetailView.Closed += (ss, ee) =>
			{
				GetPetList(ArticleModel.SelectedArticle.Id);
			};
			mstCustomerPetDetailView.Show();
		}
		private void DeleteSelectedPetArticle(int petId)
		{
			if (YesNoDialog("Delete record?", "Delete"))
			{
				petrepository.DeleteRecord(petId);
				GetPetList(ArticleModel.SelectedArticle.Id);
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
				GetCustomerList(TextFilter);
			}
		}
		public MstCustomerViewModel()
        {
            _repository = new MstCustomerRepository();
            petrepository = new MstCustomerPetRepository();
            ArticleModel = new MstArticleModel();
            ArticlePetModel = new MstArticlePetModel();
			YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo,MessageBoxImage.Question) == MessageBoxResult.Yes;
			GetCustomerList(TextFilter);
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
   //     private bool Filter(object customerName)
   //     {
   //         if (!string.IsNullOrEmpty(TextFilter))
   //         {
			//	var customer = customerName as MstArticleModel;
			//	return customer != null && (customer.Article.ToLower().Contains(TextFilter) || customer.ManualArticleCode.ToLower().Contains(TextFilter));
			//}
			//return true;
   //     }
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

			GetPetList(id);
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
				DateOfBirth  = data.DateOfBirth,
				Gender = data.Gender,
				IsLocked = data.IsLocked,
				CreatedById = data.CreatedById,
				CreatedDateTime = data.CreatedDateTime,
				UpdatedById = data.UpdatedById,
				UpdatedDateTime = data.UpdatedDateTime
			}));
		}
	}
}
