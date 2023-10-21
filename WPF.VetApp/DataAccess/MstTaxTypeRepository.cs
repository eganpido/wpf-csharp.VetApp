using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class MstTaxTypeRepository
    {
		private vetappdbDataContext db = null;
		public MstTaxTypeRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public MstTaxTypeModel Get(int id)
		{
			var record = from d in db.MstTaxTypes
						 where d.Id == id
						 select new MstTaxTypeModel
						 {
							 Id = d.Id,
							 TaxType = d.TaxType,
							 TaxRate = d.TaxRate,
							 AccountId = d.AccountId,
							 Account = d.MstAccount.Account,
							 IsInclusive = d.IsInclusive,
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
		public List<MstTaxTypeModel> GetAll()
		{
			var records = from d in db.MstTaxTypes
						 where d.IsLocked == true
						 select new MstTaxTypeModel
						 {
							 Id = d.Id,
							 TaxType = d.TaxType,
							 TaxRate = d.TaxRate,
							 AccountId = d.AccountId,
							 Account = d.MstAccount.Account,
							 IsInclusive = d.IsInclusive,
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
