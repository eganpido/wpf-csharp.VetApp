using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class MstAccountCashFlowRepository
    {
		private vetappdbDataContext db = null;
		public MstAccountCashFlowRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public MstAccountCashFlowModel Get(int id)
		{
			var record = from d in db.MstAccountCashFlows
						 where d.Id == id
						 select new MstAccountCashFlowModel
						 {
							 Id = d.Id,
							 AccountCashFlowCode = d.AccountCashFlowCode,
							 AccountCashFlow = d.AccountCashFlow,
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
		public List<MstAccountCashFlowModel> GetAll()
		{
			var records = from d in db.MstAccountCashFlows
						  select new MstAccountCashFlowModel
						  {
							  Id = d.Id,
							  AccountCashFlowCode = d.AccountCashFlowCode,
							  AccountCashFlow = d.AccountCashFlow,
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
		public List<MstAccountCashFlowModel> GetAllFilter(string filter)
		{
			var records = from d in db.MstAccountCashFlows
						  select new MstAccountCashFlowModel
						  {
							  Id = d.Id,
							  AccountCashFlowCode = d.AccountCashFlowCode,
							  AccountCashFlow = d.AccountCashFlow,
							  IsLocked = d.IsLocked,
							  CreatedById = d.CreatedById,
							  CreatedByUsername = d.MstUser.UserName,
							  CreatedDateTime = d.CreatedDateTime,
							  UpdatedById = d.UpdatedById,
							  UpdatedByUsername = d.MstUser1.UserName,
							  UpdatedDateTime = d.UpdatedDateTime
						  };
			return records.Where(d => d.AccountCashFlowCode.ToUpper().Contains(filter.ToUpper()) || d.AccountCashFlow.ToUpper().Contains(filter.ToUpper())).ToList();
		}
		public int AddRecord(MstAccountCashFlowModel record)
		{
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			if (record != null)
			{
				MstAccountCashFlow newRecord = new MstAccountCashFlow()
				{
					Id = record.Id,
					AccountCashFlowCode = record.AccountCashFlowCode,
					AccountCashFlow = record.AccountCashFlow,
					IsLocked = true,
					CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					CreatedDateTime = DateTime.Now,
					UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					UpdatedDateTime = DateTime.Now,
				};
				db.MstAccountCashFlows.InsertOnSubmit(newRecord);
				db.SubmitChanges();
				return newRecord.Id;
			}
			else
			{
				return 0;
			}
		}
		public void UpdateRecord(MstAccountCashFlowModel data)
		{
			var record = (from d in db.MstAccountCashFlows where d.Id == data.Id select d).Single();
			if (record != null)
			{
				record.AccountCashFlowCode = data.AccountCashFlowCode;
				record.AccountCashFlow = data.AccountCashFlow;
				record.IsLocked = true;
				record.UpdatedById = data.UpdatedById;
				record.UpdatedDateTime = DateTime.Now;
				db.SubmitChanges();
			}
		}
		public void UpdateIsLocked(int id)
		{
			var record = (from d in db.MstAccountCashFlows where d.Id == id select d).Single();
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
			var record = (from d in db.MstAccountCashFlows where d.Id == id select d).Single();
			if (record != null)
			{
				db.MstAccountCashFlows.DeleteOnSubmit(record);
				db.SubmitChanges();
			}
		}
	}
}
