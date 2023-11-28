using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class MstUnitRepository
    {
        private vetappdbDataContext db = null;
		public MstUnitRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public MstUnitModel Get(int id)
		{
			var record = from d in db.MstUnits
						 where d.Id == id
						 select new MstUnitModel
						 {
							 Id = d.Id,
							 Unit = d.Unit,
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
		public List<MstUnitModel> GetAll()
		{
			var records = from d in db.MstUnits
						  select new MstUnitModel
						  {
							  Id = d.Id,
							  Unit = d.Unit,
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
		public List<MstUnitModel> GetAllFilter(string filter)
		{
			var records = from d in db.MstUnits
						  select new MstUnitModel
						  {
							  Id = d.Id,
							  Unit = d.Unit,
							  IsLocked = d.IsLocked,
							  CreatedById = d.CreatedById,
							  CreatedByUsername = d.MstUser.UserName,
							  CreatedDateTime = d.CreatedDateTime,
							  UpdatedById = d.UpdatedById,
							  UpdatedByUsername = d.MstUser1.UserName,
							  UpdatedDateTime = d.UpdatedDateTime
						  };
			return records.Where(d => d.Unit.ToUpper().Contains(filter.ToUpper())).ToList();
		}
		public int AddRecord(MstUnitModel record)
		{
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			if (record != null)
			{
				MstUnit newRecord = new MstUnit()
				{
					Unit = record.Unit,
					IsLocked = true,
					CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					CreatedDateTime = DateTime.Now,
					UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					UpdatedDateTime = DateTime.Now,
				};
				db.MstUnits.InsertOnSubmit(newRecord);
				db.SubmitChanges();
				return newRecord.Id;
			}
			else
			{
				return 0;
			}
		}
		public void UpdateRecord(MstUnitModel data)
		{
			var record = (from d in db.MstUnits where d.Id == data.Id select d).Single();
			if (record != null)
			{
				record.Unit = data.Unit;
				record.IsLocked = true;
				record.UpdatedById = data.UpdatedById;
				record.UpdatedDateTime = DateTime.Now;
				db.SubmitChanges();
			}
		}
		public void UpdateIsLocked(int id)
		{
			var record = (from d in db.MstUnits where d.Id == id select d).Single();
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
			var record = (from d in db.MstUnits where d.Id == id select d).Single();
			if (record != null)
			{
				db.MstUnits.DeleteOnSubmit(record);
				db.SubmitChanges();
			}
		}
	}
}
