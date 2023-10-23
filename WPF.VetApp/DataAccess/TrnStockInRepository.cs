using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Business;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class TrnStockInRepository
    {
		private vetappdbDataContext db = null;
		public TrnStockInRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public TrnStockInModel Get(int id)
		{
			var record = from d in db.TrnStockIns
						 where d.Id == id
						 select new TrnStockInModel
						 {
							 Id = d.Id,
							 BranchId = d.BranchId,
							 BranchName = d.MstBranch.Branch,
							 INNumber = d.INNumber,
							 INDate = d.INDate.ToShortDateString(),
							 ManualINNumber = d.ManualINNumber,
							 Particulars = d.Particulars,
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
		public List<TrnStockInModel> GetAll(string startDate, string endDate)
		{
			var records = from d in db.TrnStockIns
						  where d.INDate >= Convert.ToDateTime(startDate)
						  && d.INDate <= Convert.ToDateTime(endDate)
						  select new TrnStockInModel
						 {
							 Id = d.Id,
							 BranchId = d.BranchId,
							 BranchName = d.MstBranch.Branch,
							 INNumber = d.INNumber,
							 INDate = d.INDate.ToShortDateString(),
							 ManualINNumber = d.ManualINNumber,
							 Particulars = d.Particulars,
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
		public List<TrnStockInModel> GetAllFilter(string filter, string startDate, string endDate)
		{
			var records = from d in db.TrnStockIns
						  where d.INDate >= Convert.ToDateTime(startDate)
					      && d.INDate <= Convert.ToDateTime(endDate)
						  select new TrnStockInModel
						  {
							  Id = d.Id,
							  BranchId = d.BranchId,
							  BranchName = d.MstBranch.Branch,
							  INNumber = d.INNumber,
							  INDate = d.INDate.ToShortDateString(),
							  ManualINNumber = d.ManualINNumber,
							  Particulars = d.Particulars,
							  IsLocked = d.IsLocked,
							  CreatedById = d.CreatedById,
							  CreatedByUsername = d.MstUser.UserName,
							  CreatedDateTime = d.CreatedDateTime,
							  UpdatedById = d.UpdatedById,
							  UpdatedByUsername = d.MstUser1.UserName,
							  UpdatedDateTime = d.UpdatedDateTime
						  };
			return records.Where(d => d.INNumber.ToUpper().Contains(filter.ToUpper()) || d.ManualINNumber.ToUpper().Contains(filter.ToUpper()) || d.Particulars.ToUpper().Contains(filter.ToUpper())).ToList();
		}
		public int AddRecord(TrnStockInModel record)
		{
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			if (record != null)
			{
				TrnStockIn newRecord = new TrnStockIn()
				{
					Id = record.Id,
					BranchId = sysCurrentRepository.GetCurrentSettings().CurrentBranchId,
					INNumber = record.INNumber,
					INDate = Convert.ToDateTime(record.INDate),
					ManualINNumber = record.ManualINNumber,
					Particulars = record.Particulars,
					IsLocked = record.IsLocked,
					CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					CreatedDateTime = DateTime.Now,
					UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					UpdatedDateTime = DateTime.Now,
				};
				db.TrnStockIns.InsertOnSubmit(newRecord);
				db.SubmitChanges();

				return newRecord.Id;
			}
            else
            {
				return 0;
            }
		}
		public void UpdateRecord(TrnStockInModel data)
		{
			var record = (from d in db.TrnStockIns where d.Id == data.Id select d).Single();
			if (record != null)
			{
				db.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, record);

				record.INDate = Convert.ToDateTime(data.INDate);
				record.ManualINNumber = data.ManualINNumber;
				record.Particulars = data.Particulars;
				record.IsLocked = true;
				record.UpdatedById = data.UpdatedById;
				record.UpdatedDateTime = data.UpdatedDateTime;
				db.SubmitChanges();
			}
		}
		public void UpdateIsLocked(int id)
		{
			var record = (from d in db.TrnStockIns where d.Id == id select d).Single();
			if (record != null)
			{
				if (record.IsLocked == true)
				{
					record.IsLocked = false;
				}
				db.SubmitChanges();
			}
		}
		public void DeleteRecord(int id)
		{
			var record = (from d in db.TrnStockIns where d.Id == id select d).Single();
			if (record != null)
			{
				db.TrnStockIns.DeleteOnSubmit(record);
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
		public string StockInNumber()
		{
			String code = "0000000001";
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			int currentBranchId = sysCurrentRepository.GetCurrentSettings().CurrentBranchId;
			var lastCode = from d in db.TrnStockIns.OrderByDescending(d => d.Id) where d.BranchId == currentBranchId select d;
			if (lastCode.Any())
			{
				Int32 newCode = Convert.ToInt32(lastCode.FirstOrDefault().INNumber) + 1;
				code = FillLeadingZeroes(newCode, 10);
			}
			return code;
		}
	}
}
