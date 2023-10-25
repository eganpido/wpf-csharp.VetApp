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
    public class TrnReturnItemRepository
    {
		private vetappdbDataContext db = null;
		public TrnReturnItemRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public TrnReturnItemModel Get(int id)
		{
			var record = from d in db.TrnReturnItems
						 where d.Id == id
						 select new TrnReturnItemModel
						 {
							 Id = d.Id,
							 ReturnId = d.ReturnId,
							 ItemId = d.ItemId,
							 Item = d.MstArticle.Article,
							 Barcode = d.MstArticle.ManualArticleCode,
							 Particulars = d.Particulars,
							 UnitId = d.UnitId,
							 Unit = d.MstUnit.Unit,
							 Quantity = string.Format("{0:#,0.00}", d.Quantity),
							 Price = string.Format("{0:#,0.00}", d.Price),
							 Amount = string.Format("{0:#,0.00}", d.Amount)
						 };
			return record.Single();
		}
		public List<TrnReturnItemModel> GetAll(int returnId)
		{
			var records = from d in db.TrnReturnItems
						  where d.ReturnId == returnId
						  select new TrnReturnItemModel
						  {
							  Id = d.Id,
							  ReturnId = d.ReturnId,
							  ItemId = d.ItemId,
							  Item = d.MstArticle.Article,
							  Barcode = d.MstArticle.ManualArticleCode,
							  Particulars = d.Particulars,
							  UnitId = d.UnitId,
							  Unit = d.MstUnit.Unit,
							  Quantity = string.Format("{0:#,0.00}", d.Quantity),
							  Price = string.Format("{0:#,0.00}", d.Price),
							  Amount = string.Format("{0:#,0.00}", d.Amount)
						  };
			return records.ToList();
		}
		public void AddRecord(TrnReturnItemModel record)
		{
			if (record != null)
			{
				TrnReturnItem newRecord = new TrnReturnItem()
				{
					Id = record.Id,
					ReturnId = record.ReturnId,
					ItemId = record.ItemId,
					Particulars = record.Particulars,
					UnitId = record.UnitId,
					Quantity = Convert.ToDecimal(record.Quantity),
					Price = Convert.ToDecimal(record.Price),
					Amount = Convert.ToDecimal(record.Amount),
				};
				db.TrnReturnItems.InsertOnSubmit(newRecord);
				db.SubmitChanges();
			}
		}
		public void UpdateRecord(TrnReturnItemModel data)
		{
			var record = (from d in db.TrnReturnItems where d.Id == data.Id select d).Single();
			if (record != null)
			{
				record.ItemId = data.ItemId;
				record.Particulars = data.Particulars;
				record.UnitId = data.UnitId;
				record.Quantity = Convert.ToDecimal(data.Quantity);
				record.Price = Convert.ToDecimal(data.Price);
				record.Amount = Convert.ToDecimal(data.Amount);
				db.SubmitChanges();
			}
		}
		public void DeleteRecord(int id)
		{
			var record = (from d in db.TrnReturnItems where d.Id == id select d).Single();
			if (record != null)
			{
				db.TrnReturnItems.DeleteOnSubmit(record);
				db.SubmitChanges();
			}
		}
		public string TotalAmount(int returnId)
        {
			decimal amount = 0;
			var records = from d in db.TrnReturnItems
						  where d.ReturnId == returnId
						  select d;
            if (records.Any())
            {
				amount = records.Sum(a => a.Amount);
			}
			var record = (from d in db.TrnReturns where d.Id == returnId select d).Single();
			if (record != null)
			{
				record.Amount = amount;
				db.SubmitChanges();
			}
			return string.Format("{0:#,0.00}", amount);
		}
		public List<MstArticleModel> GetItemList(int vrId)
        {
			var records = from d in db.TrnSalesInvoiceItems
						  where d.TrnSalesInvoice.VRId == vrId
						  group d by new
                          {
							  d.ItemId,
							  d.MstArticle.Article
                          }
						  into g
						  select new MstArticleModel
						  {
							  Id = g.Key.ItemId,
							  Article = g.Key.Article
						  };
			return records.ToList();
		}
		public List<MstArticleModel> GetItemBarcodeList(int vrId)
		{
			var records = from d in db.TrnSalesInvoiceItems
						  where d.TrnSalesInvoice.VRId == vrId
						  group d by new
						  {
							  d.ItemId,
							  d.MstArticle.ManualArticleCode
						  }
						  into g
						  select new MstArticleModel
						  {
							  Id = g.Key.ItemId,
							  ManualArticleCode = g.Key.ManualArticleCode
						  };
			return records.ToList();
		}
		public bool CheckItemIsLocked(int itemId)
		{
			var item = (from d in db.MstArticles where d.Id == itemId select d).Single();
			return item.IsLocked;
		}
	}
}
