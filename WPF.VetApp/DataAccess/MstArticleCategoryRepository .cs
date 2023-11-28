using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class MstArticleCategoryRepository
    {
		private vetappdbDataContext db = null;
		public MstArticleCategoryRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public MstArticleCategoryModel Get(int id)
		{
			var record = from d in db.MstArticleCategories
						 where d.Id == id
						 select new MstArticleCategoryModel
						 {
							 Id = d.Id,
							 Category = d.Category,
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
		public List<MstArticleCategoryModel> GetAll()
		{
			var records = from d in db.MstArticleCategories
						  select new MstArticleCategoryModel
						  {
							  Id = d.Id,
							  Category = d.Category,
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
		public List<MstArticleCategoryModel> GetAllFilter(string filter)
		{
			var records = from d in db.MstArticleCategories
						  select new MstArticleCategoryModel
						  {
							  Id = d.Id,
							  Category = d.Category,
							  IsLocked = d.IsLocked,
							  CreatedById = d.CreatedById,
							  CreatedByUsername = d.MstUser.UserName,
							  CreatedDateTime = d.CreatedDateTime,
							  UpdatedById = d.UpdatedById,
							  UpdatedByUsername = d.MstUser1.UserName,
							  UpdatedDateTime = d.UpdatedDateTime
						  };
			return records.Where(d => d.Category.ToUpper().Contains(filter.ToUpper())).ToList();
		}
		public int AddRecord(MstArticleCategoryModel record)
		{
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			if (record != null)
			{
				MstArticleCategory newRecord = new MstArticleCategory()
				{
					Id = record.Id,
					Category = record.Category,
					IsLocked = true,
					CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					CreatedDateTime = DateTime.Now,
					UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					UpdatedDateTime = DateTime.Now,
				};
				db.MstArticleCategories.InsertOnSubmit(newRecord);
				db.SubmitChanges();
				return newRecord.Id;
			}
			else
			{
				return 0;
			}
		}
		public void UpdateRecord(MstArticleCategoryModel data)
		{
			var record = (from d in db.MstArticleCategories where d.Id == data.Id select d).Single();
			if (record != null)
			{
				record.Category = data.Category;
				record.IsLocked = true;
				record.UpdatedById = data.UpdatedById;
				record.UpdatedDateTime = DateTime.Now;
				db.SubmitChanges();
			}
		}
		public void UpdateIsLocked(int id)
		{
			var record = (from d in db.MstArticleCategories where d.Id == id select d).Single();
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
			var record = (from d in db.MstArticleCategories where d.Id == id select d).Single();
			if (record != null)
			{
				db.MstArticleCategories.DeleteOnSubmit(record);
				db.SubmitChanges();
			}
		}
	}
}
