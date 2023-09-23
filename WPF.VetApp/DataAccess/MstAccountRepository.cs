using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class MstAccountRepository
    {
		private fmisdbDataContext db = null;
		public MstAccountRepository()
		{
			db = new fmisdbDataContext();
		}
		public MstAccountModel Get(int id)
		{
			var record = from d in db.MstAccounts
						 where d.Id == id
						 select new MstAccountModel
						 {
							 Id = d.Id,
							 AccountCode = d.AccountCode,
							 Account = d.Account,
							 AccountTypeId = d.AccountTypeId,
							 AccountType = d.MstAccountType.AccountType,
							 AccountCashFlowId = d.AccountCashFlowId,
							 AccountCashFlow = d.MstAccountCashFlow.AccountCashFlow,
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
		public List<MstAccountModel> GetAll()
		{
			var records = from d in db.MstAccounts
						  select new MstAccountModel
						  {
							  Id = d.Id,
							  AccountCode = d.AccountCode,
							  Account = d.Account,
							  AccountTypeId = d.AccountTypeId,
							  AccountType = d.MstAccountType.AccountType,
							  AccountCashFlowId = d.AccountCashFlowId,
							  AccountCashFlow = d.MstAccountCashFlow.AccountCashFlow,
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
