using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class MstTermRepository
    {
		private vetappdbDataContext db = null;
		public MstTermRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public MstTermModel Get(int id)
		{
			var record = from d in db.MstTerms
						 where d.Id == id
						 select new MstTermModel
						 {
							 Id = d.Id,
							 Term = d.Term,
							 NumberOfDays = d.NumberOfDays,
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
		public List<MstTermModel> GetAll()
		{
			var records = from d in db.MstTerms
						  select new MstTermModel
						  {
							  Id = d.Id,
							  Term = d.Term,
							  NumberOfDays = d.NumberOfDays,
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
		public List<MstTermModel> GetAllFilter(string filter)
		{
			var records = from d in db.MstTerms
						  select new MstTermModel
						  {
							  Id = d.Id,
							  Term = d.Term,
							  NumberOfDays = d.NumberOfDays,
							  IsLocked = d.IsLocked,
							  CreatedById = d.CreatedById,
							  CreatedByUsername = d.MstUser.UserName,
							  CreatedDateTime = d.CreatedDateTime,
							  UpdatedById = d.UpdatedById,
							  UpdatedByUsername = d.MstUser1.UserName,
							  UpdatedDateTime = d.UpdatedDateTime
						  };
			return records.Where(d => d.Term.ToUpper().Contains(filter.ToUpper())).ToList();
		}
		public int AddRecord(MstTermModel record)
		{
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			if (record != null)
			{
				MstTerm newRecord = new MstTerm()
				{
					Term = record.Term,
					NumberOfDays = record.NumberOfDays,
					IsLocked = true,
					CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					CreatedDateTime = DateTime.Now,
					UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					UpdatedDateTime = DateTime.Now,
				};
				db.MstTerms.InsertOnSubmit(newRecord);
				db.SubmitChanges();
				return newRecord.Id;
			}
			else
			{
				return 0;
			}
		}
		public void UpdateRecord(MstTermModel data)
		{
			var record = (from d in db.MstTerms where d.Id == data.Id select d).Single();
			if (record != null)
			{
				record.Term = data.Term;
				record.NumberOfDays = data.NumberOfDays;
				record.IsLocked = true;
				record.UpdatedById = data.UpdatedById;
				record.UpdatedDateTime = DateTime.Now;
				db.SubmitChanges();
			}
		}
		public void UpdateIsLocked(int id)
		{
			var record = (from d in db.MstTerms where d.Id == id select d).Single();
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
			var record = (from d in db.MstTerms where d.Id == id select d).Single();
			if (record != null)
			{
				db.MstTerms.DeleteOnSubmit(record);
				db.SubmitChanges();
			}
		}
	}
}
