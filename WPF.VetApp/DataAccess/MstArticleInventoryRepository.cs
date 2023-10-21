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
    public class MstArticleInventoryRepository
    {
		private vetappdbDataContext db = null;
		public MstArticleInventoryRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public MstArticleInventoryModel Get(int branchId, int itemId)
		{
			var record = from d in db.MstArticleInventories
						 where d.BranchId == branchId
						 && d.ItemId == itemId
						 select new MstArticleInventoryModel
						 {
							 Id = d.Id,
							 BranchId = d.BranchId,
							 BranchName = d.MstBranch.Branch,
							 ItemId = d.ItemId,
							 Barcode = d.MstArticle.ManualArticleCode,
							 Item = d.MstArticle.Article,
							 Quantity = string.Format("{0:#,0.00}", d.Quantity),
							 Amount = string.Format("{0:#,0.00}", d.Amount),
						 };
			return record.Single();
		}
		public decimal GetOnhandQty(int branchId, int itemId)
		{
			var record = from d in db.MstArticleInventories
						 where d.BranchId == branchId
						 && d.ItemId == itemId
						 select d;
            if (record.Any())
            {
				return Convert.ToDecimal(record.Single().Quantity);
            }
            else
            {
				return 0;
            }
		}
		public List<MstArticleInventoryModel> GetAll()
		{
			var records = from d in db.MstArticleInventories
						  select new MstArticleInventoryModel
						  {
							  Id = d.Id,
							  BranchId = d.BranchId,
							  BranchName = d.MstBranch.Branch,
							  ItemId = d.ItemId,
							  Barcode = d.MstArticle.ManualArticleCode,
							  Item = d.MstArticle.Article,
							  Quantity = string.Format("{0:#,0.00}", d.Quantity),
							  Amount = string.Format("{0:#,0.00}", d.Amount)
						  };
			return records.ToList();
		}
	}
}
