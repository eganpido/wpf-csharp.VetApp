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
    public class TrnStockOutItemRepository
    {
		private vetappdbDataContext db = null;
		public TrnStockOutItemRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public TrnStockOutItemModel Get(int id)
		{
			var record = from d in db.TrnStockOutItems
						 where d.Id == id
						 select new TrnStockOutItemModel
						 {
							 Id = d.Id,
							 OTId = d.OTId,
							 ItemId = d.ItemId,
							 Item = d.MstArticle.Article,
							 Barcode = d.MstArticle.ManualArticleCode,
							 UnitId = d.UnitId,
							 Unit = d.MstUnit.Unit,
							 Quantity = string.Format("{0:#,0.00}", d.Quantity),
							 Cost = string.Format("{0:#,0.00}", d.Cost),
							 Amount = string.Format("{0:#,0.00}", d.Amount)
						 };
			return record.Single();
		}
		public List<TrnStockOutItemModel> GetAll(int otId)
		{
			var records = from d in db.TrnStockOutItems
						  where d.OTId == otId
						  select new TrnStockOutItemModel
						  {
							  Id = d.Id,
							  OTId = d.OTId,
							  ItemId = d.ItemId,
							  Item = d.MstArticle.Article,
							  Barcode = d.MstArticle.ManualArticleCode,
							  UnitId = d.UnitId,
							  Unit = d.MstUnit.Unit,
							  Quantity = string.Format("{0:#,0.00}", d.Quantity),
							  Cost = string.Format("{0:#,0.00}", d.Cost),
							  Amount = string.Format("{0:#,0.00}", d.Amount)
						  };
			return records.ToList();
		}
		public void AddRecord(TrnStockOutItemModel record)
		{
			if (record != null)
			{
				TrnStockOutItem newRecord = new TrnStockOutItem()
				{
					Id = record.Id,
					OTId = record.OTId,
					ItemId = record.ItemId,
					UnitId = record.UnitId,
					Quantity = Convert.ToDecimal(record.Quantity),
					Cost = Convert.ToDecimal(record.Cost),
					Amount = Convert.ToDecimal(record.Amount),
				};
				db.TrnStockOutItems.InsertOnSubmit(newRecord);
				db.SubmitChanges();
			}
		}
		public void UpdateRecord(TrnStockOutItemModel data)
		{
			var record = (from d in db.TrnStockOutItems where d.Id == data.Id select d).Single();
			if (record != null)
			{
				record.ItemId = data.ItemId;
				record.UnitId = data.UnitId;
				record.Quantity = Convert.ToDecimal(data.Quantity);
				record.Cost = Convert.ToDecimal(data.Cost);
				record.Amount = Convert.ToDecimal(data.Amount);
				db.SubmitChanges();
			}
		}
		public void DeleteRecord(int id)
		{
			var record = (from d in db.TrnStockOutItems where d.Id == id select d).Single();
			if (record != null)
			{
				db.TrnStockOutItems.DeleteOnSubmit(record);
				db.SubmitChanges();
			}
		}
		public bool CheckItemIsLocked(int itemId)
		{
			var item = (from d in db.MstArticles where d.Id == itemId select d).Single();
			return item.IsLocked;
		}
	}
}
