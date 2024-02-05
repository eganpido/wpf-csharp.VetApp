using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class TrnVetRecordRepository
    {
        private vetappdbDataContext db = null;
        public TrnVetRecordRepository()
        {
            db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
        }
        public TrnVetRecordModel Get(int id)
        {
            var record = from d in db.TrnVetRecords
                         where d.Id == id
                         select new TrnVetRecordModel
                         {
                             Id = d.Id,
                             BranchId = d.BranchId,
                             BranchName = d.MstBranch.Branch,
                             VetRecordNumber = d.VetRecordNumber,
                             VetRecordDate = d.VetRecordDate.ToShortDateString(),
                             CustomerId = d.CustomerId,
                             Customer = d.MstArticle.Article,
                             Address = d.MstArticle.Address,
                             ContactNumber = d.MstArticle.ContactNumber,
                             PetId = d.PetId,
                             PetName = d.MstArticlePet.PetName,
                             Weight = string.Format("{0:#,0.00}", d.Weight),
                             Temperature = string.Format("{0:#,0.00}", d.Temperature),
                             Note = d.Note,
                             DoctorNotes = d.DoctorNotes,
                             Diagnosis = d.Diagnosis,
                             AssignedVetId = d.AssignedVetId,
                             AssignedVet = d.MstUser2.FullName,
                             IsPrinted = d.IsPrinted,
                             IsLocked = d.IsLocked,
                             CreatedById = d.CreatedById,
                             CreatedByUsername = d.MstUser.UserName,
                             CreatedDateTime = d.CreatedDateTime,
                             UpdatedById = d.UpdatedById,
                             UpdatedByUsername = d.MstUser1.UserName,
                             UpdatedDateTime = d.UpdatedDateTime,
                             BilledAmount = string.Format("{0:#,0.00}", d.BilledAmount),
                             PaidAmount = string.Format("{0:#,0.00}", d.PaidAmount),
                             ReturnAmount = string.Format("{0:#,0.00}", d.ReturnAmount),
                             BalanceAmount = string.Format("{0:#,0.00}", d.BalanceAmount),
                             ReturnOn = d.ReturnOn,
                             DoctorId = d.DoctorId,
                             Doctor = d.MstDoctor.DoctorName
                         };
            return record.Single();
        }
        public List<TrnVetRecordModel> GetAll(string startDate, string endDate)
        {
            var records = from d in db.TrnVetRecords
                          where d.VetRecordDate >= Convert.ToDateTime(startDate)
                          && d.VetRecordDate <= Convert.ToDateTime(endDate)
                          select new TrnVetRecordModel
                          {
                              Id = d.Id,
                              BranchId = d.BranchId,
                              BranchName = d.MstBranch.Branch,
                              VetRecordNumber = d.VetRecordNumber,
                              VetRecordDate = d.VetRecordDate.ToShortDateString(),
                              CustomerId = d.CustomerId,
                              Customer = d.MstArticle.Article,
                              PetId = d.PetId,
                              PetName = d.MstArticlePet.PetName,
                              Weight = string.Format("{0:#,0.00}", d.Weight),
                              Temperature = string.Format("{0:#,0.00}", d.Temperature),
                              Note = d.Note,
                              DoctorNotes = d.DoctorNotes,
                              Diagnosis = d.Diagnosis,
                              AssignedVetId = d.AssignedVetId,
                              AssignedVet = d.MstUser2.FullName,
                              IsPrinted = d.IsPrinted,
                              IsLocked = d.IsLocked,
                              CreatedById = d.CreatedById,
                              CreatedByUsername = d.MstUser.UserName,
                              CreatedDateTime = d.CreatedDateTime,
                              UpdatedById = d.UpdatedById,
                              UpdatedByUsername = d.MstUser1.UserName,
                              UpdatedDateTime = d.UpdatedDateTime,
                              BilledAmount = string.Format("{0:#,0.00}", d.BilledAmount),
                              PaidAmount = string.Format("{0:#,0.00}", d.PaidAmount),
                              ReturnAmount = string.Format("{0:#,0.00}", d.ReturnAmount),
                              BalanceAmount = string.Format("{0:#,0.00}", d.BalanceAmount),
                          };
            return records.ToList();
        }
        public List<TrnVetRecordModel> GetAllFilter(string filter, string startDate, string endDate)
        {
            var records = from d in db.TrnVetRecords
                          where d.VetRecordDate >= Convert.ToDateTime(startDate)
                          && d.VetRecordDate <= Convert.ToDateTime(endDate)
                          select new TrnVetRecordModel
                          {
                              Id = d.Id,
                              BranchId = d.BranchId,
                              BranchName = d.MstBranch.Branch,
                              VetRecordNumber = d.VetRecordNumber,
                              VetRecordDate = d.VetRecordDate.ToShortDateString(),
                              CustomerId = d.CustomerId,
                              Customer = d.MstArticle.Article,
                              PetId = d.PetId,
                              PetName = d.MstArticlePet.PetName,
                              Weight = string.Format("{0:#,0.00}", d.Weight),
                              Temperature = string.Format("{0:#,0.00}", d.Temperature),
                              Note = d.Note,
                              DoctorNotes = d.DoctorNotes,
                              Diagnosis = d.Diagnosis,
                              AssignedVetId = d.AssignedVetId,
                              AssignedVet = d.MstUser2.FullName,
                              IsPrinted = d.IsPrinted,
                              IsLocked = d.IsLocked,
                              CreatedById = d.CreatedById,
                              CreatedByUsername = d.MstUser.UserName,
                              CreatedDateTime = d.CreatedDateTime,
                              UpdatedById = d.UpdatedById,
                              UpdatedByUsername = d.MstUser1.UserName,
                              UpdatedDateTime = d.UpdatedDateTime,
                              BilledAmount = string.Format("{0:#,0.00}", d.BilledAmount),
                              PaidAmount = string.Format("{0:#,0.00}", d.PaidAmount),
                              ReturnAmount = string.Format("{0:#,0.00}", d.ReturnAmount),
                              BalanceAmount = string.Format("{0:#,0.00}", d.BalanceAmount),
                          };
            return records.Where(d => d.VetRecordNumber.ToUpper().Contains(filter.ToUpper()) || d.Customer.ToUpper().Contains(filter.ToUpper()) || d.PetName.ToUpper().Contains(filter.ToUpper())).ToList();
        }
        public int AddRecord(TrnVetRecordModel record)
        {
            SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
            if (record != null)
            {
                TrnVetRecord newRecord = new TrnVetRecord()
                {
                    BranchId = sysCurrentRepository.GetCurrentSettings().CurrentBranchId,
                    VetRecordNumber = record.VetRecordNumber,
                    VetRecordDate = Convert.ToDateTime(record.VetRecordDate),
                    CustomerId = record.CustomerId,
                    PetId = record.PetId,
                    Weight = Convert.ToDecimal(record.Weight),
                    Temperature = Convert.ToDecimal(record.Temperature),
                    Note = record.Note,
                    DoctorNotes = record.DoctorNotes,
                    Diagnosis = record.Diagnosis,
                    AssignedVetId = record.AssignedVetId,
                    IsPrinted = record.IsPrinted,
                    IsLocked = true,
                    CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    CreatedDateTime = DateTime.Now,
                    UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
                    UpdatedDateTime = DateTime.Now,
                    BilledAmount = 0,
                    PaidAmount = 0,
                    ReturnAmount = 0,
                    BalanceAmount = 0,
                };
                db.TrnVetRecords.InsertOnSubmit(newRecord);
                db.SubmitChanges();

                return newRecord.Id;
            }
            else
            {
                return 0;
            }
        }
        public void UpdateRecord(TrnVetRecordModel data)
        {
            var record = (from d in db.TrnVetRecords where d.Id == data.Id select d).Single();
            if (record != null)
            {
                record.VetRecordNumber = data.VetRecordNumber;
                record.VetRecordDate = Convert.ToDateTime(data.VetRecordDate);
                record.CustomerId = data.CustomerId;
                record.PetId = data.PetId;
                record.Weight = Convert.ToDecimal(data.Weight);
                record.Temperature = Convert.ToDecimal(data.Temperature);
                record.Note = data.Note;
                record.DoctorNotes = data.DoctorNotes;
                record.Diagnosis = data.Diagnosis;
                record.AssignedVetId = data.AssignedVetId;
                record.IsPrinted = data.IsPrinted;
                record.IsLocked = true;
                record.UpdatedById = data.UpdatedById;
                record.UpdatedDateTime = DateTime.Now;
                db.SubmitChanges();
            }
        }
        public void UpdateRecordReturnDateDoctor(TrnVetRecordModel data)
        {
            var record = (from d in db.TrnVetRecords where d.Id == data.Id select d).Single();
            if (record != null)
            {
                record.ReturnOn = data.ReturnOn;
                record.DoctorId = data.DoctorId;
                db.SubmitChanges();
            }
        }
        public void UpdateIsLocked(int id)
        {
            var record = (from d in db.TrnVetRecords where d.Id == id select d).Single();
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
            var record = (from d in db.TrnVetRecords where d.Id == id select d).Single();
            if (record != null)
            {
                db.TrnVetRecords.DeleteOnSubmit(record);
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
        public string VetRecordNumber()
        {
            String code = "0000000001";
            SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
            int currentBranchId = sysCurrentRepository.GetCurrentSettings().CurrentBranchId;
            var lastCode = from d in db.TrnVetRecords.OrderByDescending(d => d.Id) where d.BranchId == currentBranchId select d;
            if (lastCode.Any())
            {
                Int32 newCode = Convert.ToInt32(lastCode.FirstOrDefault().VetRecordNumber) + 1;
                code = FillLeadingZeroes(newCode, 10);
            }
            return code;
        }
        public bool CheckCustomerIsLocked(int customerId)
        {
            var customer = (from d in db.MstArticles where d.Id == customerId select d).Single();
            return customer.IsLocked;
        }
    }
}
