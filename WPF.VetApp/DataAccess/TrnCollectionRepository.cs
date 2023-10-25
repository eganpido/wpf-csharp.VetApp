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
    public class TrnCollectionRepository
    {
		private vetappdbDataContext db = null;
		public TrnCollectionRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public TrnCollectionModel Get(int id)
		{
			var record = from d in db.TrnCollections
						 where d.Id == id
						 select new TrnCollectionModel
						 {
							 Id = d.Id,
							 BranchId = d.BranchId,
							 BranchName = d.MstBranch.Branch,
							 VRId = d.VRId,
							 VetRecordNumber = d.TrnVetRecord.VetRecordNumber,
							 ORNumber = d.ORNumber,
							 ORDate = d.ORDate.ToShortDateString(),
							 CustomerId = d.CustomerId,
							 Customer = d.MstArticle.Article,
							 Particulars = d.Particulars,
							 ManualORNumber = d.ManualORNumber,
							 BalanceAmount = string.Format("{0:#,0.00}", d.BalanceAmount),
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
		public List<TrnCollectionModel> GetAll(int vrId)
		{
			var records = from d in db.TrnCollections
						  where d.VRId == vrId
						  select new TrnCollectionModel
						  {
							  Id = d.Id,
							  BranchId = d.BranchId,
							  BranchName = d.MstBranch.Branch,
							  VRId = d.VRId,
							  VetRecordNumber = d.TrnVetRecord.VetRecordNumber,
							  ORNumber = d.ORNumber,
							  ORDate = d.ORDate.ToShortDateString(),
							  CustomerId = d.CustomerId,
							  Customer = d.MstArticle.Article,
							  Particulars = d.Particulars,
							  ManualORNumber = d.ManualORNumber,
							  BalanceAmount = string.Format("{0:#,0.00}", d.BalanceAmount),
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
		public List<TrnCollectionModel> GetAllFilter(string filter, int vrId)
		{
			var records = from d in db.TrnCollections
						  where d.VRId == vrId
						  select new TrnCollectionModel
						  {
							  Id = d.Id,
							  BranchId = d.BranchId,
							  BranchName = d.MstBranch.Branch,
							  VRId = d.VRId,
							  VetRecordNumber = d.TrnVetRecord.VetRecordNumber,
							  ORNumber = d.ORNumber,
							  ORDate = d.ORDate.ToShortDateString(),
							  CustomerId = d.CustomerId,
							  Customer = d.MstArticle.Article,
							  Particulars = d.Particulars,
							  ManualORNumber = d.ManualORNumber,
							  BalanceAmount = string.Format("{0:#,0.00}", d.BalanceAmount),
							  Amount = string.Format("{0:#,0.00}", d.Amount),
							  IsLocked = d.IsLocked,
							  CreatedById = d.CreatedById,
							  CreatedByUsername = d.MstUser.UserName,
							  CreatedDateTime = d.CreatedDateTime,
							  UpdatedById = d.UpdatedById,
							  UpdatedByUsername = d.MstUser1.UserName,
							  UpdatedDateTime = d.UpdatedDateTime
						  };
			return records.Where(d => d.ORNumber.ToUpper().Contains(filter.ToUpper()) || d.Particulars.ToUpper().Contains(filter.ToUpper())).ToList();
		}
		public int AddRecord(TrnCollectionModel record)
		{
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			if (record != null)
			{
				TrnCollection newRecord = new TrnCollection()
				{
					Id = record.Id,
					BranchId = sysCurrentRepository.GetCurrentSettings().CurrentBranchId,
					VRId = record.VRId,
					ORNumber = record.ORNumber,
					ORDate = Convert.ToDateTime(record.ORDate),
					CustomerId = record.CustomerId,
					Particulars = record.Particulars,
					ManualORNumber = record.ManualORNumber,
					BalanceAmount = Convert.ToDecimal(record.BalanceAmount),
					Amount = Convert.ToDecimal(record.Amount),
					IsLocked = record.IsLocked,
					CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					CreatedDateTime = DateTime.Now,
					UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					UpdatedDateTime = DateTime.Now,
				};
				db.TrnCollections.InsertOnSubmit(newRecord);
				db.SubmitChanges();

				return newRecord.Id;
			}
            else
            {
				return 0;
            }
		}
		public void UpdateRecord(TrnCollectionModel data)
		{
			var record = (from d in db.TrnCollections where d.Id == data.Id select d).Single();
			if (record != null)
			{
				db.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, record);
				record.ORDate = Convert.ToDateTime(data.ORDate);
				record.CustomerId = data.CustomerId;
				record.Particulars = data.Particulars;
				record.ManualORNumber = data.ManualORNumber;
				record.BalanceAmount = Convert.ToDecimal(data.BalanceAmount);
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
			var record = (from d in db.TrnCollections where d.Id == id select d).Single();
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
			var record = (from d in db.TrnCollections where d.Id == id select d).Single();
			if (record != null)
			{
				db.TrnCollections.DeleteOnSubmit(record);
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
		public string CollectionNumber()
		{
			String code = "0000000001";
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			int currentBranchId = sysCurrentRepository.GetCurrentSettings().CurrentBranchId;
			var lastCode = from d in db.TrnCollections.OrderByDescending(d => d.Id) where d.BranchId == currentBranchId select d;
			if (lastCode.Any())
			{
				Int32 newCode = Convert.ToInt32(lastCode.FirstOrDefault().ORNumber) + 1;
				code = FillLeadingZeroes(newCode, 10);
			}
			return code;
		}
		public decimal BalanceAmount(int vrId)
        {
			var vetRecord = (from d in db.TrnVetRecords where d.Id == vrId select d).Single();
			decimal balance = 0;
			if(vetRecord != null)
            {
				balance = vetRecord.BalanceAmount;
            }
            else
            {
				balance = 0;
            }

			return balance;
        }
	}
}
