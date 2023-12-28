using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class MstBranchRepository
    {
        private vetappdbDataContext db = null;
		public MstBranchRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public MstBranchModel Get(int id)
		{
			var record = from d in db.MstBranches
						 where d.Id == id
						 select new MstBranchModel
						 {
							 Id = d.Id,
							 CompanyId = d.CompanyId,
							 BranchCode = d.BranchCode,
							 Branch = d.Branch,
							 Address = d.Address,
							 ContactNumber = d.ContactNumber,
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
		public List<MstBranchModel> GetAll(int companyId)
		{
			var records = from d in db.MstBranches
						  where d.CompanyId == companyId
						  select new MstBranchModel
						  {
							  Id = d.Id,
							  CompanyId = d.CompanyId,
							  BranchCode = d.BranchCode,
							  Branch = d.Branch,
							  Address = d.Address,
							  ContactNumber = d.ContactNumber,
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
		public List<MstBranchModel> GetAllFilter(string filter, int companyId)
		{
			var records = from d in db.MstBranches
						  where d.CompanyId == companyId
						  select new MstBranchModel
						  {
							  Id = d.Id,
							  CompanyId = d.CompanyId,
							  BranchCode = d.BranchCode,
							  Branch = d.Branch,
							  Address = d.Address,
							  ContactNumber = d.ContactNumber,
							  IsLocked = d.IsLocked,
							  CreatedById = d.CreatedById,
							  CreatedByUsername = d.MstUser.UserName,
							  CreatedDateTime = d.CreatedDateTime,
							  UpdatedById = d.UpdatedById,
							  UpdatedByUsername = d.MstUser1.UserName,
							  UpdatedDateTime = d.UpdatedDateTime
						  };
			return records.Where(d => d.BranchCode.ToUpper().Contains(filter.ToUpper()) || d.Branch.ToUpper().Contains(filter.ToUpper()) || d.Address.ToUpper().Contains(filter.ToUpper())).ToList();
		}
		public List<MstBranchModel> GetAllLocked(int companyId)
		{
			var records = from d in db.MstBranches
						  where d.CompanyId == companyId
						  && d.IsLocked == true
						  select new MstBranchModel
						  {
							  Id = d.Id,
							  CompanyId = d.CompanyId,
							  BranchCode = d.BranchCode,
							  Branch = d.Branch,
							  Address = d.Address,
							  ContactNumber = d.ContactNumber,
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
		public int AddRecord(MstBranchModel record)
		{
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			if (record != null)
			{
				MstBranch newRecord = new MstBranch()
				{
					Id = record.Id,
					CompanyId = record.CompanyId,
					BranchCode = record.BranchCode,
					Branch = record.Branch,
					Address = record.Address,
					ContactNumber = record.ContactNumber,
					IsLocked = true,
					CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					CreatedDateTime = DateTime.Now,
					UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					UpdatedDateTime = DateTime.Now,
				};
				db.MstBranches.InsertOnSubmit(newRecord);
				db.SubmitChanges();
				return newRecord.Id;
			}
			else
			{
				return 0;
			}
		}
		public void UpdateRecord(MstBranchModel data)
		{
			var record = (from d in db.MstBranches where d.Id == data.Id select d).Single();
			if (record != null)
			{
				record.Branch = data.Branch;
				record.Address = data.Address;
				record.ContactNumber = data.ContactNumber;
				record.IsLocked = true;
				record.UpdatedById = data.UpdatedById;
				record.UpdatedDateTime = DateTime.Now;
				db.SubmitChanges();
			}
		}
		public void UpdateIsLocked(int id)
		{
			var record = (from d in db.MstBranches where d.Id == id select d).Single();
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
			var record = (from d in db.MstBranches where d.Id == id select d).Single();
			if (record != null)
			{
				db.MstBranches.DeleteOnSubmit(record);
				db.SubmitChanges();
			}
		}
		// ===================
		// Fill Leading Zeroes
		// ===================
		public string FillLeadingZeroes(Int32 number, Int32 length)
		{
			var result = number.ToString();
			var pad = length - result.Length;
			while (pad > 0)
			{
				result = '0' + result;
				pad--;
			}

			return result;
		}
		public string BranchCode()
		{
			String code = "001";
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			int currentCompanyId = sysCurrentRepository.GetCurrentSettings().CurrentCompanyId;
			var lastCode = from d in db.MstBranches.OrderByDescending(d => d.Id) where d.CompanyId == currentCompanyId select d;
			if (lastCode.Any())
			{
				Int32 newCode = Convert.ToInt32(lastCode.FirstOrDefault().BranchCode) + 1;
				code = FillLeadingZeroes(newCode, 3);
			}
			return code;
		}
	}
}
