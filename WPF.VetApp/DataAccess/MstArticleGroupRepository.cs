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
	}
}
