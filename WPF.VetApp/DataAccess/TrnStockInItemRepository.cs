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
    public class TrnStockInItemRepository
    {
		private vetappdbDataContext db = null;
		public TrnStockInItemRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public TrnStockInItemModel Get(int id)
		{
			var record = from d in db.TrnStockInItems
						 where d.Id == id
						 select new TrnStockInItemModel
						 {
							 Id = d.Id,
							 INId = d.INId,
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
		public List<TrnStockInItemModel> GetAll(int inId)
		{
			var records = from d in db.TrnStockInItems
						  where d.INId == inId
						  select new TrnStockInItemModel
						  {
							  Id = d.Id,
							  INId = d.INId,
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
		public void AddRecord(TrnStockInItemModel record)
		{
			if (record != null)
			{
				TrnStockInItem newRecord = new TrnStockInItem()
				{
					Id = record.Id,
					INId = record.INId,
					ItemId = record.ItemId,
					UnitId = record.UnitId,
					Quantity = Convert.ToDecimal(record.Quantity),
					Cost = Convert.ToDecimal(record.Cost),
					Amount = Convert.ToDecimal(record.Amount),
				};
				db.TrnStockInItems.InsertOnSubmit(newRecord);
				db.SubmitChanges();
			}
		}
		public void UpdateRecord(TrnStockInItemModel data)
		{
			var record = (from d in db.TrnStockInItems where d.Id == data.Id select d).Single();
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
			var record = (from d in db.TrnStockInItems where d.Id == id select d).Single();
			if (record != null)
			{
				db.TrnStockInItems.DeleteOnSubmit(record);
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
