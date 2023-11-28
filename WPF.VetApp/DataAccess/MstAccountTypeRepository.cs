using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class MstAccountTypeRepository
    {
        private vetappdbDataContext db = null;
        public MstAccountTypeRepository()
        {
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public MstAccountTypeModel Get(int id)
		{
			var record = from d in db.MstAccountTypes
						 where d.Id == id
						 select new MstAccountTypeModel
						 {
							 Id = d.Id,
							 AccountTypeCode = d.AccountTypeCode,
							 AccountType = d.AccountType,
							 AccountCategoryId = d.AccountCategoryId,
							 AccountCategory = d.MstAccountCategory.AccountCategory,
							 SubCategoryDescription = d.SubCategoryDescription,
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
		public List<MstAccountTypeModel> GetAll()
		{
			var records = from d in db.MstAccountTypes
						  select new MstAccountTypeModel
						  {
							  Id = d.Id,
							  AccountTypeCode = d.AccountTypeCode,
							  AccountType = d.AccountType,
							  AccountCategoryId = d.AccountCategoryId,
							  AccountCategory = d.MstAccountCategory.AccountCategory,
							  SubCategoryDescription = d.SubCategoryDescription,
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
		public List<MstAccountTypeModel> GetAllFilter(string filter)
		{
			var records = from d in db.MstAccountTypes
						  select new MstAccountTypeModel
						  {
							  Id = d.Id,
							  AccountTypeCode = d.AccountTypeCode,
							  AccountType = d.AccountType,
							  AccountCategoryId = d.AccountCategoryId,
							  AccountCategory = d.MstAccountCategory.AccountCategory,
							  SubCategoryDescription = d.SubCategoryDescription,
							  IsLocked = d.IsLocked,
							  CreatedById = d.CreatedById,
							  CreatedByUsername = d.MstUser.UserName,
							  CreatedDateTime = d.CreatedDateTime,
							  UpdatedById = d.UpdatedById,
							  UpdatedByUsername = d.MstUser1.UserName,
							  UpdatedDateTime = d.UpdatedDateTime
						  };
			return records.Where(d => d.AccountTypeCode.ToUpper().Contains(filter.ToUpper()) || d.AccountType.ToUpper().Contains(filter.ToUpper())).ToList();
		}
		public int AddRecord(MstAccountTypeModel record)
		{
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			if (record != null)
			{
				MstAccountType newRecord = new MstAccountType()
				{
					Id = record.Id,
					AccountTypeCode = record.AccountTypeCode,
					AccountType = record.AccountType,
					AccountCategoryId = record.AccountCategoryId,
					SubCategoryDescription = record.SubCategoryDescription,
					IsLocked = true,
					CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					CreatedDateTime = DateTime.Now,
					UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					UpdatedDateTime = DateTime.Now,
				};
				db.MstAccountTypes.InsertOnSubmit(newRecord);
				db.SubmitChanges();
				return newRecord.Id;
			}
			else
			{
				return 0;
			}
		}
		public void UpdateRecord(MstAccountTypeModel data)
		{
			var record = (from d in db.MstAccountTypes where d.Id == data.Id select d).Single();
			if (record != null)
			{
				record.AccountTypeCode = data.AccountTypeCode;
				record.AccountType = data.AccountType;
				record.AccountCategoryId = data.AccountCategoryId;
				record.SubCategoryDescription = data.SubCategoryDescription;
				record.IsLocked = true;
				record.UpdatedById = data.UpdatedById;
				record.UpdatedDateTime = DateTime.Now;
				db.SubmitChanges();
			}
		}
		public void UpdateIsLocked(int id)
		{
			var record = (from d in db.MstAccountTypes where d.Id == id select d).Single();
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
			var record = (from d in db.MstAccountTypes where d.Id == id select d).Single();
			if (record != null)
			{
				db.MstAccountTypes.DeleteOnSubmit(record);
				db.SubmitChanges();
			}
		}
	}
}
