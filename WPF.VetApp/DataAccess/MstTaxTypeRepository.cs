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
							 TaxRate = string.Format("{0:#,0.00}", d.TaxRate),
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
						 select new MstTaxTypeModel
						 {
							 Id = d.Id,
							 TaxType = d.TaxType,
							 TaxRate = string.Format("{0:#,0.00}", d.TaxRate),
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
		public List<MstTaxTypeModel> GetAllFilter(string filter)
		{
			var records = from d in db.MstTaxTypes
						  select new MstTaxTypeModel
						  {
							  Id = d.Id,
							  TaxType = d.TaxType,
							  TaxRate = string.Format("{0:#,0.00}", d.TaxRate),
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
			return records.Where(d => d.TaxType.ToUpper().Contains(filter.ToUpper())).ToList();
		}
		public int AddRecord(MstTaxTypeModel record)
		{
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			if (record != null)
			{
				MstTaxType newRecord = new MstTaxType()
				{
					TaxType = record.TaxType,
					TaxRate = Convert.ToDecimal(record.TaxRate),
					IsInclusive = record.IsInclusive,
					AccountId = record.AccountId,
					IsLocked = true,
					CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					CreatedDateTime = DateTime.Now,
					UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					UpdatedDateTime = DateTime.Now,
				};
				db.MstTaxTypes.InsertOnSubmit(newRecord);
				db.SubmitChanges();
				return newRecord.Id;
			}
			else
			{
				return 0;
			}
		}
		public void UpdateRecord(MstTaxTypeModel data)
		{
			var record = (from d in db.MstTaxTypes where d.Id == data.Id select d).Single();
			if (record != null)
			{
				record.TaxType = data.TaxType;
				record.TaxRate = Convert.ToDecimal(data.TaxRate);
				record.IsInclusive = data.IsInclusive;
				record.AccountId = data.AccountId;
				record.IsLocked = true;
				record.UpdatedById = data.UpdatedById;
				record.UpdatedDateTime = DateTime.Now;
				db.SubmitChanges();
			}
		}
		public void UpdateIsLocked(int id)
		{
			var record = (from d in db.MstTaxTypes where d.Id == id select d).Single();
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
			var record = (from d in db.MstTaxTypes where d.Id == id select d).Single();
			if (record != null)
			{
				db.MstTaxTypes.DeleteOnSubmit(record);
				db.SubmitChanges();
			}
		}
	}
}
