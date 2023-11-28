using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class MstPayTypeRepository
    {
		private vetappdbDataContext db = null;
		public MstPayTypeRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public MstPayTypeModel Get(int id)
		{
			var record = from d in db.MstPayTypes
						 where d.Id == id
						 select new MstPayTypeModel
						 {
							 Id = d.Id,
							 PayType = d.PayType,
							 AccountId = d.AccountId,
							 Account = d.MstAccount.Account,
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
		public List<MstPayTypeModel> GetAll()
		{
			var records = from d in db.MstPayTypes
						 select new MstPayTypeModel
						 {
							 Id = d.Id,
							 PayType = d.PayType,
							 AccountId = d.AccountId,
							 Account = d.MstAccount.Account,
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
		public List<MstPayTypeModel> GetAllFilter(string filter)
		{
			var records = from d in db.MstPayTypes
						  select new MstPayTypeModel
						  {
							  Id = d.Id,
							  PayType = d.PayType,
							  AccountId = d.AccountId,
							  Account = d.MstAccount.Account,
							  IsLocked = d.IsLocked,
							  CreatedById = d.CreatedById,
							  CreatedByUsername = d.MstUser.UserName,
							  CreatedDateTime = d.CreatedDateTime,
							  UpdatedById = d.UpdatedById,
							  UpdatedByUsername = d.MstUser1.UserName,
							  UpdatedDateTime = d.UpdatedDateTime
						  };
			return records.Where(d => d.PayType.ToUpper().Contains(filter.ToUpper())).ToList();
		}
		public int AddRecord(MstPayTypeModel record)
		{
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			if (record != null)
			{
				MstPayType newRecord = new MstPayType()
				{
					PayType = record.PayType,
					AccountId = record.AccountId,
					IsLocked = true,
					CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					CreatedDateTime = DateTime.Now,
					UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					UpdatedDateTime = DateTime.Now,
				};
				db.MstPayTypes.InsertOnSubmit(newRecord);
				db.SubmitChanges();
				return newRecord.Id;
			}
			else
			{
				return 0;
			}
		}
		public void UpdateRecord(MstPayTypeModel data)
		{
			var record = (from d in db.MstPayTypes where d.Id == data.Id select d).Single();
			if (record != null)
			{
				record.PayType = data.PayType;
				record.AccountId = data.AccountId;
				record.IsLocked = true;
				record.UpdatedById = data.UpdatedById;
				record.UpdatedDateTime = DateTime.Now;
				db.SubmitChanges();
			}
		}
		public void UpdateIsLocked(int id)
		{
			var record = (from d in db.MstPayTypes where d.Id == id select d).Single();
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
			var record = (from d in db.MstPayTypes where d.Id == id select d).Single();
			if (record != null)
			{
				db.MstPayTypes.DeleteOnSubmit(record);
				db.SubmitChanges();
			}
		}
	}
}
