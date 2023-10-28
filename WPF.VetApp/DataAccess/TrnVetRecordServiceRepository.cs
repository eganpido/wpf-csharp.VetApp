using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class TrnVetRecordServiceRepository
    {
		private vetappdbDataContext db = null;
		public TrnVetRecordServiceRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public TrnVetRecordServiceModel Get(int id)
		{
			var record = from d in db.TrnVetRecordServices
						 where d.Id == id
						 select new TrnVetRecordServiceModel
						 {
							 Id = d.Id,
							 VRId = d.VRId,
							 VetRecordNumber = d.TrnVetRecord.VetRecordNumber,
							 ServiceDate = d.ServiceDate.ToShortDateString(),
							 Customer = d.TrnVetRecord.MstArticle.Article,
							 ContactNumber = d.TrnVetRecord.MstArticle.ContactNumber,
							 PetName = d.TrnVetRecord.MstArticlePet.PetName,
							 Activity = d.Activity,
							 ScheduleDate = d.ScheduleDate.ToShortDateString(),
							 CreatedById = d.CreatedById,
							 CreatedByUsername = d.MstUser.UserName,
							 CreatedDateTime = d.CreatedDateTime,
							 UpdatedById = d.UpdatedById,
							 UpdatedByUsername = d.MstUser1.UserName,
							 UpdatedDateTime = d.UpdatedDateTime
						 };
			return record.Single();
		}
		public List<TrnVetRecordServiceModel> GetAll(int vrId)
		{
			var records = from d in db.TrnVetRecordServices
						  where d.VRId == vrId
						  select new TrnVetRecordServiceModel
						  {
							  Id = d.Id,
							  ServiceDate = d.ServiceDate.ToShortDateString(),
							  Activity = d.Activity,
							  ScheduleDate = d.ScheduleDate.ToShortDateString(),
							  CreatedById = d.CreatedById,
							  CreatedByUsername = d.MstUser.UserName,
							  CreatedDateTime = d.CreatedDateTime,
							  UpdatedById = d.UpdatedById,
							  UpdatedByUsername = d.MstUser1.UserName,
							  UpdatedDateTime = d.UpdatedDateTime
						  };
			return records.ToList();
		}
		public void AddRecord(TrnVetRecordServiceModel record)
		{
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			if (record != null)
			{
				TrnVetRecordService newRecord = new TrnVetRecordService()
				{
					Id = record.Id,
					VRId = record.VRId,
					ServiceDate = Convert.ToDateTime(record.ServiceDate),
					Activity = record.Activity,
					ScheduleDate = Convert.ToDateTime(record.ScheduleDate),
					CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					CreatedDateTime = DateTime.Now,
					UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					UpdatedDateTime = DateTime.Now,
				};
				db.TrnVetRecordServices.InsertOnSubmit(newRecord);
				db.SubmitChanges();
			}
		}
		public void UpdateRecord(TrnVetRecordServiceModel data)
		{
			var record = (from d in db.TrnVetRecordServices where d.Id == data.Id select d).Single();
			if (record != null)
			{
				record.ServiceDate = Convert.ToDateTime(data.ServiceDate);
				record.Activity = data.Activity;
				record.ScheduleDate = Convert.ToDateTime(data.ScheduleDate);
				record.UpdatedById = data.UpdatedById;
				record.UpdatedDateTime = DateTime.Now;
				db.SubmitChanges();
			}
		}
		public void DeleteRecord(int id)
		{
			var record = (from d in db.TrnVetRecordServices where d.Id == id select d).Single();
			if (record != null)
			{
				db.TrnVetRecordServices.DeleteOnSubmit(record);
				db.SubmitChanges();
			}
		}
		public List<TrnVetRecordServiceModel> GetAllByDate(DateTime filterDate)
		{
			var records = from d in db.TrnVetRecordServices
						  where d.ScheduleDate == filterDate
						  select new TrnVetRecordServiceModel
						  {
							  Id = d.Id,
							  VRId = d.VRId,
							  VetRecordNumber = d.TrnVetRecord.VetRecordNumber,
							  Customer = d.TrnVetRecord.MstArticle.Article,
							  ContactNumber = d.TrnVetRecord.MstArticle.ContactNumber,
							  PetName = d.TrnVetRecord.MstArticlePet.PetName,
							  ServiceDate = d.ServiceDate.ToShortDateString(),
							  Activity = d.Activity,
							  ScheduleDate = d.ScheduleDate.ToShortDateString(),
							  CreatedById = d.CreatedById,
							  CreatedByUsername = d.MstUser.UserName,
							  CreatedDateTime = d.CreatedDateTime,
							  UpdatedById = d.UpdatedById,
							  UpdatedByUsername = d.MstUser1.UserName,
							  UpdatedDateTime = d.UpdatedDateTime
						  };
			return records.ToList();
		}
		public List<TrnVetRecordServiceModel> GetAllByDateFilter(DateTime filterDate, string filter)
		{
			var records = from d in db.TrnVetRecordServices
						  where d.ScheduleDate == filterDate
						  select new TrnVetRecordServiceModel
						  {
							  Id = d.Id,
							  VRId = d.VRId,
							  VetRecordNumber = d.TrnVetRecord.VetRecordNumber,
							  Customer = d.TrnVetRecord.MstArticle.Article,
							  ContactNumber = d.TrnVetRecord.MstArticle.ContactNumber,
							  PetName = d.TrnVetRecord.MstArticlePet.PetName,
							  ServiceDate = d.ServiceDate.ToShortDateString(),
							  Activity = d.Activity,
							  ScheduleDate = d.ScheduleDate.ToShortDateString(),
							  CreatedById = d.CreatedById,
							  CreatedByUsername = d.MstUser.UserName,
							  CreatedDateTime = d.CreatedDateTime,
							  UpdatedById = d.UpdatedById,
							  UpdatedByUsername = d.MstUser1.UserName,
							  UpdatedDateTime = d.UpdatedDateTime
						  };
			return records.Where(d => d.Customer.ToUpper().Contains(filter.ToUpper()) || d.PetName.ToUpper().Contains(filter.ToUpper()) || d.Activity.ToUpper().Contains(filter.ToUpper()) || d.CreatedByUsername.ToUpper().Contains(filter.ToUpper())).ToList();
		}
	}
}
