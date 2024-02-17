using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class TrnVetRecordPrescriptionRepository
    {
		private vetappdbDataContext db = null;
		public TrnVetRecordPrescriptionRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public TrnVetRecordPrescriptionModel Get(int id)
		{
			var record = from d in db.TrnVetRecordPrescriptions
						 where d.Id == id
						 select new TrnVetRecordPrescriptionModel
						 {
							 Id = d.Id,
							 ItemId = d.ItemId,
							 Item = d.MstArticle.Article,
							 Quantity = string.Format("{0:0.00}", d.Quantity),
							 Price = string.Format("{0:0.00}", d.Price),
							 Remarks = d.Remarks,
							 CreatedById = d.CreatedById,
							 CreatedByUsername = d.MstUser.UserName,
							 CreatedDateTime = d.CreatedDateTime,
							 UpdatedById = d.UpdatedById,
							 UpdatedByUsername = d.MstUser1.UserName,
							 UpdatedDateTime = d.UpdatedDateTime,
							 PrescriptionDate = d.PrescriptionDate,
							 SortNumber = d.SortNumber
						 };
			return record.Single();
		}
		public List<TrnVetRecordPrescriptionModel> GetAll(int vrId)
		{
			var records = from d in db.TrnVetRecordPrescriptions
						  where d.VRId == vrId
						  select new TrnVetRecordPrescriptionModel
						  {
							  Id = d.Id,
							  ItemId = d.ItemId,
							  Item = d.MstArticle.Article,
							  Quantity = string.Format("{0:0.00}", d.Quantity),
							  Price = string.Format("{0:0.00}", d.Price),
							  Remarks = d.Remarks,
							  CreatedById = d.CreatedById,
							  CreatedByUsername = d.MstUser.UserName,
							  CreatedDateTime = d.CreatedDateTime,
							  UpdatedById = d.UpdatedById,
							  UpdatedByUsername = d.MstUser1.UserName,
							  UpdatedDateTime = d.UpdatedDateTime,
							  PrescriptionDate = d.PrescriptionDate,
							  SortNumber = d.SortNumber
						  };
			return records.OrderBy(a => a.SortNumber).ToList();
		}
		public void AddRecord(TrnVetRecordPrescriptionModel record)
		{
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			if (record != null)
			{
				TrnVetRecordPrescription newRecord = new TrnVetRecordPrescription()
				{
					VRId = record.VRId,
					ItemId = record.ItemId,
					Quantity = Convert.ToDecimal(record.Quantity),
					Price = Convert.ToDecimal(record.Price),
					Remarks = record.Remarks,
					CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					CreatedDateTime = DateTime.Now,
					UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					UpdatedDateTime = DateTime.Now,
					PrescriptionDate = Convert.ToDateTime(record.PrescriptionDate.ToShortDateString()),
					SortNumber = record.SortNumber
				};
				db.TrnVetRecordPrescriptions.InsertOnSubmit(newRecord);
				db.SubmitChanges();
			}
		}
		public void UpdateRecord(TrnVetRecordPrescriptionModel data)
		{
			var record = (from d in db.TrnVetRecordPrescriptions where d.Id == data.Id select d).Single();
			if (record != null)
			{
				record.ItemId = data.ItemId;
				record.Quantity = Convert.ToDecimal(data.Quantity);
				record.Price = Convert.ToDecimal(data.Price);
				record.Remarks = data.Remarks;
				record.UpdatedById = data.UpdatedById;
				record.UpdatedDateTime = DateTime.Now;
				record.PrescriptionDate = data.PrescriptionDate;
				record.SortNumber = data.SortNumber;
				db.SubmitChanges();
			}
		}
		public void DeleteRecord(int id)
		{
			var record = (from d in db.TrnVetRecordPrescriptions where d.Id == id select d).Single();
			if (record != null)
			{
				db.TrnVetRecordPrescriptions.DeleteOnSubmit(record);
				db.SubmitChanges();
			}
		}
	}
}
