using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class TrnVetRecordAttachmentRepository
    {
		private vetappdbDataContext db = null;
		public TrnVetRecordAttachmentRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public TrnVetRecordAttachmentModel Get(int id)
		{
			var record = from d in db.TrnVetRecordAttachments
						 where d.Id == id
						 select new TrnVetRecordAttachmentModel
						 {
							 Id = d.Id,
							 VRId = d.VRId,
							 VetRecordNumber = d.TrnVetRecord.VetRecordNumber,
							 AttachmentDate = d.AttachmentDate.ToShortDateString(),
							 Remarks = d.Remarks,
							 AttachmentFileName = d.AttachmentFileName,
							 AttachmentFilePath = d.AttachmentFilePath
						 };
			return record.Single();
		}
		public List<TrnVetRecordAttachmentModel> GetAll(int vrId)
		{
			var records = from d in db.TrnVetRecordAttachments
						  where d.VRId == vrId
						  select new TrnVetRecordAttachmentModel
						  {
							  Id = d.Id,
							  VRId = d.VRId,
							  VetRecordNumber = d.TrnVetRecord.VetRecordNumber,
							  AttachmentDate = d.AttachmentDate.ToShortDateString(),
							  Remarks = d.Remarks,
							  AttachmentFileName = d.AttachmentFileName,
							  AttachmentFilePath = d.AttachmentFilePath
						  };
			return records.ToList();
		}
		public void AddRecord(TrnVetRecordAttachmentModel record)
		{
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			if (record != null)
			{
				TrnVetRecordAttachment newRecord = new TrnVetRecordAttachment()
				{
					VRId = record.VRId,
					AttachmentDate = Convert.ToDateTime(record.AttachmentDate),
					Remarks = record.Remarks,
					AttachmentFileName = record.AttachmentFileName,
					AttachmentFilePath = record.AttachmentFilePath
				};
				db.TrnVetRecordAttachments.InsertOnSubmit(newRecord);
				db.SubmitChanges();
			}
		}
		public void UpdateRecord(TrnVetRecordAttachmentModel data)
		{
			var record = (from d in db.TrnVetRecordAttachments where d.Id == data.Id select d).Single();
			if (record != null)
			{
				record.Remarks = data.Remarks;
				record.AttachmentFileName = data.AttachmentFileName;
				record.AttachmentFilePath = data.AttachmentFilePath;
				db.SubmitChanges();
			}
		}
		public void DeleteRecord(int id)
		{
			var record = (from d in db.TrnVetRecordAttachments where d.Id == id select d).Single();
			if (record != null)
			{
				db.TrnVetRecordAttachments.DeleteOnSubmit(record);
				db.SubmitChanges();
			}
		}
	}
}
