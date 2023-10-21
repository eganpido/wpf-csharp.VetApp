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
	}
}
