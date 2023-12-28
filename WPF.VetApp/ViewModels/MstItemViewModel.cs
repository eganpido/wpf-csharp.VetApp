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
    public class MstItemViewModel: ViewModelBase
    {
		public int formId;
		public bool proceed;
		public UserRights userRights;
		private MstItemRepository itemRepository;
        private MstArticleInventoryRepository articleInventoryRepository;
        private SysCurrentRepository sysCurrentRepository;
        private string currentUser;
        private string currentBranch;
		private string textfilter;
		private string onhandQty;
		private ICommand selectionChangedCommand;
        private ICommand editCommand;
        private ICommand addCommand;
        private ICommand deleteCommand;
		AuditTrail auditTrail;
		public MstArticleModel ArticleModel { get; set; }
		public MstItemViewModel()
		{
			userRights = new UserRights();
			formId = userRights.GetFormId("MstItemListView");
			itemRepository = new MstItemRepository();
			articleInventoryRepository = new MstArticleInventoryRepository();
			sysCurrentRepository = new SysCurrentRepository();
			ArticleModel = new MstArticleModel();
			YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
			GetItemList(TextFilter);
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
				GetItemList(TextFilter);
			}
		}
		public string OnhandQty
		{
			get
			{
				return onhandQty;
			}
			set
			{
				onhandQty = value;
				OnPropertyChanged("OnhandQty");
			}
		}
		public ICommand SelectionChangedCommand
		{
			get
			{
				if (selectionChangedCommand == null)
					selectionChangedCommand = new RelayCommand(param => GetSelectedArticle((int)param), null);

				return selectionChangedCommand;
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
		public void GetItemList(string filter)
		{
			ArticleModel.ArticleRecords = new ObservableCollection<MstArticleModel>();
			if (filter != null)
			{
				itemRepository.GetAllFilter(filter).ForEach(data => ArticleModel.ArticleRecords.Add(new MstArticleModel()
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
				itemRepository.GetAll().ForEach(data => ArticleModel.ArticleRecords.Add(new MstArticleModel()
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
		public void SetCurrent()
		{
			CurrentUser = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
			CurrentBranch = sysCurrentRepository.GetCurrentSettings().CurrentBranchName;
		}
		public void GetSelectedArticle(int id)
		{
			var selected = itemRepository.Get(id);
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

			int branchId = sysCurrentRepository.GetCurrentSettings().CurrentBranchId;
			OnhandQty = string.Format("{0:#,0.00}", articleInventoryRepository.GetOnhandQty(branchId, ArticleModel.SelectedArticle.Id));
		}
		private void ViewSelectedArticle(int id)
		{
			proceed = userRights.CanEdit(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstItemDetailView mstItemDetailView = new MstItemDetailView(id);
				mstItemDetailView.Closed += (ss, ee) =>
				{
					GetItemList(TextFilter);
					ArticleModel.SelectedArticle = null;
				};
				mstItemDetailView.ShowDialog();
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void DeleteSelectedArticle(int id)
		{
			proceed = userRights.CanDelete(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				if (YesNoDialog("Delete record?", "Delete"))
				{
					if (ArticleModel.SelectedArticle.IsLocked == false)
					{
						itemRepository.DeleteRecord(id);
						GetItemList(TextFilter);

						string oldRecord = auditTrail.GetObjectString(ArticleModel.SelectedArticle);
						SysAuditTrailModel auditEntity = new SysAuditTrailModel
						{
							UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
							Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
							AuditDateTime = DateTime.Now,
							TableInformation = "MstArticle",
							FormInformation = "MstItemListView",
							ActionInformation = "Delete Item",
							PreviousRecordInformation = oldRecord,
							NewRecordInformation = "NA",
						};
						auditTrail.AddRecord(auditEntity);

						ArticleModel.SelectedArticle = null;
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
		private void ViewAddArticle()
		{
			proceed = userRights.CanAdd(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstItemDetailView mstItemDetailView = new MstItemDetailView(0);
				mstItemDetailView.Closed += (ss, ee) =>
				{
					GetItemList(TextFilter);
					ArticleModel.SelectedArticle = null;
				};
				mstItemDetailView.ShowDialog();

				SysAuditTrailModel auditEntity = new SysAuditTrailModel
				{
					UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
					AuditDateTime = DateTime.Now,
					TableInformation = "MstArticle",
					FormInformation = "MstItemListView",
					ActionInformation = "Add Item",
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
