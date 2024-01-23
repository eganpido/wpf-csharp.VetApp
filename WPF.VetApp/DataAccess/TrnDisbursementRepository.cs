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
    public class TrnDisbursementRepository
    {
        private vetappdbDataContext db = null;
        public TrnDisbursementRepository()
        {
            db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
        }
        public TrnDisbursementModel Get(int id)
        {
            var record = from d in db.TrnDisbursements
                         where d.Id == id
                         select new TrnDisbursementModel
                         {
                             Id = d.Id,
                             DisbursementNumber = d.DisbursementNumber,
                             DisbursementDate = d.DisbursementDate.ToShortDateString(),
                             BranchId = d.BranchId,
                             BranchName = d.MstBranch.Branch,
                             ArticleId = d.ArticleId,
                             Article = d.MstArticle.Article,
                             PayTypeId = d.PayTypeId,
                             PayType = d.MstPayType.PayType,
                             DisbursementType = d.DisbursementType,
                             Remarks = d.Remarks,
                             Amount = string.Format("{0:#,0.00}", d.Amount),
                             Amount1000 = string.Format("{0:#,0}", d.Amount1000),
                             Amount500 = string.Format("{0:#,0}", d.Amount500),
                             Amount200 = string.Format("{0:#,0}", d.Amount200),
                             Amount100 = string.Format("{0:#,0}", d.Amount100),
                             Amount50 = string.Format("{0:#,0}", d.Amount50),
                             Amount20 = string.Format("{0:#,0}", d.Amount20),
                             Amount10 = string.Format("{0:#,0}", d.Amount10),
                             Amount5 = string.Format("{0:#,0}", d.Amount5),
                             Amount1 = string.Format("{0:#,0}", d.Amount1),
                             Amount025 = string.Format("{0:#,0}", d.Amount025),
                             Amount010 = string.Format("{0:#,0}", d.Amount010),
                             Amount005 = string.Format("{0:#,0}", d.Amount005),
                             Amount001 = string.Format("{0:#,0}", d.Amount001),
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
        public List<TrnDisbursementModel> GetAll(string startDate, string endDate)
        {
            var records = from d in db.TrnDisbursements
                          where d.DisbursementDate >= Convert.ToDateTime(startDate)
                          && d.DisbursementDate <= Convert.ToDateTime(endDate)
                          select new TrnDisbursementModel
                          {
                              Id = d.Id,
                              DisbursementNumber = d.DisbursementNumber,
                              DisbursementDate = d.DisbursementDate.ToShortDateString(),
                              BranchId = d.BranchId,
                              BranchName = d.MstBranch.Branch,
                              ArticleId = d.ArticleId,
                              Article = d.MstArticle.Article,
                              PayTypeId = d.PayTypeId,
                              PayType = d.MstPayType.PayType,
                              DisbursementType = d.DisbursementType,
                              Remarks = d.Remarks,
                              Amount = string.Format("{0:#,0.00}", d.Amount),
                              Amount1000 = string.Format("{0:#,0}", d.Amount1000),
                              Amount500 = string.Format("{0:#,0}", d.Amount500),
                              Amount200 = string.Format("{0:#,0}", d.Amount200),
                              Amount100 = string.Format("{0:#,0}", d.Amount100),
                              Amount50 = string.Format("{0:#,0}", d.Amount50),
                              Amount20 = string.Format("{0:#,0}", d.Amount20),
                              Amount10 = string.Format("{0:#,0}", d.Amount10),
                              Amount5 = string.Format("{0:#,0}", d.Amount5),
                              Amount1 = string.Format("{0:#,0}", d.Amount1),
                              Amount025 = string.Format("{0:#,0}", d.Amount025),
                              Amount010 = string.Format("{0:#,0}", d.Amount010),
                              Amount005 = string.Format("{0:#,0}", d.Amount005),
                              Amount001 = string.Format("{0:#,0}", d.Amount001),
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
        public List<TrnDisbursementModel> GetAllFilter(string filter, string startDate, string endDate)
        {
            var records = from d in db.TrnDisbursements
                          where d.DisbursementDate >= Convert.ToDateTime(startDate)
                          && d.DisbursementDate <= Convert.ToDateTime(endDate)
                          select new TrnDisbursementModel
                          {
                              Id = d.Id,
                              DisbursementNumber = d.DisbursementNumber,
                              DisbursementDate = d.DisbursementDate.ToShortDateString(),
                              BranchId = d.BranchId,
                              BranchName = d.MstBranch.Branch,
                              ArticleId = d.ArticleId,
                              Article = d.MstArticle.Article,
                              PayTypeId = d.PayTypeId,
                              PayType = d.MstPayType.PayType,
                              DisbursementType = d.DisbursementType,
                              Remarks = d.Remarks,
                              Amount = string.Format("{0:#,0.00}", d.Amount),
                              Amount1000 = string.Format("{0:#,0}", d.Amount1000),
                              Amount500 = string.Format("{0:#,0}", d.Amount500),
                              Amount200 = string.Format("{0:#,0}", d.Amount200),
                              Amount100 = string.Format("{0:#,0}", d.Amount100),
                              Amount50 = string.Format("{0:#,0}", d.Amount50),
                              Amount20 = string.Format("{0:#,0}", d.Amount20),
                              Amount10 = string.Format("{0:#,0}", d.Amount10),
                              Amount5 = string.Format("{0:#,0}", d.Amount5),
                              Amount1 = string.Format("{0:#,0}", d.Amount1),
                              Amount025 = string.Format("{0:#,0}", d.Amount025),
                              Amount010 = string.Format("{0:#,0}", d.Amount010),
                              Amount005 = string.Format("{0:#,0}", d.Amount005),
                              Amount001 = string.Format("{0:#,0}", d.Amount001),
                              IsLocked = d.IsLocked,
                              CreatedById = d.CreatedById,
                              CreatedByUsername = d.MstUser.UserName,
                              CreatedDateTime = d.CreatedDateTime,
                              UpdatedById = d.UpdatedById,
                              UpdatedByUsername = d.MstUser1.UserName,
                              UpdatedDateTime = d.UpdatedDateTime
                          };
            return records.Where(d => d.DisbursementNumber.ToUpper().Contains(filter.ToUpper()) || d.Article.ToUpper().Contains(filter.ToUpper())).ToList();
        }
        public List<TrnDisbursementModel> GetAllCashInOut(string disbursementDate, int disbursementId, int branchId)
        {
            var records = from d in db.TrnDisbursements
                          where d.DisbursementDate == Convert.ToDateTime(disbursementDate)
                          && d.BranchId == branchId
                          && d.Id != disbursementId
                          select new TrnDisbursementModel
                          {
                              Id = d.Id,
                              Amount = string.Format("{0:#,0}", d.Amount)
                          };
            return records.ToList();
        }
        public List<TrnCollectionLineModel> GetAllCollectionExceptCash(string disbursementDate)
        {
            var records = from d in db.TrnCollectionLines
                          where d.TrnCollection.ORDate == Convert.ToDateTime(disbursementDate)
                          && d.PayTypeId != 1
                          select new TrnCollectionLineModel
                          {
                              Id = d.Id,
                              ORId = d.ORId,
                              Particulars = d.Particulars,
                              ReceivedAmount = string.Format("{0:#,0.00}", d.ReceivedAmount),
                              ChangeAmount = string.Format("{0:#,0.00}", d.ChangeAmount),
                              Amount = string.Format("{0:#,0.00}", d.Amount),
                              PayTypeId = d.PayTypeId,
                              PayType = d.MstPayType.PayType,
                              CheckNumber = d.CheckNumber,
                              CheckDate = d.CheckDate.ToShortDateString(),
                              CheckBank = d.CheckBank
                          };
            return records.ToList();
        }
        public int AddRecord(TrnDisbursementModel record)
        {
            SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
            if (record != null)
            {
                TrnDisbursement newRecord = new TrnDisbursement()
                {
                    Id = record.Id,
                    DisbursementNumber = record.DisbursementNumber,
                    DisbursementDate = Convert.ToDateTime(record.DisbursementDate),
                    BranchId = sysCurrentRepository.GetCurrentSettings().CurrentBranchId,
                    ArticleId = record.ArticleId,
                    PayTypeId = record.PayTypeId,
                    DisbursementType = record.DisbursementType,
                    Amount = Convert.ToDecimal(record.Amount),
                    Remarks = record.Remarks,
                    Amount1000 = Convert.ToInt32(record.Amount1000),
                    Amount500 = Convert.ToInt32(record.Amount500),
                    Amount200 = Convert.ToInt32(record.Amount200),
                    Amount100 = Convert.ToInt32(record.Amount100),
                    Amount50 = Convert.ToInt32(record.Amount50),
                    Amount20 = Convert.ToInt32(record.Amount20),
                    Amount10 = Convert.ToInt32(record.Amount10),
                    Amount5 = Convert.ToInt32(record.Amount5),
                    Amount1 = Convert.ToInt32(record.Amount1),
                    Amount025 = Convert.ToInt32(record.Amount025),
                    Amount010 = Convert.ToInt32(record.Amount010),
                    Amount005 = Convert.ToInt32(record.Amount005),
                    Amount001 = Convert.ToInt32(record.Amount001),
                    IsLocked = record.IsLocked,
                    CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    CreatedDateTime = DateTime.Now,
                    UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    UpdatedDateTime = DateTime.Now,
                };
                db.TrnDisbursements.InsertOnSubmit(newRecord);
                db.SubmitChanges();

                return newRecord.Id;
            }
            else
            {
                return 0;
            }
        }
        public void UpdateRecord(TrnDisbursementModel data)
        {
            var record = (from d in db.TrnDisbursements where d.Id == data.Id select d).Single();
            if (record != null)
            {
                db.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, record);

                record.DisbursementDate = Convert.ToDateTime(data.DisbursementDate);
                record.ArticleId = data.ArticleId;
                record.PayTypeId = data.PayTypeId;
                record.DisbursementType = data.DisbursementType;
                record.Remarks = data.Remarks;
                record.Amount = Convert.ToDecimal(data.Amount);
                record.Amount1000 = Convert.ToInt32(data.Amount1000);
                record.Amount500 = Convert.ToInt32(data.Amount500);
                record.Amount200 = Convert.ToInt32(data.Amount200);
                record.Amount100 = Convert.ToInt32(data.Amount100);
                record.Amount50 = Convert.ToInt32(data.Amount50);
                record.Amount20 = Convert.ToInt32(data.Amount20);
                record.Amount10 = Convert.ToInt32(data.Amount10);
                record.Amount5 = Convert.ToInt32(data.Amount5);
                record.Amount1 = Convert.ToInt32(data.Amount1);
                record.Amount025 = Convert.ToInt32(data.Amount025);
                record.Amount010 = Convert.ToInt32(data.Amount010);
                record.Amount005 = Convert.ToInt32(data.Amount005);
                record.Amount001 = Convert.ToInt32(data.Amount001);
                record.IsLocked = true;
                record.UpdatedById = data.UpdatedById;
                record.UpdatedDateTime = data.UpdatedDateTime;
                db.SubmitChanges();
            }
        }
        public void UpdateIsLocked(int id)
        {
            var record = (from d in db.TrnDisbursements where d.Id == id select d).Single();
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
            var record = (from d in db.TrnDisbursements where d.Id == id select d).Single();
            if (record != null)
            {
                db.TrnDisbursements.DeleteOnSubmit(record);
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
        public string DisbursementNumber()
        {
            String code = "0000000001";
            SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
            int currentBranchId = sysCurrentRepository.GetCurrentSettings().CurrentBranchId;
            var lastCode = from d in db.TrnDisbursements.OrderByDescending(d => d.Id) where d.BranchId == currentBranchId select d;
            if (lastCode.Any())
            {
                Int32 newCode = Convert.ToInt32(lastCode.FirstOrDefault().DisbursementNumber) + 1;
                code = FillLeadingZeroes(newCode, 10);
            }
            return code;
        }
        public List<TrnCollectionLineModel> GetPaymentsGroupByPayType(string remittanceDate)
        {
            var records = from d in db.TrnCollectionLines
                          where d.TrnCollection.ORDate == Convert.ToDateTime(remittanceDate)
                          group d by new
                          {
                              d.PayTypeId,
                              d.MstPayType.PayType
                          }
                          into g
                          select new TrnCollectionLineModel
                          {
                              PayTypeId = g.Key.PayTypeId,
                              PayType = g.Key.PayType,
                              Amount = string.Format("{0:#,0.00}", g.Sum(a => a.Amount)),
                          };
            return records.ToList();
        }
    }
}
