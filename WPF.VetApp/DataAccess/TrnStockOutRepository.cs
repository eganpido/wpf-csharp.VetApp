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
    public class TrnStockOutRepository
    {
		private vetappdbDataContext db = null;
		public TrnStockOutRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public TrnStockOutModel Get(int id)
		{
			var record = from d in db.TrnStockOuts
						 where d.Id == id
						 select new TrnStockOutModel
						 {
							 Id = d.Id,
							 BranchId = d.BranchId,
							 BranchName = d.MstBranch.Branch,
							 OTNumber = d.OTNumber,
							 OTDate = d.OTDate.ToShortDateString(),
							 ManualOTNumber = d.ManualOTNumber,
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
		public List<TrnStockOutModel> GetAll(string startDate, string endDate)
		{
			var records = from d in db.TrnStockOuts
						  where d.OTDate >= Convert.ToDateTime(startDate)
					      && d.OTDate <= Convert.ToDateTime(endDate)
						  select new TrnStockOutModel
						 {
							 Id = d.Id,
							 BranchId = d.BranchId,
							 BranchName = d.MstBranch.Branch,
							 OTNumber = d.OTNumber,
							 OTDate = d.OTDate.ToShortDateString(),
							 ManualOTNumber = d.ManualOTNumber,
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
		public List<TrnStockOutModel> GetAllFilter(string filter, string startDate, string endDate)
		{
			var records = from d in db.TrnStockOuts
						  where d.OTDate >= Convert.ToDateTime(startDate)
						  && d.OTDate <= Convert.ToDateTime(endDate)
						  select new TrnStockOutModel
						  {
							  Id = d.Id,
							  BranchId = d.BranchId,
							  BranchName = d.MstBranch.Branch,
							  OTNumber = d.OTNumber,
							  OTDate = d.OTDate.ToShortDateString(),
							  ManualOTNumber = d.ManualOTNumber,
							  Particulars = d.Particulars,
							  IsLocked = d.IsLocked,
							  CreatedById = d.CreatedById,
							  CreatedByUsername = d.MstUser.UserName,
							  CreatedDateTime = d.CreatedDateTime,
							  UpdatedById = d.UpdatedById,
							  UpdatedByUsername = d.MstUser1.UserName,
							  UpdatedDateTime = d.UpdatedDateTime
						  };
			return records.Where(d => d.OTNumber.ToUpper().Contains(filter.ToUpper()) || d.ManualOTNumber.ToUpper().Contains(filter.ToUpper()) || d.Particulars.ToUpper().Contains(filter.ToUpper())).ToList();
		}
		public int AddRecord(TrnStockOutModel record)
		{
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			if (record != null)
			{
				TrnStockOut newRecord = new TrnStockOut()
				{
					Id = record.Id,
					BranchId = sysCurrentRepository.GetCurrentSettings().CurrentBranchId,
					OTNumber = record.OTNumber,
					OTDate = Convert.ToDateTime(record.OTDate),
					ManualOTNumber = record.ManualOTNumber,
					Particulars = record.Particulars,
					IsLocked = record.IsLocked,
					CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					CreatedDateTime = DateTime.Now,
					UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					UpdatedDateTime = DateTime.Now,
				};
				db.TrnStockOuts.InsertOnSubmit(newRecord);
				db.SubmitChanges();

				return newRecord.Id;
			}
            else
            {
				return 0;
            }
		}
		public void UpdateRecord(TrnStockOutModel data)
		{
			var record = (from d in db.TrnStockOuts where d.Id == data.Id select d).Single();
			if (record != null)
			{
				db.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, record);

				record.OTDate = Convert.ToDateTime(data.OTDate);
				record.ManualOTNumber = data.ManualOTNumber;
				record.Particulars = data.Particulars;
				record.IsLocked = true;
				record.UpdatedById = data.UpdatedById;
				record.UpdatedDateTime = data.UpdatedDateTime;
				db.SubmitChanges();
			}
		}
		public void UpdateIsLocked(int id)
		{
			var record = (from d in db.TrnStockOuts where d.Id == id select d).Single();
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
			var record = (from d in db.TrnStockOuts where d.Id == id select d).Single();
			if (record != null)
			{
				db.TrnStockOuts.DeleteOnSubmit(record);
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
		public string StockOutNumber()
		{
			String code = "0000000001";
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			int currentBranchId = sysCurrentRepository.GetCurrentSettings().CurrentBranchId;
			var lastCode = from d in db.TrnStockOuts.OrderByDescending(d => d.Id) where d.BranchId == currentBranchId select d;
			if (lastCode.Any())
			{
				Int32 newCode = Convert.ToInt32(lastCode.FirstOrDefault().OTNumber) + 1;
				code = FillLeadingZeroes(newCode, 10);
			}
			return code;
		}
	}
}
