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
    public class TrnInventoryRepository
    {
		private vetappdbDataContext db = null;
		public TrnInventoryRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public TrnInventoryModel Get(int id)
		{
			var record = from d in db.TrnInventories
						 where d.Id == id
						 select new TrnInventoryModel
						 {
							 Id = d.Id,
							 BranchId = d.BranchId,
							 BranchName = d.MstBranch.Branch,
							 InventoryDate = d.InventoryDate.ToShortDateString(),
							 ItemId = d.ItemId,
							 Barcode = d.MstArticle.ManualArticleCode,
							 Item = d.MstArticle.Article,
							 SIId = d.SIId,
							 SINumber = d.TrnSalesInvoice.SINumber,
							 INId = d.INId,
							 INNumber = d.TrnStockIn.INNumber,
							 OTId = d.OTId,
							 OTNumber = d.TrnStockOut.OTNumber,
							 ReturnId = d.ReturnId,
							 ReturnNumber = d.TrnReturn.ReturnNumber,
							 QuantityIn = string.Format("{0:#,0.00}", d.QuantityIn),
							 QuantityOut = string.Format("{0:#,0.00}", d.QuantityOut),
							 Quantity = string.Format("{0:#,0.00}", d.Quantity),
							 Amount = string.Format("{0:#,0.00}", d.Amount),
							 Particulars = d.Particulars
						 };
			return record.Single();
		}
		public List<TrnInventoryModel> GetAll()
		{
			var records = from d in db.TrnInventories
						  select new TrnInventoryModel
						  {
							  Id = d.Id,
							  BranchId = d.BranchId,
							  BranchName = d.MstBranch.Branch,
							  ItemId = d.ItemId,
							  Barcode = d.MstArticle.ManualArticleCode,
							  Item = d.MstArticle.Article,
							  SIId = d.SIId,
							  SINumber = d.TrnSalesInvoice.SINumber,
							  INId = d.INId,
							  INNumber = d.TrnStockIn.INNumber,
							  OTId = d.OTId,
							  OTNumber = d.TrnStockOut.OTNumber,
							  ReturnId = d.ReturnId,
							  ReturnNumber = d.TrnReturn.ReturnNumber,
							  QuantityIn = string.Format("{0:#,0.00}", d.QuantityIn),
							  QuantityOut = string.Format("{0:#,0.00}", d.QuantityOut),
							  Quantity = string.Format("{0:#,0.00}", d.Quantity),
							  Amount = string.Format("{0:#,0.00}", d.Amount),
							  Particulars = d.Particulars
						  };
			return records.ToList();
		}
	}
}
