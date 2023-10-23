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
    public class TrnSalesInvoiceRepository
    {
		private vetappdbDataContext db = null;
		public TrnSalesInvoiceRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public TrnSalesInvoiceModel Get(int id)
		{
			var record = from d in db.TrnSalesInvoices
						 where d.Id == id
						 select new TrnSalesInvoiceModel
						 {
							 Id = d.Id,
							 VRId = d.VRId,
							 VetRecordNumber = d.TrnVetRecord.VetRecordNumber,
							 BranchId = d.BranchId,
							 BranchName = d.MstBranch.Branch,
							 SINumber = d.SINumber,
							 SIDate = d.SIDate.ToShortDateString(),
							 CustomerId = d.CustomerId,
							 Customer = d.MstArticle.Article,
							 TermId = d.TermId,
							 DocumentReference = d.DocumentReference,
							 ManualSINumber = d.ManualSINumber,
							 Remarks = d.Remarks,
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
		public List<TrnSalesInvoiceModel> GetAll(int vrId)
		{
			var records = from d in db.TrnSalesInvoices
						  where d.VRId == vrId
						  select new TrnSalesInvoiceModel
						  {
							  Id = d.Id,
							  VRId = d.VRId,
							  VetRecordNumber = d.TrnVetRecord.VetRecordNumber,
							  BranchId = d.BranchId,
							  BranchName = d.MstBranch.Branch,
							  SINumber = d.SINumber,
							  SIDate = d.SIDate.ToShortDateString(),
							  CustomerId = d.CustomerId,
							  Customer = d.MstArticle.Article,
							  TermId = d.TermId,
							  DocumentReference = d.DocumentReference,
							  ManualSINumber = d.ManualSINumber,
							  Remarks = d.Remarks,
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
		public List<TrnSalesInvoiceModel> GetAllFilter(string filter, int vrId)
		{
			var records = from d in db.TrnSalesInvoices
						  where d.VRId == vrId
						  select new TrnSalesInvoiceModel
						  {
							  Id = d.Id,
							  VRId = d.VRId,
							  VetRecordNumber = d.TrnVetRecord.VetRecordNumber,
							  BranchId = d.BranchId,
							  BranchName = d.MstBranch.Branch,
							  SINumber = d.SINumber,
							  SIDate = d.SIDate.ToShortDateString(),
							  CustomerId = d.CustomerId,
							  Customer = d.MstArticle.Article,
							  TermId = d.TermId,
							  DocumentReference = d.DocumentReference,
							  ManualSINumber = d.ManualSINumber,
							  Remarks = d.Remarks,
							  Amount = string.Format("{0:#,0.00}", d.Amount),
							  IsLocked = d.IsLocked,
							  CreatedById = d.CreatedById,
							  CreatedByUsername = d.MstUser.UserName,
							  CreatedDateTime = d.CreatedDateTime,
							  UpdatedById = d.UpdatedById,
							  UpdatedByUsername = d.MstUser1.UserName,
							  UpdatedDateTime = d.UpdatedDateTime
						  };
			return records.Where(d => d.SINumber.ToUpper().Contains(filter.ToUpper()) || d.Remarks.ToUpper().Contains(filter.ToUpper())).ToList();
		}
		public int AddRecord(TrnSalesInvoiceModel record)
		{
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			if (record != null)
			{
				TrnSalesInvoice newRecord = new TrnSalesInvoice()
				{
					Id = record.Id,
					VRId = record.VRId,
					BranchId = sysCurrentRepository.GetCurrentSettings().CurrentBranchId,
					SINumber = record.SINumber,
					SIDate = Convert.ToDateTime(record.SIDate),
					CustomerId = record.CustomerId,
					TermId = record.TermId,
					DocumentReference = record.DocumentReference,
					ManualSINumber = record.ManualSINumber,
					Remarks = record.Remarks,
					Amount = Convert.ToDecimal(record.Amount),
					IsLocked = record.IsLocked,
					CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					CreatedDateTime = DateTime.Now,
					UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					UpdatedDateTime = DateTime.Now,
				};
				db.TrnSalesInvoices.InsertOnSubmit(newRecord);
				db.SubmitChanges();

				return newRecord.Id;
			}
            else
            {
				return 0;
            }
		}
		public void UpdateRecord(TrnSalesInvoiceModel data)
		{
			var record = (from d in db.TrnSalesInvoices where d.Id == data.Id select d).Single();
			if (record != null)
			{
				db.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, record);

				record.SIDate = Convert.ToDateTime(data.SIDate);
				record.CustomerId = data.CustomerId;
				record.Remarks = data.Remarks;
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
			var record = (from d in db.TrnSalesInvoices where d.Id == id select d).Single();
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
			var record = (from d in db.TrnSalesInvoices where d.Id == id select d).Single();
			if (record != null)
			{
				db.TrnSalesInvoices.DeleteOnSubmit(record);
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
		public string SalesInvoiceNumber()
		{
			String code = "0000000001";
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			int currentBranchId = sysCurrentRepository.GetCurrentSettings().CurrentBranchId;
			var lastCode = from d in db.TrnSalesInvoices.OrderByDescending(d => d.Id) where d.BranchId == currentBranchId select d;
			if (lastCode.Any())
			{
				Int32 newCode = Convert.ToInt32(lastCode.FirstOrDefault().SINumber) + 1;
				code = FillLeadingZeroes(newCode, 10);
			}
			return code;
		}
	}
}
