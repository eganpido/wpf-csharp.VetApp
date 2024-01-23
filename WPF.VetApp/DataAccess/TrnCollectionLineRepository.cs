using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Collections.ObjectModel;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class TrnCollectionLineRepository
    {
		private vetappdbDataContext db = null;
		public TrnCollectionLineRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public TrnCollectionLineModel Get(int id)
		{
			var record = from d in db.TrnCollectionLines
						 where d.Id == id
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
			return record.Single();
		}
		public List<TrnCollectionLineModel> GetAll(int orId)
		{
			var records = from d in db.TrnCollectionLines
						  where d.ORId == orId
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
		public List<TrnCollectionLineModel> GetAllPerVetRecord(int vrId)
		{
			var records = from d in db.TrnCollectionLines
						  where d.TrnCollection.VRId == vrId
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
		
		public void AddRecord(TrnCollectionLineModel record)
		{
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			if (record != null)
			{
				TrnCollectionLine newRecord = new TrnCollectionLine()
				{
					Id = record.Id,
					ORId = record.ORId,
					Particulars = record.Particulars,
					ReceivedAmount = Convert.ToDecimal(record.ReceivedAmount),
					ChangeAmount = Convert.ToDecimal(record.ChangeAmount),
					Amount = Convert.ToDecimal(record.Amount),
					PayTypeId = record.PayTypeId,
					CheckNumber = record.CheckNumber,
					CheckDate = Convert.ToDateTime(record.CheckDate),
					CheckBank = record.CheckBank,
				};
				db.TrnCollectionLines.InsertOnSubmit(newRecord);
				db.SubmitChanges();
			}
		}
		public void UpdateRecord(TrnCollectionLineModel data)
		{
			var record = (from d in db.TrnCollectionLines where d.Id == data.Id select d).Single();
			if (record != null)
			{
				record.Particulars = data.Particulars;
				record.PayTypeId = data.PayTypeId;
				record.ReceivedAmount = Convert.ToDecimal(data.ReceivedAmount);
				record.ChangeAmount = Convert.ToDecimal(data.ChangeAmount);
				record.Amount = Convert.ToDecimal(data.Amount);
				record.CheckNumber = data.CheckNumber;
				record.CheckDate = Convert.ToDateTime(data.CheckDate);
				record.CheckBank = data.CheckBank;
				db.SubmitChanges();
			}
		}
		public void DeleteRecord(int id)
		{
			var record = (from d in db.TrnCollectionLines where d.Id == id select d).Single();
			if (record != null)
			{
				db.TrnCollectionLines.DeleteOnSubmit(record);
				db.SubmitChanges();
			}
		}
		public string TotalAmount(int orId)
        {
			decimal amount = 0;
			var records = from d in db.TrnCollectionLines
						  where d.ORId == orId
						  select d;
            if (records.Any())
            {
				amount = records.Sum(a => a.Amount);
			}

		    return string.Format("{0:#,0.00}", amount);
		}
	}
}
