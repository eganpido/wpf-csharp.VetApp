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
        public List<TrnVetRecordModel> BillingPerCustomerDetails(int customerId, string startDate, string endDate)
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
        public List<RepSalesBillPerCustomerDetailClinicItemsModel> BillingPerCustomerDetailsClinicItems(int vrId)
        {
            var clinicItems = from d in db.TrnSalesInvoiceItems.OrderBy(a => a.TrnSalesInvoice.SIDate).ThenBy(a => a.TrnSalesInvoice.SINumber)
                              where d.TrnSalesInvoice.IsLocked == true
                              && d.TrnSalesInvoice.VRId == vrId
                              select new RepSalesBillPerCustomerDetailClinicItemsModel
                              {
                                  VRId = d.TrnSalesInvoice.VRId,
                                  SINumber = d.TrnSalesInvoice.SINumber,
                                  SIDate = d.TrnSalesInvoice.SIDate.ToShortDateString(),
                                  ItemDescription = d.MstArticle.Article,
                                  Quantity = string.Format("{0:#,0.00}", d.Quantity),
                                  Amount = string.Format("{0:#,0.00}", d.Amount)
                              };
            return clinicItems.ToList();
        }
        public List<RepSalesBillPerCustomerDetailPaymentsModel> BillingPerCustomerDetailsPayments(int vrId)
        {
            var payments = from d in db.TrnCollections.OrderBy(a => a.ORDate).ThenBy(a => a.ORNumber)
                           where d.IsLocked == true
                           && d.VRId == vrId
                           select new RepSalesBillPerCustomerDetailPaymentsModel
                           {
                               VRId = d.VRId,
                               ORNumber = d.ORNumber,
                               ORDate = d.ORDate.ToShortDateString(),
                               Remarks = d.Particulars,
                               Amount = string.Format("{0:#,0.00}", d.Amount)
                           };
            return payments.ToList();
        }
        public List<MstArticleModel> CustomerList(int customerId)
        {
            if (customerId != 0)
            {
                var customers = from d in db.MstArticles
                                where d.ArticleTypeId == 2
                                && d.IsLocked == true
                                && d.Id == customerId
                                select new MstArticleModel
                                {
                                    Id = d.Id,
                                    Article = d.Article,
                                    Address = d.Address,
                                    ContactNumber = d.ContactNumber,
                                };

                return customers.ToList();
            }
            else
            {
                var customers = from d in db.MstArticles
                                where d.ArticleTypeId == 2
                                && d.IsLocked == true
                                select new MstArticleModel
                                {
                                    Id = d.Id,
                                    Article = d.Article,
                                    Address = d.Address,
                                    ContactNumber = d.ContactNumber,
                                };

                return customers.ToList();
            }
        }
        public List<MstArticlePetModel> CustomerPetList(int customerId)
        {
            var pets = from d in db.MstArticlePets
                       where d.CustomerId == customerId
                       && d.IsLocked == true
                       select new MstArticlePetModel
                       {
                           Id = d.Id,
                           CustomerId = d.CustomerId,
                           PetName = d.PetName,
                           Species = d.Species,
                           Breed = d.Breed,
                           DateOfBirth = d.DateOfBirth.ToString() != null ? Convert.ToDateTime(d.DateOfBirth.ToString()).ToShortDateString() : null,
                           Gender = d.Gender,
                       };

            return pets.ToList();
        }
        public List<RepSalesBillingItemsPerCategoryModel> BillingItemsPerCategory(string startDate, string endDate)
        {
            var invoiceItems = from d in db.TrnSalesInvoiceItems
                               where d.TrnSalesInvoice.IsLocked == true
                                && d.TrnSalesInvoice.SIDate >= Convert.ToDateTime(startDate)
                                && d.TrnSalesInvoice.SIDate <= Convert.ToDateTime(endDate)
                               select new RepSalesBillingItemsPerCategoryModel
                               {
                                   Id = d.Id,
                                   SIId = d.SIId,
                                   ItemId = d.ItemId,
                                   Barcode = d.MstArticle.ManualArticleCode,
                                   ItemDescription = d.MstArticle.Article,
                                   Category = d.MstArticle.Category,
                                   Quantity = string.Format("{0:#,0.00}", d.Quantity),
                                   Amount = string.Format("{0:#,0.00}", d.Amount)
                               };
            return invoiceItems.ToList();
        }
    }
}
