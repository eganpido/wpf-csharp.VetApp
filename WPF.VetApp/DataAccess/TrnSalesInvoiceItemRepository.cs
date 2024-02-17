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
    public class TrnSalesInvoiceItemRepository
    {
		private vetappdbDataContext db = null;
		public TrnSalesInvoiceItemRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public TrnSalesInvoiceItemModel Get(int id)
		{
			var record = from d in db.TrnSalesInvoiceItems
						 where d.Id == id
						 select new TrnSalesInvoiceItemModel
						 {
							 Id = d.Id,
							 SIId = d.SIId,
							 ItemId = d.ItemId,
							 Item = d.MstArticle.Article,
							 Barcode = d.MstArticle.ManualArticleCode,
							 Particulars = d.Particulars,
							 UnitId = d.UnitId,
							 Unit = d.MstUnit.Unit,
							 Quantity = string.Format("{0:#,0.00}", d.Quantity),
							 Cost = string.Format("{0:#,0.00}", d.Cost),
							 Price = string.Format("{0:#,0.00}", d.Price),
							 Amount = string.Format("{0:#,0.00}", d.Amount)
						 };
			return record.Single();
		}
		public List<TrnSalesInvoiceItemModel> GetAll(int siId)
		{
			var records = from d in db.TrnSalesInvoiceItems
						  where d.SIId == siId
						  select new TrnSalesInvoiceItemModel
						  {
							  Id = d.Id,
							  SIId = d.SIId,
							  ItemId = d.ItemId,
							  Item = d.MstArticle.Article,
							  Barcode = d.MstArticle.ManualArticleCode,
							  Particulars = d.Particulars,
							  UnitId = d.UnitId,
							  Unit = d.MstUnit.Unit,
							  Quantity = string.Format("{0:#,0.00}", d.Quantity),
							  Cost = string.Format("{0:#,0.00}", d.Cost),
							  Price = string.Format("{0:#,0.00}", d.Price),
							  Amount = string.Format("{0:#,0.00}", d.Amount)
						  };
			return records.ToList();
		}
		public List<TrnSalesInvoiceItemModel> GetAllPrescriptionItemsPerDate(int vrId, string currentDate)
		{
			var records = from d in db.TrnVetRecordPrescriptions
						  where d.VRId == vrId
						  && d.PrescriptionDate == Convert.ToDateTime(currentDate)
						  select new TrnSalesInvoiceItemModel
						  {
							  Id = d.Id,
							  ItemId = d.ItemId,
							  Item = d.MstArticle.Article,
							  Barcode = d.MstArticle.ManualArticleCode,
							  Particulars = "NA",
							  UnitId = d.MstArticle.UnitId,
							  Unit = d.MstArticle.MstUnit.Unit,
							  Quantity = string.Format("{0:#,0.00}", d.Quantity),
							  Cost = string.Format("{0:#,0.00}", d.MstArticle.Cost),
							  Price = string.Format("{0:#,0.00}", d.Price),
							  Amount = string.Format("{0:#,0.00}", d.Price * d.Quantity)
						  };
			return records.ToList();
		}
		public List<TrnSalesInvoiceItemModel> GetAllPerVetRecord(int vrId, DateTime collectionDate)
		{
			var records = from d in db.TrnSalesInvoiceItems
						  where d.TrnSalesInvoice.VRId == vrId
						  && d.TrnSalesInvoice.SIDate == collectionDate
						  select new TrnSalesInvoiceItemModel
						  {
							  Id = d.Id,
							  SIId = d.SIId,
							  ItemId = d.ItemId,
							  Item = d.MstArticle.Article,
							  Barcode = d.MstArticle.ManualArticleCode,
							  Particulars = d.Particulars,
							  UnitId = d.UnitId,
							  Unit = d.MstUnit.Unit,
							  Quantity = string.Format("{0:#,0.00}", d.Quantity),
							  Cost = string.Format("{0:#,0.00}", d.Cost),
							  Price = string.Format("{0:#,0.00}", d.Price),
							  Amount = string.Format("{0:#,0.00}", d.Amount)
						  };
			return records.ToList();
		}
		public void AddRecord(TrnSalesInvoiceItemModel record)
		{
			if (record != null)
			{
				TrnSalesInvoiceItem newRecord = new TrnSalesInvoiceItem()
				{
					Id = record.Id,
					SIId = record.SIId,
					ItemId = record.ItemId,
					Particulars = record.Particulars,
					UnitId = record.UnitId,
					Quantity = Convert.ToDecimal(record.Quantity),
					Cost = Convert.ToDecimal(record.Cost),
					Price = Convert.ToDecimal(record.Price),
					Amount = Convert.ToDecimal(record.Amount),
				};
				db.TrnSalesInvoiceItems.InsertOnSubmit(newRecord);
				db.SubmitChanges();
			}
		}
		public void UpdateRecord(TrnSalesInvoiceItemModel data)
		{
			var record = (from d in db.TrnSalesInvoiceItems where d.Id == data.Id select d).Single();
			if (record != null)
			{
				record.ItemId = data.ItemId;
				record.Particulars = data.Particulars;
				record.UnitId = data.UnitId;
				record.Quantity = Convert.ToDecimal(data.Quantity);
				record.Cost = Convert.ToDecimal(data.Cost);
				record.Price = Convert.ToDecimal(data.Price);
				record.Amount = Convert.ToDecimal(data.Amount);
				db.SubmitChanges();
			}
		}
		public void DeleteRecord(int id)
		{
			var record = (from d in db.TrnSalesInvoiceItems where d.Id == id select d).Single();
			if (record != null)
			{
				db.TrnSalesInvoiceItems.DeleteOnSubmit(record);
				db.SubmitChanges();
			}
		}
		public string TotalAmount(int siId)
        {
			decimal amount = 0;
			var records = from d in db.TrnSalesInvoiceItems
						  where d.SIId == siId
						  select d;
            if (records.Any())
            {
				amount = records.Sum(a => a.Amount);
			}

			return string.Format("{0:#,0.00}", amount);
		}
		public bool CheckItemIsLocked(int itemId)
        {
			var item = (from d in db.MstArticles where d.Id == itemId select d).Single();
			return item.IsLocked;
        }
	}
}
