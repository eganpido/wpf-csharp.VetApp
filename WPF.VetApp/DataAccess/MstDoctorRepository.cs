using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class MstDoctorRepository
    {
		private vetappdbDataContext db = null;
		public MstDoctorRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public MstDoctorModel Get(int? id)
		{
			if(id != null)
            {
				var record = from d in db.MstDoctors
							 where d.Id == id
							 select new MstDoctorModel
							 {
								 Id = d.Id,
								 DoctorName = d.DoctorName,
								 ContactNumber = d.ContactNumber,
								 Address = d.Address,
								 IsLocked = d.IsLocked,
								 CreatedById = d.CreatedById,
								 CreatedByUsername = d.MstUser.UserName,
								 CreatedDateTime = d.CreatedDateTime,
								 UpdatedById = d.UpdatedById,
								 UpdatedByUsername = d.MstUser1.UserName,
								 UpdatedDateTime = d.UpdatedDateTime,
								 SignatureAttachmentFilePath = d.SignatureAttachmentFilePath,
								 SignatureAttachmentFileName = d.SignatureAttachmentFileName
							 };
				return record.Single();
			}
            else
            {
				return null;
            }
		}
		public List<MstDoctorModel> GetAll()
		{
			var records = from d in db.MstDoctors
						  select new MstDoctorModel
						  {
							  Id = d.Id,
							  DoctorName = d.DoctorName,
							  ContactNumber = d.ContactNumber,
							  Address = d.Address,
							  IsLocked = d.IsLocked,
							  CreatedById = d.CreatedById,
							  CreatedByUsername = d.MstUser.UserName,
							  CreatedDateTime = d.CreatedDateTime,
							  UpdatedById = d.UpdatedById,
							  UpdatedByUsername = d.MstUser1.UserName,
							  UpdatedDateTime = d.UpdatedDateTime,
							  SignatureAttachmentFilePath = d.SignatureAttachmentFilePath,
							  SignatureAttachmentFileName = d.SignatureAttachmentFileName
						  };
			return records.ToList();
		}
		public List<MstDoctorModel> GetAllFilter(string filter)
		{
			var records = from d in db.MstDoctors
						  select new MstDoctorModel
						  {
							  Id = d.Id,
							  DoctorName = d.DoctorName,
							  ContactNumber = d.ContactNumber,
							  Address = d.Address,
							  IsLocked = d.IsLocked,
							  CreatedById = d.CreatedById,
							  CreatedByUsername = d.MstUser.UserName,
							  CreatedDateTime = d.CreatedDateTime,
							  UpdatedById = d.UpdatedById,
							  UpdatedByUsername = d.MstUser1.UserName,
							  UpdatedDateTime = d.UpdatedDateTime,
							  SignatureAttachmentFilePath = d.SignatureAttachmentFilePath,
							  SignatureAttachmentFileName = d.SignatureAttachmentFileName
						  };
			return records.Where(d => d.DoctorName.ToUpper().Contains(filter.ToUpper())).ToList();
		}
		public int AddRecord(MstDoctorModel record)
		{
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			if (record != null)
			{
				MstDoctor newRecord = new MstDoctor()
				{
					Id = record.Id,
					DoctorName = record.DoctorName,
					ContactNumber = record.ContactNumber,
					Address = record.Address,
					IsLocked = true,
					CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					CreatedDateTime = DateTime.Now,
					UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					UpdatedDateTime = DateTime.Now,
				};
				db.MstDoctors.InsertOnSubmit(newRecord);
				db.SubmitChanges();
				return newRecord.Id;
			}
			else
			{
				return 0;
			}
		}
		public void UpdateRecord(MstDoctorModel data)
		{
			var record = (from d in db.MstDoctors where d.Id == data.Id select d).Single();
			if (record != null)
			{
				record.DoctorName = data.DoctorName;
				record.ContactNumber = data.ContactNumber;
				record.Address = data.Address;
				record.IsLocked = true;
				record.UpdatedById = data.UpdatedById;
				record.UpdatedDateTime = DateTime.Now;
				record.SignatureAttachmentFilePath = data.SignatureAttachmentFilePath;
				record.SignatureAttachmentFileName = data.SignatureAttachmentFileName;
				db.SubmitChanges();
			}
		}
		public void UpdateIsLocked(int id)
		{
			var record = (from d in db.MstDoctors where d.Id == id select d).Single();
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
			var record = (from d in db.MstDoctors where d.Id == id select d).Single();
			if (record != null)
			{
				db.MstDoctors.DeleteOnSubmit(record);
				db.SubmitChanges();
			}
		}
	}
}
