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
        private fmisdbDataContext db = null;
        public MstAccountTypeRepository()
        {
            db = new fmisdbDataContext();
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
