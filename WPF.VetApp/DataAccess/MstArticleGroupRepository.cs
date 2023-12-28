using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class MstArticleGroupRepository
    {
		private vetappdbDataContext db = null;
		public MstArticleGroupRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public MstArticleGroupModel Get(int id)
		{
			var record = from d in db.MstArticleGroups
					  where d.Id == id
					  select new MstArticleGroupModel
					  {
						  Id = d.Id,
						  ArticleGroup = d.ArticleGroup,
						  ArticleTypeId = d.ArticleTypeId,
						  ArticleType = d.MstArticleType.ArticleType,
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
						  IsLocked = d.IsLocked,
						  CreatedById = d.CreatedById,
						  CreatedByUsername = d.MstUser.UserName,
						  CreatedDateTime = d.CreatedDateTime,
						  UpdatedById = d.UpdatedById,
						  UpdatedByUsername = d.MstUser1.UserName,
						  UpdatedDateTime = d.UpdatedDateTime
					  };
			return record.Single();
		}
		public List<MstArticleGroupModel> GetAll()
		{
			var records = from d in db.MstArticleGroups
					   select new MstArticleGroupModel
					   {
						   Id = d.Id,
						   ArticleGroup = d.ArticleGroup,
						   ArticleTypeId = d.ArticleTypeId,
						   ArticleType = d.MstArticleType.ArticleType,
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
						   IsLocked = d.IsLocked,
						   CreatedById = d.CreatedById,
						   CreatedByUsername = d.MstUser.UserName,
						   CreatedDateTime = d.CreatedDateTime,
						   UpdatedById = d.UpdatedById,
						   UpdatedByUsername = d.MstUser1.UserName,
						   UpdatedDateTime = d.UpdatedDateTime
					   };
			return records.ToList();
		}
		public List<MstArticleGroupModel> GetAllFilter(string filter)
		{
			var records = from d in db.MstArticleGroups
						  select new MstArticleGroupModel
						  {
							  Id = d.Id,
							  ArticleGroup = d.ArticleGroup,
							  ArticleTypeId = d.ArticleTypeId,
							  ArticleType = d.MstArticleType.ArticleType,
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
							  IsLocked = d.IsLocked,
							  CreatedById = d.CreatedById,
							  CreatedByUsername = d.MstUser.UserName,
							  CreatedDateTime = d.CreatedDateTime,
							  UpdatedById = d.UpdatedById,
							  UpdatedByUsername = d.MstUser1.UserName,
							  UpdatedDateTime = d.UpdatedDateTime
						  };
			return records.Where(d => d.ArticleGroup.ToUpper().Contains(filter.ToUpper()) || d.ArticleType.ToUpper().Contains(filter.ToUpper())).ToList();
		}
		public List<MstArticleGroupModel> GetAllItemGroupLocked()
		{
			var records = from d in db.MstArticleGroups
						  where d.IsLocked == true
						  && d.ArticleTypeId == 1
						  select new MstArticleGroupModel
						  {
							  Id = d.Id,
							  ArticleGroup = d.ArticleGroup,
							  ArticleTypeId = d.ArticleTypeId,
							  ArticleType = d.MstArticleType.ArticleType,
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
							  IsLocked = d.IsLocked,
							  CreatedById = d.CreatedById,
							  CreatedByUsername = d.MstUser.UserName,
							  CreatedDateTime = d.CreatedDateTime,
							  UpdatedById = d.UpdatedById,
							  UpdatedByUsername = d.MstUser1.UserName,
							  UpdatedDateTime = d.UpdatedDateTime
						  };
			return records.ToList();
		}
		public int AddRecord(MstArticleGroupModel record)
		{
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			if (record != null)
			{
				MstArticleGroup newRecord = new MstArticleGroup()
				{
					ArticleGroup = record.ArticleGroup,
					ArticleTypeId = record.ArticleTypeId,
					AccountId = record.AccountId,
					SalesAccountId = record.SalesAccountId,
					CostAccountId = record.CostAccountId,
					AssetAccountId = record.AssetAccountId,
					ExpenseAccountId = record.ExpenseAccountId,
					IsLocked = true,
					CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					CreatedDateTime = DateTime.Now,
					UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					UpdatedDateTime = DateTime.Now,
				};
				db.MstArticleGroups.InsertOnSubmit(newRecord);
				db.SubmitChanges();
				return newRecord.Id;
			}
			else
			{
				return 0;
			}
		}
		public void UpdateRecord(MstArticleGroupModel data)
		{
			var record = (from d in db.MstArticleGroups where d.Id == data.Id select d).Single();
			if (record != null)
			{
				record.ArticleGroup = data.ArticleGroup;
				record.ArticleTypeId = data.ArticleTypeId;
				record.AccountId = data.AccountId;
				record.SalesAccountId = data.SalesAccountId;
				record.CostAccountId = data.CostAccountId;
				record.AssetAccountId = data.AssetAccountId;
				record.ExpenseAccountId = data.ExpenseAccountId;
				record.IsLocked = true;
				record.UpdatedById = data.UpdatedById;
				record.UpdatedDateTime = DateTime.Now;
				db.SubmitChanges();
			}
		}
		public void UpdateIsLocked(int id)
		{
			var record = (from d in db.MstArticleGroups where d.Id == id select d).Single();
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
			var record = (from d in db.MstArticleGroups where d.Id == id select d).Single();
			if (record != null)
			{
				db.MstArticleGroups.DeleteOnSubmit(record);
				db.SubmitChanges();
			}
		}
	}
}
