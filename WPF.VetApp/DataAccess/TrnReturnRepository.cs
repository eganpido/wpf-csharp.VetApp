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
    public class TrnReturnRepository
    {
		private vetappdbDataContext db = null;
		public TrnReturnRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public TrnReturnModel Get(int id)
		{
			var record = from d in db.TrnReturns
						 where d.Id == id
						 select new TrnReturnModel
						 {
							 Id = d.Id,
							 VRId = d.VRId,
							 VetRecordNumber = d.TrnVetRecord.VetRecordNumber,
							 BranchId = d.BranchId,
							 BranchName = d.MstBranch.Branch,
							 ReturnNumber = d.ReturnNumber,
							 ReturnDate = d.ReturnDate.ToShortDateString(),
							 CustomerId = d.CustomerId,
							 Customer = d.MstArticle.Article,
							 Particulars = d.Particulars,
							 Amount = string.Format("{0:#,0.00}", d.Amount),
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
		public List<TrnReturnModel> GetAll(int vrId)
		{
			var records = from d in db.TrnReturns
						  where d.VRId == vrId
						  select new TrnReturnModel
						  {
							  Id = d.Id,
							  VRId = d.VRId,
							  VetRecordNumber = d.TrnVetRecord.VetRecordNumber,
							  BranchId = d.BranchId,
							  BranchName = d.MstBranch.Branch,
							  ReturnNumber = d.ReturnNumber,
							  ReturnDate = d.ReturnDate.ToShortDateString(),
							  CustomerId = d.CustomerId,
							  Customer = d.MstArticle.Article,
							  Particulars = d.Particulars,
							  Amount = string.Format("{0:#,0.00}", d.Amount),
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
		public List<TrnReturnModel> GetAllFilter(string filter, int vrId)
		{
			var records = from d in db.TrnReturns
						  where d.VRId == vrId
						  select new TrnReturnModel
						  {
							  Id = d.Id,
							  VRId = d.VRId,
							  VetRecordNumber = d.TrnVetRecord.VetRecordNumber,
							  BranchId = d.BranchId,
							  BranchName = d.MstBranch.Branch,
							  ReturnNumber = d.ReturnNumber,
							  ReturnDate = d.ReturnDate.ToShortDateString(),
							  CustomerId = d.CustomerId,
							  Customer = d.MstArticle.Article,
							  Particulars = d.Particulars,
							  Amount = string.Format("{0:#,0.00}", d.Amount),
							  IsLocked = d.IsLocked,
							  CreatedById = d.CreatedById,
							  CreatedByUsername = d.MstUser.UserName,
							  CreatedDateTime = d.CreatedDateTime,
							  UpdatedById = d.UpdatedById,
							  UpdatedByUsername = d.MstUser1.UserName,
							  UpdatedDateTime = d.UpdatedDateTime
						  };
			return records.Where(d => d.ReturnNumber.ToUpper().Contains(filter.ToUpper()) || d.Particulars.ToUpper().Contains(filter.ToUpper())).ToList();
		}
		public int AddRecord(TrnReturnModel record)
		{
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			if (record != null)
			{
				TrnReturn newRecord = new TrnReturn()
				{
					Id = record.Id,
					VRId = record.VRId,
					BranchId = sysCurrentRepository.GetCurrentSettings().CurrentBranchId,
					ReturnNumber = record.ReturnNumber,
					ReturnDate = Convert.ToDateTime(record.ReturnDate),
					CustomerId = record.CustomerId,
					Particulars = record.Particulars,
					Amount = Convert.ToDecimal(record.Amount),
					IsLocked = record.IsLocked,
					CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					CreatedDateTime = DateTime.Now,
					UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					UpdatedDateTime = DateTime.Now,
				};
				db.TrnReturns.InsertOnSubmit(newRecord);
				db.SubmitChanges();

				return newRecord.Id;
			}
            else
            {
				return 0;
            }
		}
		public void UpdateRecord(TrnReturnModel data)
		{
			var record = (from d in db.TrnReturns where d.Id == data.Id select d).Single();
			if (record != null)
			{
				db.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, record);

				record.ReturnDate = Convert.ToDateTime(data.ReturnDate);
				record.Particulars = data.Particulars;
				record.Amount = Convert.ToDecimal(data.Amount);
				record.IsLocked = true;
				record.UpdatedById = data.UpdatedById;
				record.UpdatedDateTime = data.UpdatedDateTime;
				db.SubmitChanges();

				Receivables receivables = new Receivables();
				receivables.UpdateReceivables(record.VRId);
			}
		}
		public void UpdateIsLocked(int id)
		{
			var record = (from d in db.TrnReturns where d.Id == id select d).Single();
			if (record != null)
			{
				if (record.IsLocked == true)
				{
					record.IsLocked = false;
				}
				db.SubmitChanges();

				Receivables receivables = new Receivables();
				receivables.UpdateReceivables(record.VRId);
			}
		}
		public void DeleteRecord(int id)
		{
			var record = (from d in db.TrnReturns where d.Id == id select d).Single();
			if (record != null)
			{
				db.TrnReturns.DeleteOnSubmit(record);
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
		public string ReturnNumber()
		{
			String code = "0000000001";
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			int currentBranchId = sysCurrentRepository.GetCurrentSettings().CurrentBranchId;
			var lastCode = from d in db.TrnReturns.OrderByDescending(d => d.Id) where d.BranchId == currentBranchId select d;
			if (lastCode.Any())
			{
				Int32 newCode = Convert.ToInt32(lastCode.FirstOrDefault().ReturnNumber) + 1;
				code = FillLeadingZeroes(newCode, 10);
			}
			return code;
		}
	}
}
