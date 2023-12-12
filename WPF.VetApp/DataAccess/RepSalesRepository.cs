using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class RepSalesRepository
    {
        private vetappdbDataContext db = null;
        public RepSalesRepository()
        {
            db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
        }
        public List<TrnVetRecordModel> BillingPerCustomerSummary(int customerId, string startDate, string endDate)
        {
            if (customerId != 0)
            {
                var records = from d in db.TrnVetRecords
                              where d.VetRecordDate >= Convert.ToDateTime(startDate)
                              && d.VetRecordDate <= Convert.ToDateTime(endDate)
                              && d.CustomerId == customerId
                              && d.IsLocked == true
                              select new TrnVetRecordModel
                              {
                                  Id = d.Id,
                                  BranchId = d.BranchId,
                                  BranchName = d.MstBranch.Branch,
                                  VetRecordNumber = d.VetRecordNumber,
                                  VetRecordDate = d.VetRecordDate.ToShortDateString(),
                                  CustomerId = d.CustomerId,
                                  Customer = d.MstArticle.Article,
                                  ContactNumber = d.MstArticle.ContactNumber,
                                  Address = d.MstArticle.Address,
                                  PetId = d.PetId,
                                  PetName = d.MstArticlePet.PetName,
                                  Weight = string.Format("{0:#,0.00}", d.Weight),
                                  Temperature = string.Format("{0:#,0.00}", d.Temperature),
                                  Note = d.Note,
                                  DoctorNotes = d.DoctorNotes,
                                  Diagnosis = d.Diagnosis,
                                  DoctorId = d.DoctorId,
                                  Doctor = d.MstDoctor.DoctorName,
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
                                  BalanceAmount = string.Format("{0:#,0.00}", d.BalanceAmount)
                              };
                return records.ToList();
            }
            else
            {
                var records = from d in db.TrnVetRecords
                              where d.VetRecordDate >= Convert.ToDateTime(startDate)
                              && d.VetRecordDate <= Convert.ToDateTime(endDate)
                              && d.IsLocked == true
                              select new TrnVetRecordModel
                              {
                                  Id = d.Id,
                                  BranchId = d.BranchId,
                                  BranchName = d.MstBranch.Branch,
                                  VetRecordNumber = d.VetRecordNumber,
                                  VetRecordDate = d.VetRecordDate.ToShortDateString(),
                                  CustomerId = d.CustomerId,
                                  Customer = d.MstArticle.Article,
                                  ContactNumber = d.MstArticle.ContactNumber,
                                  Address = d.MstArticle.Address,
                                  PetId = d.PetId,
                                  PetName = d.MstArticlePet.PetName,
                                  Weight = string.Format("{0:#,0.00}", d.Weight),
                                  Temperature = string.Format("{0:#,0.00}", d.Temperature),
                                  Note = d.Note,
                                  DoctorNotes = d.DoctorNotes,
                                  Diagnosis = d.Diagnosis,
                                  DoctorId = d.DoctorId,
                                  Doctor = d.MstDoctor.DoctorName,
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
                                  BalanceAmount = string.Format("{0:#,0.00}", d.BalanceAmount)
                              };
                return records.ToList();
            }
        }
    }
}
