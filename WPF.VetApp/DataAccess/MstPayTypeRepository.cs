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
						  where d.IsLocked == true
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
	}
}
