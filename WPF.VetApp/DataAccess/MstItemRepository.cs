using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class MstItemRepository
    {
        private vetappdbDataContext db = null;
        public MstItemRepository()
        {
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public MstArticleModel Get(int id)
		{
			var record = from d in db.MstArticles
						 where d.Id == id
						 select new MstArticleModel
						 {
							 Id = d.Id,
							 ArticleCode = d.ArticleCode,
							 ManualArticleCode = d.ManualArticleCode,
							 Article = d.Article,
							 Category = d.Category,
							 ArticleTypeId = d.ArticleTypeId,
							 ArticleGroupId = d.ArticleGroupId,
							 ArticleGroup = d.MstArticleGroup.ArticleGroup,
							 AccountId = d.AccountId,
							 Account = d.MstAccount.Account,
							 SalesAccountId = d.SalesAccountId,
							 SalesAccount = d.MstAccount1.Account,
							 CostAccountId = d.CostAccountId,
							 CostAccount = d.MstAccount2.Account,
							 AssetAccountId = d.AssetAccountId,
							 AssetAccount = d.MstAccount3.Account,
							 ExpenseAccountId = d.ExpenseAccountId,
							 ExpenseAccount = d.MstAccount4.Account,
							 UnitId = d.UnitId,
							 Unit = d.MstUnit.Unit,
							 OutputTaxId = d.OutputTaxId,
							 OutputTax = d.MstTaxType.TaxType,
							 InputTaxId = d.InputTaxId,
							 InputTax = d.MstTaxType1.TaxType,
							 WTaxTypeId = d.WTaxTypeId,
							 WTaxType = d.MstTaxType2.TaxType,
							 Price = string.Format("{0:0.00}", d.Price),
							 Cost = string.Format("{0:0.00}", d.Cost),
							 IsInventory = d.IsInventory,
							 Particulars = d.Particulars,
							 Address = d.Address,
							 TermId = d.TermId,
							 Term = d.MstTerm.Term,
							 ContactNumber = d.ContactNumber,
							 ContactPerson = d.ContactPerson,
							 TaxNumber = d.TaxNumber,
							 CreditLimit = d.CreditLimit,
							 DateAcquired = d.DateAcquired,
							 UsefulLife = d.UsefulLife,
							 SalvageValue = d.SalvageValue,
							 ManualArticleOldCode = d.ManualArticleOldCode,
							 ArticleImage = d.ArticleImage,
							 OldArticleImage = d.OldArticleImage,
							 IsLocked = d.IsLocked,
							 CreatedById = d.CreatedById,
							 CreatedByUsername = d.MstUser.UserName,
							 CreatedDateTime = d.CreatedDateTime,
							 UpdatedById = d.UpdatedById,
							 UpdatedByUsername = d.MstUser1.UserName,
							 UpdatedDateTime = d.UpdatedDateTime,
						 };
			return record.Single();
		}
		public List<MstArticleModel> GetAllFilter(string filter)
		{
			var records = from d in db.MstArticles
						  where d.ArticleTypeId == 1
						  select new MstArticleModel
						  {
							  Id = d.Id,
							  ArticleCode = d.ArticleCode,
							  ManualArticleCode = d.ManualArticleCode,
							  Article = d.Article,
							  Category = d.Category,
							  ArticleTypeId = d.ArticleTypeId,
							  ArticleGroupId = d.ArticleGroupId,
							  ArticleGroup = d.MstArticleGroup.ArticleGroup,
							  AccountId = d.AccountId,
							  Account = d.MstAccount.Account,
							  SalesAccountId = d.SalesAccountId,
							  SalesAccount = d.MstAccount1.Account,
							  CostAccountId = d.CostAccountId,
							  CostAccount = d.MstAccount2.Account,
							  AssetAccountId = d.AssetAccountId,
							  AssetAccount = d.MstAccount3.Account,
							  ExpenseAccountId = d.ExpenseAccountId,
							  ExpenseAccount = d.MstAccount4.Account,
							  UnitId = d.UnitId,
							  Unit = d.MstUnit.Unit,
							  OutputTaxId = d.OutputTaxId,
							  OutputTax = d.MstTaxType.TaxType,
							  InputTaxId = d.InputTaxId,
							  InputTax = d.MstTaxType1.TaxType,
							  WTaxTypeId = d.WTaxTypeId,
							  WTaxType = d.MstTaxType2.TaxType,
							  Price = string.Format("{0:0.00}", d.Price),
							  Cost = string.Format("{0:0.00}", d.Cost),
							  IsInventory = d.IsInventory,
							  Particulars = d.Particulars,
							  Address = d.Address,
							  TermId = d.TermId,
							  Term = d.MstTerm.Term,
							  ContactNumber = d.ContactNumber,
							  ContactPerson = d.ContactPerson,
							  TaxNumber = d.TaxNumber,
							  CreditLimit = d.CreditLimit,
							  DateAcquired = d.DateAcquired,
							  UsefulLife = d.UsefulLife,
							  SalvageValue = d.SalvageValue,
							  ManualArticleOldCode = d.ManualArticleOldCode,
							  ArticleImage = d.ArticleImage,
							  OldArticleImage = d.OldArticleImage,
							  IsLocked = d.IsLocked,
							  CreatedById = d.CreatedById,
							  CreatedByUsername = d.MstUser.UserName,
							  CreatedDateTime = d.CreatedDateTime,
							  UpdatedById = d.UpdatedById,
							  UpdatedByUsername = d.MstUser1.UserName,
							  UpdatedDateTime = d.UpdatedDateTime,
						  };

			return records.Where(d => d.Article.ToUpper().Contains(filter.ToUpper()) || d.ManualArticleCode.ToUpper().Contains(filter.ToUpper()) || d.Category.ToUpper().Contains(filter.ToUpper())).ToList();
		}
		public List<MstArticleModel> GetAll()
		{
			var records = from d in db.MstArticles
						  where d.ArticleTypeId == 1
						  select new MstArticleModel
						  {
							  Id = d.Id,
							  ArticleCode = d.ArticleCode,
							  ManualArticleCode = d.ManualArticleCode,
							  Article = d.Article,
							  Category = d.Category,
							  ArticleTypeId = d.ArticleTypeId,
							  ArticleGroupId = d.ArticleGroupId,
							  ArticleGroup = d.MstArticleGroup.ArticleGroup,
							  AccountId = d.AccountId,
							  Account = d.MstAccount.Account,
							  SalesAccountId = d.SalesAccountId,
							  SalesAccount = d.MstAccount1.Account,
							  CostAccountId = d.CostAccountId,
							  CostAccount = d.MstAccount2.Account,
							  AssetAccountId = d.AssetAccountId,
							  AssetAccount = d.MstAccount3.Account,
							  ExpenseAccountId = d.ExpenseAccountId,
							  ExpenseAccount = d.MstAccount4.Account,
							  UnitId = d.UnitId,
							  Unit = d.MstUnit.Unit,
							  OutputTaxId = d.OutputTaxId,
							  OutputTax = d.MstTaxType.TaxType,
							  InputTaxId = d.InputTaxId,
							  InputTax = d.MstTaxType1.TaxType,
							  WTaxTypeId = d.WTaxTypeId,
							  WTaxType = d.MstTaxType2.TaxType,
							  Price = string.Format("{0:0.00}", d.Price),
							  Cost = string.Format("{0:0.00}", d.Cost),
							  IsInventory = d.IsInventory,
							  Particulars = d.Particulars,
							  Address = d.Address,
							  TermId = d.TermId,
							  Term = d.MstTerm.Term,
							  ContactNumber = d.ContactNumber,
							  ContactPerson = d.ContactPerson,
							  TaxNumber = d.TaxNumber,
							  CreditLimit = d.CreditLimit,
							  DateAcquired = d.DateAcquired,
							  UsefulLife = d.UsefulLife,
							  SalvageValue = d.SalvageValue,
							  ManualArticleOldCode = d.ManualArticleOldCode,
							  ArticleImage = d.ArticleImage,
							  OldArticleImage = d.OldArticleImage,
							  IsLocked = d.IsLocked,
							  CreatedById = d.CreatedById,
							  CreatedByUsername = d.MstUser.UserName,
							  CreatedDateTime = d.CreatedDateTime,
							  UpdatedById = d.UpdatedById,
							  UpdatedByUsername = d.MstUser1.UserName,
							  UpdatedDateTime = d.UpdatedDateTime,
						  };

			return records.ToList();
		}
		public List<MstArticleModel> GetAllLocked()
		{
			var records = from d in db.MstArticles
						  where d.ArticleTypeId == 1
						  && d.IsLocked == true
						  select new MstArticleModel
						  {
							  Id = d.Id,
							  ArticleCode = d.ArticleCode,
							  ManualArticleCode = d.ManualArticleCode,
							  Article = d.Article,
							  Category = d.Category,
							  ArticleTypeId = d.ArticleTypeId,
							  ArticleGroupId = d.ArticleGroupId,
							  ArticleGroup = d.MstArticleGroup.ArticleGroup,
							  AccountId = d.AccountId,
							  Account = d.MstAccount.Account,
							  SalesAccountId = d.SalesAccountId,
							  SalesAccount = d.MstAccount1.Account,
							  CostAccountId = d.CostAccountId,
							  CostAccount = d.MstAccount2.Account,
							  AssetAccountId = d.AssetAccountId,
							  AssetAccount = d.MstAccount3.Account,
							  ExpenseAccountId = d.ExpenseAccountId,
							  ExpenseAccount = d.MstAccount4.Account,
							  UnitId = d.UnitId,
							  Unit = d.MstUnit.Unit,
							  OutputTaxId = d.OutputTaxId,
							  OutputTax = d.MstTaxType.TaxType,
							  InputTaxId = d.InputTaxId,
							  InputTax = d.MstTaxType1.TaxType,
							  WTaxTypeId = d.WTaxTypeId,
							  WTaxType = d.MstTaxType2.TaxType,
							  Price = string.Format("{0:0.00}", d.Price),
							  Cost = string.Format("{0:0.00}", d.Cost),
							  IsInventory = d.IsInventory,
							  Particulars = d.Particulars,
							  Address = d.Address,
							  TermId = d.TermId,
							  Term = d.MstTerm.Term,
							  ContactNumber = d.ContactNumber,
							  ContactPerson = d.ContactPerson,
							  TaxNumber = d.TaxNumber,
							  CreditLimit = d.CreditLimit,
							  DateAcquired = d.DateAcquired,
							  UsefulLife = d.UsefulLife,
							  SalvageValue = d.SalvageValue,
							  ManualArticleOldCode = d.ManualArticleOldCode,
							  ArticleImage = d.ArticleImage,
							  OldArticleImage = d.OldArticleImage,
							  IsLocked = d.IsLocked,
							  CreatedById = d.CreatedById,
							  CreatedByUsername = d.MstUser.UserName,
							  CreatedDateTime = d.CreatedDateTime,
							  UpdatedById = d.UpdatedById,
							  UpdatedByUsername = d.MstUser1.UserName,
							  UpdatedDateTime = d.UpdatedDateTime,
						  };

			return records.ToList();
		}
			public List<MstArticleCategoryModel> GetCategories()
        {
			var record = from d in db.MstArticles
						 where d.IsLocked == true
						 && d.ArticleTypeId == 1
						 group d by new
						 {
							 d.Category
						 }
						 into g
						 select new MstArticleCategoryModel
						 {
							 Category = g.Key.Category
						 };
						
			return record.ToList();
        }
		public int AddRecord(MstArticleModel record)
		{
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			var articleGroup = (from d in db.MstArticleGroups where d.Id == record.ArticleGroupId select d).Single();
			if (record != null)
			{
				MstArticle newRecord = new MstArticle()
				{
					Id = record.Id,
					ArticleCode = record.ArticleCode,
					ManualArticleCode = record.ManualArticleCode,
					Article = record.Article,
					Category = record.Category,
					ArticleTypeId = 1,
					ArticleGroupId = record.ArticleGroupId,
					AccountId = articleGroup.AccountId,
					SalesAccountId = articleGroup.SalesAccountId,
					CostAccountId = articleGroup.CostAccountId,
					AssetAccountId = articleGroup.AssetAccountId,
					ExpenseAccountId = articleGroup.ExpenseAccountId,
					UnitId = record.UnitId,
					OutputTaxId = record.OutputTaxId,
					InputTaxId = record.InputTaxId,
					WTaxTypeId = record.WTaxTypeId,
					Price = Convert.ToDecimal(record.Price),
					Cost = Convert.ToDecimal(record.Cost),
					IsInventory = record.IsInventory,
					Particulars = record.Particulars,
					Address = "NA",
					TermId = 1,
					ContactNumber = "NA",
					ContactPerson = "NA",
					TaxNumber = "NA",
					CreditLimit = 0,
					DateAcquired = DateTime.Today,
					UsefulLife = 0,
					SalvageValue = 0,
					ManualArticleOldCode = record.ArticleCode,
					ArticleImage = "NA",
					OldArticleImage = "NA",
					IsLocked = true,
					CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					CreatedDateTime = DateTime.Now,
					UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					UpdatedDateTime = DateTime.Now,
				};
				db.MstArticles.InsertOnSubmit(newRecord);
				db.SubmitChanges();
				return newRecord.Id;
			}
			else
			{
				return 0;
			}
		}

		public void UpdateRecord(MstArticleModel data)
		{
			var record = (from d in db.MstArticles where d.Id == data.Id select d).Single();
			if (record != null)
			{
				record.ManualArticleCode = data.ManualArticleCode;
				record.Article = data.Article;
				record.ArticleGroupId = data.ArticleGroupId;
				record.AccountId = data.AccountId;
				record.SalesAccountId = record.MstArticleGroup.SalesAccountId;
				record.CostAccountId = record.MstArticleGroup.CostAccountId;
				record.AssetAccountId = record.MstArticleGroup.AssetAccountId;
				record.ExpenseAccountId = record.MstArticleGroup.ExpenseAccountId;
				record.Category = data.Category;
				record.UnitId = data.UnitId;
				record.Price = Convert.ToDecimal(data.Price);
				record.Cost = Convert.ToDecimal(data.Cost);
				record.Particulars = data.Particulars;
				record.InputTaxId = data.InputTaxId;
				record.OutputTaxId = data.OutputTaxId;
				record.WTaxTypeId = data.WTaxTypeId;
				record.IsInventory = data.IsInventory;
				record.IsLocked = true;
				record.UpdatedById = data.UpdatedById;
				record.UpdatedDateTime = DateTime.Now;

				db.SubmitChanges();
			}
		}
		public void UpdateIsLocked(int id)
		{
			var record = (from d in db.MstArticles where d.Id == id select d).Single();
			if (record != null)
			{
				if (record.IsLocked == true)
				{
					record.IsLocked = false;
				}
				else
				{
					record.IsLocked = true;
				}
				db.SubmitChanges();
			}
		}

		public void DeleteRecord(int id)
		{
			var record = (from d in db.MstArticles where d.Id == id select d).Single();
			if (record != null)
			{
				db.MstArticles.DeleteOnSubmit(record);
				db.SubmitChanges();
			}
		}
		// ===================
		// Fill Leading Zeroes
		// ===================
		public string FillLeadingZeroes(Int32 number, Int32 length)
		{
			var result = number.ToString();
			var pad = length - result.Length;
			while (pad > 0)
			{
				result = '0' + result;
				pad--;
			}

			return result;
		}
		public string ItemCode()
		{
			String code = "0000000001";
			var lastCode = from d in db.MstArticles.Where(a => a.ArticleTypeId == 1).OrderByDescending(d => d.Id) select d;
			if (lastCode.Any())
			{
				Int32 newCode = Convert.ToInt32(lastCode.FirstOrDefault().ArticleCode) + 1;
				code = FillLeadingZeroes(newCode, 10);
			}
			return code;
		}
	}
}
