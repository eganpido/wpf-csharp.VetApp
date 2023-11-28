using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class MstAccountCategoryRepository
    {
		private vetappdbDataContext db = null;
		public MstAccountCategoryRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public MstAccountCategoryModel Get(int id)
		{
			var record = from d in db.MstAccountCategories
						 where d.Id == id
						 select new MstAccountCategoryModel
						 {
							 Id = d.Id,
							 AccountCategoryCode = d.AccountCategoryCode,
							 AccountCategory = d.AccountCategory,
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
		public List<MstAccountCategoryModel> GetAll()
		{
			var records = from d in db.MstAccountCategories
						  select new MstAccountCategoryModel
						  {
							  Id = d.Id,
							  AccountCategoryCode = d.AccountCategoryCode,
							  AccountCategory = d.AccountCategory,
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
		public List<MstAccountCategoryModel> GetAllFilter(string filter)
		{
			var records = from d in db.MstAccountCategories
						  select new MstAccountCategoryModel
						  {
							  Id = d.Id,
							  AccountCategoryCode = d.AccountCategoryCode,
							  AccountCategory = d.AccountCategory,
							  IsLocked = d.IsLocked,
							  CreatedById = d.CreatedById,
							  CreatedByUsername = d.MstUser.UserName,
							  CreatedDateTime = d.CreatedDateTime,
							  UpdatedById = d.UpdatedById,
							  UpdatedByUsername = d.MstUser1.UserName,
							  UpdatedDateTime = d.UpdatedDateTime
						  };
			return records.Where(d => d.AccountCategoryCode.ToUpper().Contains(filter.ToUpper()) || d.AccountCategory.ToUpper().Contains(filter.ToUpper())).ToList();
		}
		public int AddRecord(MstAccountCategoryModel record)
		{
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			if (record != null)
			{
				MstAccountCategory newRecord = new MstAccountCategory()
				{
					Id = record.Id,
					AccountCategoryCode = record.AccountCategoryCode,
					AccountCategory = record.AccountCategory,
					IsLocked = true,
					CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					CreatedDateTime = DateTime.Now,
					UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					UpdatedDateTime = DateTime.Now,
				};
				db.MstAccountCategories.InsertOnSubmit(newRecord);
				db.SubmitChanges();
				return newRecord.Id;
			}
			else
			{
				return 0;
			}
		}
		public void UpdateRecord(MstAccountCategoryModel data)
		{
			var record = (from d in db.MstAccountCategories where d.Id == data.Id select d).Single();
			if (record != null)
			{
				record.AccountCategoryCode = data.AccountCategoryCode;
				record.AccountCategory = data.AccountCategory;
				record.IsLocked = true;
				record.UpdatedById = data.UpdatedById;
				record.UpdatedDateTime = DateTime.Now;
				db.SubmitChanges();
			}
		}
		public void UpdateIsLocked(int id)
		{
			var record = (from d in db.MstAccountCategories where d.Id == id select d).Single();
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
			var record = (from d in db.MstAccountCategories where d.Id == id select d).Single();
			if (record != null)
			{
				db.MstAccountCategories.DeleteOnSubmit(record);
				db.SubmitChanges();
			}
		}
	}
}
