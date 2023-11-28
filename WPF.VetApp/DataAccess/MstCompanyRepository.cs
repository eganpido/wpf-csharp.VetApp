using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class MstCompanyRepository
    {
        private vetappdbDataContext db = null;
		public MstCompanyRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public MstCompanyModel Get(int id)
		{
			var record = from d in db.MstCompanies
						 where d.Id == id
						 select new MstCompanyModel
						 {
							 Id = d.Id,
							 Company = d.Company,
							 Address = d.Address,
							 ContactNumber = d.ContactNumber,
							 TaxNumber = d.TaxNumber,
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
		public List<MstCompanyModel> GetAll()
		{
			var records = from d in db.MstCompanies
						  select new MstCompanyModel
						  {
							  Id = d.Id,
							  Company = d.Company,
							  Address = d.Address,
							  ContactNumber = d.ContactNumber,
							  TaxNumber = d.TaxNumber,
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
		public List<MstCompanyModel> GetAllFilter(string filter)
		{
			var records = from d in db.MstCompanies
						  select new MstCompanyModel
						  {
							  Id = d.Id,
							  Company = d.Company,
							  Address = d.Address,
							  ContactNumber = d.ContactNumber,
							  TaxNumber = d.TaxNumber,
							  IsLocked = d.IsLocked,
							  CreatedById = d.CreatedById,
							  CreatedByUsername = d.MstUser.UserName,
							  CreatedDateTime = d.CreatedDateTime,
							  UpdatedById = d.UpdatedById,
							  UpdatedByUsername = d.MstUser1.UserName,
							  UpdatedDateTime = d.UpdatedDateTime
						  };
			return records.Where(d => d.Company.ToUpper().Contains(filter.ToUpper()) || d.Address.ToUpper().Contains(filter.ToUpper()) || d.ContactNumber.ToUpper().Contains(filter.ToUpper())).ToList();
		}
		public int AddRecord(MstCompanyModel record)
		{
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			if (record != null)
			{
				MstCompany newRecord = new MstCompany()
				{
					Id = record.Id,
					Company = record.Company,
					Address = record.Address,
					ContactNumber = record.ContactNumber,
					TaxNumber = record.TaxNumber,
					IsLocked = true,
					CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					CreatedDateTime = DateTime.Now,
					UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					UpdatedDateTime = DateTime.Now,
				};
				db.MstCompanies.InsertOnSubmit(newRecord);
				db.SubmitChanges();
				return newRecord.Id;
			}
			else
			{
				return 0;
			}
		}
		public void UpdateRecord(MstCompanyModel data)
		{
			var record = (from d in db.MstCompanies where d.Id == data.Id select d).Single();
			if (record != null)
			{
				record.Company = data.Company;
				record.Address = data.Address;
				record.ContactNumber = data.ContactNumber;
				record.TaxNumber = data.TaxNumber;
				record.IsLocked = true;
				record.UpdatedById = data.UpdatedById;
				record.UpdatedDateTime = DateTime.Now;
				db.SubmitChanges();
			}
		}
		public void UpdateIsLocked(int id)
		{
			var record = (from d in db.MstCompanies where d.Id == id select d).Single();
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
			var record = (from d in db.MstCompanies where d.Id == id select d).Single();
			if (record != null)
			{
				db.MstCompanies.DeleteOnSubmit(record);
				db.SubmitChanges();
			}
		}
	}
}
