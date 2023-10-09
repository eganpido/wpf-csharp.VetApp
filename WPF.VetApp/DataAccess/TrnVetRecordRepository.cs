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
		private fmisdbDataContext db = null;
		public TrnVetRecordRepository()
		{
			db = new fmisdbDataContext();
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
							 PetId = d.PetId,
							 PetName = d.MstArticlePet.PetName,
							 Weight = d.Weight,
							 Temperature = d.Temperature,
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
							 UpdatedDateTime = d.UpdatedDateTime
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
							  Weight = d.Weight,
							  Temperature = d.Temperature,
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
							  UpdatedDateTime = d.UpdatedDateTime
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
							  Weight = d.Weight,
							  Temperature = d.Temperature,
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
							  UpdatedDateTime = d.UpdatedDateTime
						  };
			return records.Where(d => d.VetRecordNumber.ToUpper().Contains(filter.ToUpper()) || d.Customer.ToUpper().Contains(filter.ToUpper()) || d.PetName.ToUpper().Contains(filter.ToUpper())).ToList();
		}
		public void AddRecord(TrnVetRecordModel record)
		{
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			if (record != null)
			{
				TrnVetRecord newRecord = new TrnVetRecord()
				{
					Id = record.Id,
					BranchId = sysCurrentRepository.GetCurrentSettings().CurrentBranchId,
					VetRecordNumber = record.VetRecordNumber,
					VetRecordDate = Convert.ToDateTime(record.VetRecordDate),
					CustomerId = record.CustomerId,
					PetId = record.PetId,
					Weight = record.Weight,
					Temperature = record.Temperature,
					Note = record.Note,
					DoctorNotes = record.DoctorNotes,
					Diagnosis = record.Diagnosis,
					DoctorId = record.DoctorId,
					IsPrinted = false,
					IsLocked = true,
					CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					CreatedDateTime = DateTime.Now,
					UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					UpdatedDateTime = DateTime.Now,
				};
				db.TrnVetRecords.InsertOnSubmit(newRecord);
				db.SubmitChanges();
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
				record.Weight = data.Weight;
				record.Temperature = data.Temperature;
				record.Note = data.Note;
				record.DoctorNotes = data.DoctorNotes;
				record.Diagnosis = data.Diagnosis;
				record.DoctorId = data.DoctorId;
				record.IsPrinted = false;
				record.IsLocked = true;
				record.UpdatedById = data.UpdatedById;
				record.UpdatedDateTime = DateTime.Now;
				db.SubmitChanges();
			}
		}
		public void UpdateIsLocked(int id)
		{
			var record = (from d in db.MstAccountCategories where d.Id == id select d).Single();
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
			var record = (from d in db.MstAccountCategories where d.Id == id select d).Single();
			if (record != null)
			{
				db.MstAccountCategories.DeleteOnSubmit(record);
				db.SubmitChanges();
			}
		}
	}
}
