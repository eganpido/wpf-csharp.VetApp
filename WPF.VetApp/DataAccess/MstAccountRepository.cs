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
		private vetappdbDataContext db = null;
		public MstAccountRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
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
		public List<MstAccountModel> GetAllFilter(string filter)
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
			return records.Where(d => d.AccountCode.ToUpper().Contains(filter.ToUpper()) || d.Account.ToUpper().Contains(filter.ToUpper())).ToList();
		}
		public int AddRecord(MstAccountModel record)
		{
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			if (record != null)
			{
				MstAccount newRecord = new MstAccount()
				{
					Id = record.Id,
					AccountCode = record.AccountCode,
					Account = record.Account,
					AccountTypeId = record.AccountTypeId,
					AccountCashFlowId = record.AccountCashFlowId,
					IsLocked = true,
					CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					CreatedDateTime = DateTime.Now,
					UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					UpdatedDateTime = DateTime.Now,
				};
				db.MstAccounts.InsertOnSubmit(newRecord);
				db.SubmitChanges();
				return newRecord.Id;
			}
			else
			{
				return 0;
			}
		}
		public void UpdateRecord(MstAccountModel data)
		{
			var record = (from d in db.MstAccounts where d.Id == data.Id select d).Single();
			if (record != null)
			{
				record.AccountCode = data.AccountCode;
				record.Account = data.Account;
				record.AccountTypeId = data.AccountTypeId;
				record.AccountCashFlowId = data.AccountCashFlowId;
				record.IsLocked = true;
				record.UpdatedById = data.UpdatedById;
				record.UpdatedDateTime = DateTime.Now;

				db.SubmitChanges();
			}
		}
		public void UpdateIsLocked(int id)
		{
			var record = (from d in db.MstAccounts where d.Id == id select d).Single();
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
			var record = (from d in db.MstAccounts where d.Id == id select d).Single();
			if (record != null)
			{
				db.MstAccounts.DeleteOnSubmit(record);
				db.SubmitChanges();
			}
		}
	}
}
