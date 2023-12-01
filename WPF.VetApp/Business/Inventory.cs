using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.DataAccess;
using WPF.VetApp.Models;

namespace WPF.VetApp.Business
{
    public class Inventory
    {
        public int branchId;
        public SysCurrentRepository sysCurrentRepository;
        private vetappdbDataContext db = null;
        public Inventory()
        {
            db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
            sysCurrentRepository = new SysCurrentRepository();
            branchId = sysCurrentRepository.GetCurrentSettings().CurrentBranchId;
        }
        public void InsertInventorySalesInvoice(int siId)
        {
            var invoiceItems = from d in db.TrnSalesInvoiceItems
                               where d.SIId == siId
                               && d.TrnSalesInvoice.IsLocked == true
                               && d.MstArticle.IsInventory == true
                               select d;
            if (invoiceItems.Any())
            {
                foreach (var item in invoiceItems)
                {
                    TrnInventory inventory = new TrnInventory()
                    {
                        BranchId = sysCurrentRepository.GetCurrentSettings().CurrentBranchId,
                        InventoryDate = DateTime.Now,
                        ItemId = item.ItemId,
                        SIId = siId,
                        QuantityIn = 0,
                        QuantityOut = Convert.ToDecimal(item.Quantity),
                        Quantity = Convert.ToDecimal(item.Quantity) * -1,
                        Amount = Convert.ToDecimal(item.Amount),
                        Particulars = "NA"
                    };
                    db.TrnInventories.InsertOnSubmit(inventory);
                    db.SubmitChanges();

                    UpdateArticleInventory(item.TrnSalesInvoice.BranchId, item.ItemId);
                }
            }
        }
        public void InsertInventoryStockIn(int inId)
        {
            SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
            var stockInItems = from d in db.TrnStockInItems
                               where d.INId == inId
                               && d.TrnStockIn.IsLocked == true
                               && d.MstArticle.IsInventory == true
                               select d;
            if (stockInItems.Any())
            {
                foreach (var item in stockInItems)
                {
                    TrnInventory inventory = new TrnInventory()
                    {
                        BranchId = sysCurrentRepository.GetCurrentSettings().CurrentBranchId,
                        InventoryDate = DateTime.Now,
                        ItemId = item.ItemId,
                        INId = inId,
                        QuantityIn = Convert.ToDecimal(item.Quantity),
                        QuantityOut = 0,
                        Quantity = Convert.ToDecimal(item.Quantity),
                        Amount = Convert.ToDecimal(item.Amount),
                        Particulars = "NA"
                    };
                    db.TrnInventories.InsertOnSubmit(inventory);
                    db.SubmitChanges();

                    UpdateArticleInventory(item.TrnStockIn.BranchId, item.ItemId);
                }
            }
        }
        public void InsertInventoryStockOut(int otId)
        {
            SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
            var stockOutItems = from d in db.TrnStockOutItems
                                where d.OTId == otId
                                && d.TrnStockOut.IsLocked == true
                                && d.MstArticle.IsInventory == true
                                select d;
            if (stockOutItems.Any())
            {
                foreach (var item in stockOutItems)
                {
                    TrnInventory inventory = new TrnInventory()
                    {
                        BranchId = sysCurrentRepository.GetCurrentSettings().CurrentBranchId,
                        InventoryDate = DateTime.Now,
                        ItemId = item.ItemId,
                        OTId = otId,
                        QuantityIn = 0,
                        QuantityOut = Convert.ToDecimal(item.Quantity),
                        Quantity = Convert.ToDecimal(item.Quantity) * -1,
                        Amount = Convert.ToDecimal(item.Amount),
                        Particulars = "NA"
                    };
                    db.TrnInventories.InsertOnSubmit(inventory);
                    db.SubmitChanges();

                    UpdateArticleInventory(item.TrnStockOut.BranchId, item.ItemId);
                }
            }
        }
        public void InsertInventoryReturn(int returnId)
        {
            SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
            var returnItems = from d in db.TrnReturnItems
                              where d.ReturnId == returnId
                              && d.TrnReturn.IsLocked == true
                              && d.MstArticle.IsInventory == true
                              select d;
            if (returnItems.Any())
            {
                foreach (var item in returnItems)
                {
                    TrnInventory inventory = new TrnInventory()
                    {
                        BranchId = sysCurrentRepository.GetCurrentSettings().CurrentBranchId,
                        InventoryDate = DateTime.Now,
                        ItemId = item.ItemId,
                        ReturnId = returnId,
                        QuantityIn = Convert.ToDecimal(item.Quantity),
                        QuantityOut = 0,
                        Quantity = Convert.ToDecimal(item.Quantity),
                        Amount = Convert.ToDecimal(item.Amount),
                        Particulars = "NA"
                    };
                    db.TrnInventories.InsertOnSubmit(inventory);
                    db.SubmitChanges();

                    UpdateArticleInventory(item.TrnReturn.BranchId, item.ItemId);
                }
            }
        }
        public void DeleteInventorySalesInvoice(int siId)
        {
            var records = from d in db.TrnInventories
                          where d.SIId == siId
                          select d;

            if (records.Any())
            {
                foreach (var record in records)
                {
                    db.TrnInventories.DeleteOnSubmit(record);
                    db.SubmitChanges();

                    UpdateArticleInventory(record.BranchId, record.ItemId);
                }
            }
        }
        public void DeleteInventoryReturn(int returnId)
        {
            var records = from d in db.TrnInventories
                          where d.ReturnId == returnId
                          select d;

            if (records.Any())
            {
                foreach (var record in records)
                {
                    db.TrnInventories.DeleteOnSubmit(record);
                    db.SubmitChanges();

                    UpdateArticleInventory(record.BranchId, record.ItemId);
                }
            }
        }
        public void DeleteInventoryStockIn(int inId)
        {
            var records = from d in db.TrnInventories
                          where d.INId == inId
                          select d;

            if (records.Any())
            {
                foreach (var record in records)
                {
                    db.TrnInventories.DeleteOnSubmit(record);
                    db.SubmitChanges();

                    UpdateArticleInventory(record.BranchId, record.ItemId);
                }
            }
        }
        public void DeleteInventoryStockOut(int otId)
        {
            var records = from d in db.TrnInventories
                          where d.OTId == otId
                          select d;

            if (records.Any())
            {
                foreach (var record in records)
                {
                    db.TrnInventories.DeleteOnSubmit(record);
                    db.SubmitChanges();

                    UpdateArticleInventory(record.BranchId, record.ItemId);
                }
            }
        }
        public void UpdateArticleInventory(int branchId, int itemId)
        {
            var itemInventory = from d in db.TrnInventories
                                where d.BranchId == branchId
                                && d.ItemId == itemId
                                select d;
            if (itemInventory.Any())
            {
                var item = from d in db.MstArticleInventories 
                           where d.ItemId == itemId 
                           && d.BranchId == branchId 
                           select d;
                if (item.Any())
                {
                    var record = item.Single();
                    record.Quantity = itemInventory.Sum(a => a.Quantity);
                    record.Amount = itemInventory.Sum(a => a.Amount);
                    db.SubmitChanges();
                }
                else
                {
                    InsertArticleInventory(branchId, itemId);
                }
            }
            else
            {
                var item = from d in db.MstArticleInventories
                           where d.ItemId == itemId
                           && d.BranchId == branchId
                           select d;
                if (item.Any())
                {
                    var record = item.Single();
                    record.Quantity = 0;
                    record.Amount = 0;
                    db.SubmitChanges();
                }
            }
        }
        public void InsertArticleInventory(int branchId, int itemId)
        {
            var itemInventory = from d in db.TrnInventories
                                where d.BranchId == branchId
                                && d.ItemId == itemId
                                select d;
            if (itemInventory.Any())
            {
                MstArticleInventory articleInventory = new MstArticleInventory()
                {
                    BranchId = branchId,
                    ItemId = itemId,
                    Quantity = itemInventory.Sum(a => a.Quantity),
                    Amount = itemInventory.Sum(a => a.Quantity)
                };
                db.MstArticleInventories.InsertOnSubmit(articleInventory);
                db.SubmitChanges();
            }
        }
        public bool CheckInventory(int itemId, decimal quantity)
        {
            SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
            var item = (from d in db.MstArticles where d.Id == itemId select d).Single();
            int branchId = sysCurrentRepository.GetCurrentSettings().CurrentBranchId;
            if(item.IsInventory == true)
            {
                var itemInventory = from d in db.MstArticleInventories
                                    where d.ItemId == itemId
                                    && d.BranchId == branchId
                                    select d;
                if (itemInventory.Any())
                {
                    decimal onhandQty = itemInventory.Single().Quantity;
                    decimal deductedOnhandQty = 0;
                    deductedOnhandQty = onhandQty - quantity;
                    if (deductedOnhandQty >= 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return true;
            }
        }
    }
}
