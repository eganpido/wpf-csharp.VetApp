using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class MstArticleTypeRepository
    {
		private vetappdbDataContext db = null;
		public MstArticleTypeRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public MstArticleTypeModel Get(int id)
		{
			var record = from d in db.MstArticleTypes
					  where d.Id == id
					  select new MstArticleTypeModel
					  {
						  Id = d.Id,
						  ArticleType = d.ArticleType,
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
		public List<MstArticleTypeModel> GetAll()
		{
			var records = from d in db.MstArticleTypes
					   select new MstArticleTypeModel
					   {
						   Id = d.Id,
						   ArticleType = d.ArticleType,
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
		public List<MstArticleTypeModel> GetAllFilter(string filter)
		{
			var records = from d in db.MstArticleTypes
						  select new MstArticleTypeModel
						  {
							  Id = d.Id,
							  ArticleType = d.ArticleType,
							  IsLocked = d.IsLocked,
							  CreatedById = d.CreatedById,
							  CreatedByUsername = d.MstUser.UserName,
							  CreatedDateTime = d.CreatedDateTime,
							  UpdatedById = d.UpdatedById,
							  UpdatedByUsername = d.MstUser1.UserName,
							  UpdatedDateTime = d.UpdatedDateTime
						  };
			return records.Where(d => d.ArticleType.ToUpper().Contains(filter.ToUpper())).ToList();
		}
		public int AddRecord(MstArticleTypeModel record)
		{
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			if (record != null)
			{
				MstArticleType newRecord = new MstArticleType()
				{
					ArticleType = record.ArticleType,
					IsLocked = true,
					CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					CreatedDateTime = DateTime.Now,
					UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					UpdatedDateTime = DateTime.Now,
				};
				db.MstArticleTypes.InsertOnSubmit(newRecord);
				db.SubmitChanges();
				return newRecord.Id;
			}
			else
			{
				return 0;
			}
		}
		public void UpdateRecord(MstArticleTypeModel data)
		{
			var record = (from d in db.MstArticleTypes where d.Id == data.Id select d).Single();
			if (record != null)
			{
				record.ArticleType = data.ArticleType;
				record.IsLocked = true;
				record.UpdatedById = data.UpdatedById;
				record.UpdatedDateTime = DateTime.Now;
				db.SubmitChanges();
			}
		}
		public void UpdateIsLocked(int id)
		{
			var record = (from d in db.MstArticleTypes where d.Id == id select d).Single();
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
			var record = (from d in db.MstArticleTypes where d.Id == id select d).Single();
			if (record != null)
			{
				db.MstArticleTypes.DeleteOnSubmit(record);
				db.SubmitChanges();
			}
		}
	}
}
