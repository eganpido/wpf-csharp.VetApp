using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class RepInventoryRepository
    {
        private vetappdbDataContext db = null;
        public RepInventoryRepository()
        {
            db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
        }
        public List<RepInventoryReportCostModel> InventoryReportCost(string startDate, string endDate, int branchId, int itemId)
        {
            DateTime dateStart = Convert.ToDateTime(startDate + " " + "12:00:00 am");
            DateTime dateEnd = Convert.ToDateTime(endDate + " " + "11:59:59 pm");
            List<RepInventoryReportCostModel> repInventoryReportCostModels = new List<RepInventoryReportCostModel>();
            if (branchId != 0 && itemId != 0)
            {
                var beginningInventory = from d in db.TrnInventories
                                         where d.InventoryDate < dateStart
                                         && d.BranchId == branchId
                                         && d.ItemId == itemId
                                         && d.MstArticle.IsInventory == true
                                         && d.MstArticle.IsLocked == true
                                         group d by new
                                         {
                                             d.BranchId,
                                             d.MstBranch.Branch,
                                             d.ItemId,
                                             d.MstArticle.ManualArticleCode,
                                             d.MstArticle.Article,
                                             d.MstArticle.UnitId,
                                             d.MstArticle.MstUnit.Unit,
                                             d.MstArticle.Cost,
                                             d.MstArticle.Category
                                         }
                                     into g
                                         select new
                                         {
                                             BranchId = g.Key.BranchId,
                                             Branch = g.Key.Branch,
                                             ItemId = g.Key.ItemId,
                                             Barcode = g.Key.ManualArticleCode,
                                             ItemDescription = g.Key.Article,
                                             Category = g.Key.Category,
                                             UnitId = g.Key.UnitId,
                                             Unit = g.Key.Unit,
                                             Cost = g.Key.Cost,
                                             BegQty = g.Sum(a => a.Quantity)
                                         };
                if (beginningInventory.Any())
                {
                    foreach (var beginning in beginningInventory)
                    {
                        repInventoryReportCostModels.Add(new RepInventoryReportCostModel
                        {
                            BranchId = beginning.BranchId,
                            Branch = beginning.Branch,
                            ItemId = beginning.ItemId,
                            Barcode = beginning.Barcode,
                            ItemDescription = beginning.ItemDescription,
                            Category = beginning.Category,
                            UnitId = beginning.UnitId,
                            Unit = beginning.Unit,
                            Cost = beginning.Cost,
                            BeginningQty = beginning.BegQty,
                            InQty = 0,
                            OutQty = 0,
                            EndingQty = beginning.BegQty,
                            CostAmount = beginning.Cost * beginning.BegQty
                        });
                    }
                }

                var currentInventory = from d in db.TrnInventories
                                       where d.InventoryDate >= dateStart
                                       && d.InventoryDate <= dateEnd
                                       && d.BranchId == branchId
                                       && d.ItemId == itemId
                                       && d.MstArticle.IsInventory == true
                                       && d.MstArticle.IsLocked == true
                                       group d by new
                                       {
                                           d.BranchId,
                                           d.MstBranch.Branch,
                                           d.ItemId,
                                           d.MstArticle.ManualArticleCode,
                                           d.MstArticle.Article,
                                           d.MstArticle.UnitId,
                                           d.MstArticle.MstUnit.Unit,
                                           d.MstArticle.Cost,
                                           d.MstArticle.Category
                                       }
                                         into g
                                       select new
                                       {
                                           BranchId = g.Key.BranchId,
                                           Branch = g.Key.Branch,
                                           ItemId = g.Key.ItemId,
                                           Barcode = g.Key.ManualArticleCode,
                                           ItemDescription = g.Key.Article,
                                           Category = g.Key.Category,
                                           UnitId = g.Key.UnitId,
                                           Unit = g.Key.Unit,
                                           Cost = g.Key.Cost,
                                           InQty = g.Sum(a => a.QuantityIn),
                                           OutQty = g.Sum(a => a.QuantityOut),
                                           EndingQty = g.Sum(a => a.Quantity)
                                       };
                if (currentInventory.Any())
                {
                    foreach (var current in currentInventory)
                    {
                        repInventoryReportCostModels.Add(new RepInventoryReportCostModel
                        {
                            BranchId = current.BranchId,
                            Branch = current.Branch,
                            ItemId = current.ItemId,
                            Barcode = current.Barcode,
                            ItemDescription = current.ItemDescription,
                            Category = current.Category,
                            UnitId = current.UnitId,
                            Unit = current.Unit,
                            Cost = current.Cost,
                            BeginningQty = 0,
                            InQty = current.InQty,
                            OutQty = current.OutQty,
                            EndingQty = current.EndingQty,
                            CostAmount = current.Cost * current.EndingQty
                        });
                    }
                }

                var inventoryReportCost = from d in repInventoryReportCostModels
                                          group d by new
                                          {
                                              d.BranchId,
                                              d.Branch,
                                              d.ItemId,
                                              d.Barcode,
                                              d.ItemDescription,
                                              d.UnitId,
                                              d.Unit,
                                              d.Cost,
                                              d.Category
                                          }
                                          into g
                                          select new RepInventoryReportCostModel
                                          {
                                              BranchId = g.Key.BranchId,
                                              Branch = g.Key.Branch,
                                              ItemId = g.Key.ItemId,
                                              Barcode = g.Key.Barcode,
                                              ItemDescription = g.Key.ItemDescription,
                                              Category = g.Key.Category,
                                              UnitId = g.Key.UnitId,
                                              Unit = g.Key.Unit,
                                              Cost = g.Key.Cost,
                                              BeginningQty = g.Sum(a => a.BeginningQty),
                                              InQty = g.Sum(a => a.InQty),
                                              OutQty = g.Sum(a => a.OutQty),
                                              EndingQty = g.Sum(a => a.EndingQty),
                                              CostAmount = g.Sum(a => a.CostAmount),
                                          };
                return inventoryReportCost.ToList();
            }
            else if (branchId != 0 && itemId == 0)
            {
                var beginningInventory = from d in db.TrnInventories
                                         where d.InventoryDate < dateStart
                                         && d.BranchId == branchId
                                         && d.MstArticle.IsInventory == true
                                         && d.MstArticle.IsLocked == true
                                         group d by new
                                         {
                                             d.BranchId,
                                             d.MstBranch.Branch,
                                             d.ItemId,
                                             d.MstArticle.ManualArticleCode,
                                             d.MstArticle.Article,
                                             d.MstArticle.UnitId,
                                             d.MstArticle.MstUnit.Unit,
                                             d.MstArticle.Cost,
                                             d.MstArticle.Category
                                         }
                                         into g
                                         select new
                                         {
                                             BranchId = g.Key.BranchId,
                                             Branch = g.Key.Branch,
                                             ItemId = g.Key.ItemId,
                                             Barcode = g.Key.ManualArticleCode,
                                             ItemDescription = g.Key.Article,
                                             Category = g.Key.Category,
                                             UnitId = g.Key.UnitId,
                                             Unit = g.Key.Unit,
                                             Cost = g.Key.Cost,
                                             BegQty = g.Sum(a => a.Quantity)
                                         };
                if (beginningInventory.Any())
                {
                    foreach (var beginning in beginningInventory)
                    {
                        repInventoryReportCostModels.Add(new RepInventoryReportCostModel
                        {
                            BranchId = beginning.BranchId,
                            Branch = beginning.Branch,
                            ItemId = beginning.ItemId,
                            Barcode = beginning.Barcode,
                            ItemDescription = beginning.ItemDescription,
                            Category = beginning.Category,
                            UnitId = beginning.UnitId,
                            Unit = beginning.Unit,
                            Cost = beginning.Cost,
                            BeginningQty = beginning.BegQty,
                            InQty = 0,
                            OutQty = 0,
                            EndingQty = beginning.BegQty,
                            CostAmount = beginning.Cost * beginning.BegQty
                        });
                    }
                }

                var currentInventory = from d in db.TrnInventories
                                       where d.InventoryDate >= dateStart
                                       && d.InventoryDate <= dateEnd
                                       && d.BranchId == branchId
                                       && d.MstArticle.IsInventory == true
                                       && d.MstArticle.IsLocked == true
                                       group d by new
                                       {
                                           d.BranchId,
                                           d.MstBranch.Branch,
                                           d.ItemId,
                                           d.MstArticle.ManualArticleCode,
                                           d.MstArticle.Article,
                                           d.MstArticle.UnitId,
                                           d.MstArticle.MstUnit.Unit,
                                           d.MstArticle.Cost,
                                           d.MstArticle.Category
                                       }
                                       into g
                                       select new
                                       {
                                           BranchId = g.Key.BranchId,
                                           Branch = g.Key.Branch,
                                           ItemId = g.Key.ItemId,
                                           Barcode = g.Key.ManualArticleCode,
                                           ItemDescription = g.Key.Article,
                                           Category = g.Key.Category,
                                           UnitId = g.Key.UnitId,
                                           Unit = g.Key.Unit,
                                           Cost = g.Key.Cost,
                                           InQty = g.Sum(a => a.QuantityIn),
                                           OutQty = g.Sum(a => a.QuantityOut),
                                           EndingQty = g.Sum(a => a.Quantity)
                                       };
                if (currentInventory.Any())
                {
                    foreach (var current in currentInventory)
                    {
                        repInventoryReportCostModels.Add(new RepInventoryReportCostModel
                        {
                            BranchId = current.BranchId,
                            Branch = current.Branch,
                            ItemId = current.ItemId,
                            Barcode = current.Barcode,
                            ItemDescription = current.ItemDescription,
                            Category = current.Category,
                            UnitId = current.UnitId,
                            Unit = current.Unit,
                            Cost = current.Cost,
                            BeginningQty = 0,
                            InQty = current.InQty,
                            OutQty = current.OutQty,
                            EndingQty = current.EndingQty,
                            CostAmount = current.Cost * current.EndingQty
                        });
                    }
                }

                var inventoryReportCost = from d in repInventoryReportCostModels
                                          group d by new
                                          {
                                              d.BranchId,
                                              d.Branch,
                                              d.ItemId,
                                              d.Barcode,
                                              d.ItemDescription,
                                              d.UnitId,
                                              d.Unit,
                                              d.Cost,
                                              d.Category
                                          }
                                          into g
                                          select new RepInventoryReportCostModel
                                          {
                                              BranchId = g.Key.BranchId,
                                              Branch = g.Key.Branch,
                                              ItemId = g.Key.ItemId,
                                              Barcode = g.Key.Barcode,
                                              ItemDescription = g.Key.ItemDescription,
                                              Category = g.Key.Category,
                                              UnitId = g.Key.UnitId,
                                              Unit = g.Key.Unit,
                                              Cost = g.Key.Cost,
                                              BeginningQty = g.Sum(a => a.BeginningQty),
                                              InQty = g.Sum(a => a.InQty),
                                              OutQty = g.Sum(a => a.OutQty),
                                              EndingQty = g.Sum(a => a.EndingQty),
                                              CostAmount = g.Sum(a => a.CostAmount),
                                          };
                return inventoryReportCost.ToList();
            }
            else if (branchId == 0 && itemId == 0)
            {
                var beginningInventory = from d in db.TrnInventories
                                         where d.InventoryDate < dateStart
                                         && d.MstArticle.IsInventory == true
                                         && d.MstArticle.IsLocked == true
                                         group d by new
                                         {
                                             d.BranchId,
                                             d.MstBranch.Branch,
                                             d.ItemId,
                                             d.MstArticle.ManualArticleCode,
                                             d.MstArticle.Article,
                                             d.MstArticle.UnitId,
                                             d.MstArticle.MstUnit.Unit,
                                             d.MstArticle.Cost,
                                             d.MstArticle.Category
                                         }
                                         into g
                                         select new
                                         {
                                             BranchId = g.Key.BranchId,
                                             Branch = g.Key.Branch,
                                             ItemId = g.Key.ItemId,
                                             Barcode = g.Key.ManualArticleCode,
                                             ItemDescription = g.Key.Article,
                                             Category = g.Key.Category,
                                             UnitId = g.Key.UnitId,
                                             Unit = g.Key.Unit,
                                             Cost = g.Key.Cost,
                                             BegQty = g.Sum(a => a.Quantity)
                                         };
                if (beginningInventory.Any())
                {
                    foreach (var beginning in beginningInventory)
                    {
                        repInventoryReportCostModels.Add(new RepInventoryReportCostModel
                        {
                            BranchId = beginning.BranchId,
                            Branch = beginning.Branch,
                            ItemId = beginning.ItemId,
                            Barcode = beginning.Barcode,
                            ItemDescription = beginning.ItemDescription,
                            Category = beginning.Category,
                            UnitId = beginning.UnitId,
                            Unit = beginning.Unit,
                            Cost = beginning.Cost,
                            BeginningQty = beginning.BegQty,
                            InQty = 0,
                            OutQty = 0,
                            EndingQty = beginning.BegQty,
                            CostAmount = beginning.Cost * beginning.BegQty
                        });
                    }
                }

                var currentInventory = from d in db.TrnInventories
                                       where d.InventoryDate >= dateStart
                                       && d.InventoryDate <= dateEnd
                                       && d.MstArticle.IsInventory == true
                                       && d.MstArticle.IsLocked == true
                                       group d by new
                                       {
                                           d.BranchId,
                                           d.MstBranch.Branch,
                                           d.ItemId,
                                           d.MstArticle.ManualArticleCode,
                                           d.MstArticle.Article,
                                           d.MstArticle.UnitId,
                                           d.MstArticle.MstUnit.Unit,
                                           d.MstArticle.Cost,
                                           d.MstArticle.Category
                                       }
                                       into g
                                       select new
                                       {
                                           BranchId = g.Key.BranchId,
                                           Branch = g.Key.Branch,
                                           ItemId = g.Key.ItemId,
                                           Barcode = g.Key.ManualArticleCode,
                                           ItemDescription = g.Key.Article,
                                           Category = g.Key.Category,
                                           UnitId = g.Key.UnitId,
                                           Unit = g.Key.Unit,
                                           Cost = g.Key.Cost,
                                           InQty = g.Sum(a => a.QuantityIn),
                                           OutQty = g.Sum(a => a.QuantityOut),
                                           EndingQty = g.Sum(a => a.Quantity)
                                       };
                if (currentInventory.Any())
                {
                    foreach (var current in currentInventory)
                    {
                        repInventoryReportCostModels.Add(new RepInventoryReportCostModel
                        {
                            BranchId = current.BranchId,
                            Branch = current.Branch,
                            ItemId = current.ItemId,
                            Barcode = current.Barcode,
                            ItemDescription = current.ItemDescription,
                            Category = current.Category,
                            UnitId = current.UnitId,
                            Unit = current.Unit,
                            Cost = current.Cost,
                            BeginningQty = 0,
                            InQty = current.InQty,
                            OutQty = current.OutQty,
                            EndingQty = current.EndingQty,
                            CostAmount = current.Cost * current.EndingQty
                        });
                    }
                }

                var inventoryReportCost = from d in repInventoryReportCostModels
                                          group d by new
                                          {
                                              d.BranchId,
                                              d.Branch,
                                              d.ItemId,
                                              d.Barcode,
                                              d.ItemDescription,
                                              d.UnitId,
                                              d.Unit,
                                              d.Cost,
                                              d.Category
                                          }
                                          into g
                                          select new RepInventoryReportCostModel
                                          {
                                              BranchId = g.Key.BranchId,
                                              Branch = g.Key.Branch,
                                              ItemId = g.Key.ItemId,
                                              Barcode = g.Key.Barcode,
                                              ItemDescription = g.Key.ItemDescription,
                                              Category = g.Key.Category,
                                              UnitId = g.Key.UnitId,
                                              Unit = g.Key.Unit,
                                              Cost = g.Key.Cost,
                                              BeginningQty = g.Sum(a => a.BeginningQty),
                                              InQty = g.Sum(a => a.InQty),
                                              OutQty = g.Sum(a => a.OutQty),
                                              EndingQty = g.Sum(a => a.EndingQty),
                                              CostAmount = g.Sum(a => a.CostAmount),
                                          };
                return inventoryReportCost.ToList();
            }
            else if (branchId == 0 && itemId != 0)
            {
                var beginningInventory = from d in db.TrnInventories
                                         where d.InventoryDate < dateStart
                                         && d.ItemId == itemId
                                         && d.MstArticle.IsInventory == true
                                         && d.MstArticle.IsLocked == true
                                         group d by new
                                         {
                                             d.BranchId,
                                             d.MstBranch.Branch,
                                             d.ItemId,
                                             d.MstArticle.ManualArticleCode,
                                             d.MstArticle.Article,
                                             d.MstArticle.UnitId,
                                             d.MstArticle.MstUnit.Unit,
                                             d.MstArticle.Cost,
                                             d.MstArticle.Category
                                         }
                                         into g
                                         select new
                                         {
                                             BranchId = g.Key.BranchId,
                                             Branch = g.Key.Branch,
                                             ItemId = g.Key.ItemId,
                                             Barcode = g.Key.ManualArticleCode,
                                             ItemDescription = g.Key.Article,
                                             Category = g.Key.Category,
                                             UnitId = g.Key.UnitId,
                                             Unit = g.Key.Unit,
                                             Cost = g.Key.Cost,
                                             BegQty = g.Sum(a => a.Quantity)
                                         };
                if (beginningInventory.Any())
                {
                    foreach (var beginning in beginningInventory)
                    {
                        repInventoryReportCostModels.Add(new RepInventoryReportCostModel
                        {
                            BranchId = beginning.BranchId,
                            Branch = beginning.Branch,
                            ItemId = beginning.ItemId,
                            Barcode = beginning.Barcode,
                            ItemDescription = beginning.ItemDescription,
                            Category = beginning.Category,
                            UnitId = beginning.UnitId,
                            Unit = beginning.Unit,
                            Cost = beginning.Cost,
                            BeginningQty = beginning.BegQty,
                            InQty = 0,
                            OutQty = 0,
                            EndingQty = beginning.BegQty,
                            CostAmount = beginning.Cost * beginning.BegQty
                        });
                    }
                }

                var currentInventory = from d in db.TrnInventories
                                       where d.InventoryDate >= dateStart
                                       && d.InventoryDate <= dateEnd
                                       && d.ItemId == itemId
                                       && d.MstArticle.IsInventory == true
                                       && d.MstArticle.IsLocked == true
                                       group d by new
                                       {
                                           d.BranchId,
                                           d.MstBranch.Branch,
                                           d.ItemId,
                                           d.MstArticle.ManualArticleCode,
                                           d.MstArticle.Article,
                                           d.MstArticle.UnitId,
                                           d.MstArticle.MstUnit.Unit,
                                           d.MstArticle.Cost,
                                           d.MstArticle.Category
                                       }
                                       into g
                                       select new
                                       {
                                           BranchId = g.Key.BranchId,
                                           Branch = g.Key.Branch,
                                           ItemId = g.Key.ItemId,
                                           Barcode = g.Key.ManualArticleCode,
                                           ItemDescription = g.Key.Article,
                                           Category = g.Key.Category,
                                           UnitId = g.Key.UnitId,
                                           Unit = g.Key.Unit,
                                           Cost = g.Key.Cost,
                                           InQty = g.Sum(a => a.QuantityIn),
                                           OutQty = g.Sum(a => a.QuantityOut),
                                           EndingQty = g.Sum(a => a.Quantity)
                                       };
                if (currentInventory.Any())
                {
                    foreach (var current in currentInventory)
                    {
                        repInventoryReportCostModels.Add(new RepInventoryReportCostModel
                        {
                            BranchId = current.BranchId,
                            Branch = current.Branch,
                            ItemId = current.ItemId,
                            Barcode = current.Barcode,
                            ItemDescription = current.ItemDescription,
                            Category = current.Category,
                            UnitId = current.UnitId,
                            Unit = current.Unit,
                            Cost = current.Cost,
                            BeginningQty = 0,
                            InQty = current.InQty,
                            OutQty = current.OutQty,
                            EndingQty = current.EndingQty,
                            CostAmount = current.Cost * current.EndingQty
                        });
                    }
                }

                var inventoryReportCost = from d in repInventoryReportCostModels
                                          group d by new
                                          {
                                              d.BranchId,
                                              d.Branch,
                                              d.ItemId,
                                              d.Barcode,
                                              d.ItemDescription,
                                              d.UnitId,
                                              d.Unit,
                                              d.Cost,
                                              d.Category
                                          }
                                          into g
                                          select new RepInventoryReportCostModel
                                          {
                                              BranchId = g.Key.BranchId,
                                              Branch = g.Key.Branch,
                                              ItemId = g.Key.ItemId,
                                              Barcode = g.Key.Barcode,
                                              ItemDescription = g.Key.ItemDescription,
                                              Category = g.Key.Category,
                                              UnitId = g.Key.UnitId,
                                              Unit = g.Key.Unit,
                                              Cost = g.Key.Cost,
                                              BeginningQty = g.Sum(a => a.BeginningQty),
                                              InQty = g.Sum(a => a.InQty),
                                              OutQty = g.Sum(a => a.OutQty),
                                              EndingQty = g.Sum(a => a.EndingQty),
                                              CostAmount = g.Sum(a => a.CostAmount),
                                          };
                return inventoryReportCost.ToList();
            }
            else
            {
                return null;
            }
        }
        public List<RepInventoryReportPriceModel> InventoryReportPrice(string startDate, string endDate, int branchId, int itemId)
        {
            DateTime dateStart = Convert.ToDateTime(startDate + " " + "12:00:00 am");
            DateTime dateEnd = Convert.ToDateTime(endDate + " " + "11:59:59 pm");
            List<RepInventoryReportPriceModel> repInventoryReportPriceModels = new List<RepInventoryReportPriceModel>();
            if (branchId != 0 && itemId != 0)
            {
                var beginningInventory = from d in db.TrnInventories
                                         where d.InventoryDate < dateStart
                                         && d.BranchId == branchId
                                         && d.ItemId == itemId
                                         && d.MstArticle.IsInventory == true
                                         && d.MstArticle.IsLocked == true
                                         group d by new
                                         {
                                             d.BranchId,
                                             d.MstBranch.Branch,
                                             d.ItemId,
                                             d.MstArticle.ManualArticleCode,
                                             d.MstArticle.Article,
                                             d.MstArticle.UnitId,
                                             d.MstArticle.MstUnit.Unit,
                                             d.MstArticle.Price,
                                             d.MstArticle.Category
                                         }
                                     into g
                                         select new
                                         {
                                             BranchId = g.Key.BranchId,
                                             Branch = g.Key.Branch,
                                             ItemId = g.Key.ItemId,
                                             Barcode = g.Key.ManualArticleCode,
                                             ItemDescription = g.Key.Article,
                                             Category = g.Key.Category,
                                             UnitId = g.Key.UnitId,
                                             Unit = g.Key.Unit,
                                             Price = g.Key.Price,
                                             BegQty = g.Sum(a => a.Quantity)
                                         };
                if (beginningInventory.Any())
                {
                    foreach (var beginning in beginningInventory)
                    {
                        repInventoryReportPriceModels.Add(new RepInventoryReportPriceModel
                        {
                            BranchId = beginning.BranchId,
                            Branch = beginning.Branch,
                            ItemId = beginning.ItemId,
                            Barcode = beginning.Barcode,
                            ItemDescription = beginning.ItemDescription,
                            Category = beginning.Category,
                            UnitId = beginning.UnitId,
                            Unit = beginning.Unit,
                            Price = beginning.Price,
                            BeginningQty = beginning.BegQty,
                            InQty = 0,
                            OutQty = 0,
                            EndingQty = beginning.BegQty,
                            SellingAmount = beginning.Price * beginning.BegQty
                        });
                    }
                }

                var currentInventory = from d in db.TrnInventories
                                       where d.InventoryDate >= dateStart
                                       && d.InventoryDate <= dateEnd
                                       && d.BranchId == branchId
                                       && d.ItemId == itemId
                                       && d.MstArticle.IsInventory == true
                                       && d.MstArticle.IsLocked == true
                                       group d by new
                                       {
                                           d.BranchId,
                                           d.MstBranch.Branch,
                                           d.ItemId,
                                           d.MstArticle.ManualArticleCode,
                                           d.MstArticle.Article,
                                           d.MstArticle.UnitId,
                                           d.MstArticle.MstUnit.Unit,
                                           d.MstArticle.Price,
                                           d.MstArticle.Category
                                       }
                                         into g
                                       select new
                                       {
                                           BranchId = g.Key.BranchId,
                                           Branch = g.Key.Branch,
                                           ItemId = g.Key.ItemId,
                                           Barcode = g.Key.ManualArticleCode,
                                           ItemDescription = g.Key.Article,
                                           Category = g.Key.Category,
                                           UnitId = g.Key.UnitId,
                                           Unit = g.Key.Unit,
                                           Price = g.Key.Price,
                                           InQty = g.Sum(a => a.QuantityIn),
                                           OutQty = g.Sum(a => a.QuantityOut),
                                           EndingQty = g.Sum(a => a.Quantity)
                                       };
                if (currentInventory.Any())
                {
                    foreach (var current in currentInventory)
                    {
                        repInventoryReportPriceModels.Add(new RepInventoryReportPriceModel
                        {
                            BranchId = current.BranchId,
                            Branch = current.Branch,
                            ItemId = current.ItemId,
                            Barcode = current.Barcode,
                            ItemDescription = current.ItemDescription,
                            Category = current.Category,
                            UnitId = current.UnitId,
                            Unit = current.Unit,
                            Price = current.Price,
                            BeginningQty = 0,
                            InQty = current.InQty,
                            OutQty = current.OutQty,
                            EndingQty = current.EndingQty,
                            SellingAmount = current.Price * current.EndingQty
                        });
                    }
                }

                var inventoryReportPrice = from d in repInventoryReportPriceModels
                                           group d by new
                                           {
                                               d.BranchId,
                                               d.Branch,
                                               d.ItemId,
                                               d.Barcode,
                                               d.ItemDescription,
                                               d.UnitId,
                                               d.Unit,
                                               d.Price,
                                               d.Category
                                           }
                                          into g
                                           select new RepInventoryReportPriceModel
                                           {
                                               BranchId = g.Key.BranchId,
                                               Branch = g.Key.Branch,
                                               ItemId = g.Key.ItemId,
                                               Barcode = g.Key.Barcode,
                                               ItemDescription = g.Key.ItemDescription,
                                               Category = g.Key.Category,
                                               UnitId = g.Key.UnitId,
                                               Unit = g.Key.Unit,
                                               Price = g.Key.Price,
                                               BeginningQty = g.Sum(a => a.BeginningQty),
                                               InQty = g.Sum(a => a.InQty),
                                               OutQty = g.Sum(a => a.OutQty),
                                               EndingQty = g.Sum(a => a.EndingQty),
                                               SellingAmount = g.Sum(a => a.SellingAmount)
                                           };
                return inventoryReportPrice.ToList();
            }
            else if (branchId != 0 && itemId == 0)
            {
                var beginningInventory = from d in db.TrnInventories
                                         where d.InventoryDate < dateStart
                                         && d.BranchId == branchId
                                         && d.MstArticle.IsInventory == true
                                         && d.MstArticle.IsLocked == true
                                         group d by new
                                         {
                                             d.BranchId,
                                             d.MstBranch.Branch,
                                             d.ItemId,
                                             d.MstArticle.ManualArticleCode,
                                             d.MstArticle.Article,
                                             d.MstArticle.UnitId,
                                             d.MstArticle.MstUnit.Unit,
                                             d.MstArticle.Price,
                                             d.MstArticle.Category
                                         }
                                         into g
                                         select new
                                         {
                                             BranchId = g.Key.BranchId,
                                             Branch = g.Key.Branch,
                                             ItemId = g.Key.ItemId,
                                             Barcode = g.Key.ManualArticleCode,
                                             ItemDescription = g.Key.Article,
                                             Category = g.Key.Category,
                                             UnitId = g.Key.UnitId,
                                             Unit = g.Key.Unit,
                                             Price = g.Key.Price,
                                             BegQty = g.Sum(a => a.Quantity)
                                         };
                if (beginningInventory.Any())
                {
                    foreach (var beginning in beginningInventory)
                    {
                        repInventoryReportPriceModels.Add(new RepInventoryReportPriceModel
                        {
                            BranchId = beginning.BranchId,
                            Branch = beginning.Branch,
                            ItemId = beginning.ItemId,
                            Barcode = beginning.Barcode,
                            ItemDescription = beginning.ItemDescription,
                            Category = beginning.Category,
                            UnitId = beginning.UnitId,
                            Unit = beginning.Unit,
                            Price = beginning.Price,
                            BeginningQty = beginning.BegQty,
                            InQty = 0,
                            OutQty = 0,
                            EndingQty = beginning.BegQty,
                            SellingAmount = beginning.Price * beginning.BegQty
                        });
                    }
                }

                var currentInventory = from d in db.TrnInventories
                                       where d.InventoryDate >= dateStart
                                       && d.InventoryDate <= dateEnd
                                       && d.BranchId == branchId
                                       && d.MstArticle.IsInventory == true
                                       && d.MstArticle.IsLocked == true
                                       group d by new
                                       {
                                           d.BranchId,
                                           d.MstBranch.Branch,
                                           d.ItemId,
                                           d.MstArticle.ManualArticleCode,
                                           d.MstArticle.Article,
                                           d.MstArticle.UnitId,
                                           d.MstArticle.MstUnit.Unit,
                                           d.MstArticle.Price,
                                           d.MstArticle.Category
                                       }
                                       into g
                                       select new
                                       {
                                           BranchId = g.Key.BranchId,
                                           Branch = g.Key.Branch,
                                           ItemId = g.Key.ItemId,
                                           Barcode = g.Key.ManualArticleCode,
                                           ItemDescription = g.Key.Article,
                                           Category = g.Key.Category,
                                           UnitId = g.Key.UnitId,
                                           Unit = g.Key.Unit,
                                           Price = g.Key.Price,
                                           InQty = g.Sum(a => a.QuantityIn),
                                           OutQty = g.Sum(a => a.QuantityOut),
                                           EndingQty = g.Sum(a => a.Quantity)
                                       };
                if (currentInventory.Any())
                {
                    foreach (var current in currentInventory)
                    {
                        repInventoryReportPriceModels.Add(new RepInventoryReportPriceModel
                        {
                            BranchId = current.BranchId,
                            Branch = current.Branch,
                            ItemId = current.ItemId,
                            Barcode = current.Barcode,
                            ItemDescription = current.ItemDescription,
                            Category = current.Category,
                            UnitId = current.UnitId,
                            Unit = current.Unit,
                            Price = current.Price,
                            BeginningQty = 0,
                            InQty = current.InQty,
                            OutQty = current.OutQty,
                            EndingQty = current.EndingQty,
                            SellingAmount = current.Price * current.EndingQty
                        });
                    }
                }

                var inventoryReportPrice = from d in repInventoryReportPriceModels
                                           group d by new
                                           {
                                               d.BranchId,
                                               d.Branch,
                                               d.ItemId,
                                               d.Barcode,
                                               d.ItemDescription,
                                               d.UnitId,
                                               d.Unit,
                                               d.Price,
                                               d.Category
                                           }
                                          into g
                                           select new RepInventoryReportPriceModel
                                           {
                                               BranchId = g.Key.BranchId,
                                               Branch = g.Key.Branch,
                                               ItemId = g.Key.ItemId,
                                               Barcode = g.Key.Barcode,
                                               ItemDescription = g.Key.ItemDescription,
                                               Category = g.Key.Category,
                                               UnitId = g.Key.UnitId,
                                               Unit = g.Key.Unit,
                                               Price = g.Key.Price,
                                               BeginningQty = g.Sum(a => a.BeginningQty),
                                               InQty = g.Sum(a => a.InQty),
                                               OutQty = g.Sum(a => a.OutQty),
                                               EndingQty = g.Sum(a => a.EndingQty),
                                               SellingAmount = g.Sum(a => a.SellingAmount)
                                           };
                return inventoryReportPrice.ToList();
            }
            else if (branchId == 0 && itemId == 0)
            {
                var beginningInventory = from d in db.TrnInventories
                                         where d.InventoryDate < dateStart
                                         && d.MstArticle.IsInventory == true
                                         && d.MstArticle.IsLocked == true
                                         group d by new
                                         {
                                             d.BranchId,
                                             d.MstBranch.Branch,
                                             d.ItemId,
                                             d.MstArticle.ManualArticleCode,
                                             d.MstArticle.Article,
                                             d.MstArticle.UnitId,
                                             d.MstArticle.MstUnit.Unit,
                                             d.MstArticle.Price,
                                             d.MstArticle.Category
                                         }
                                         into g
                                         select new
                                         {
                                             BranchId = g.Key.BranchId,
                                             Branch = g.Key.Branch,
                                             ItemId = g.Key.ItemId,
                                             Barcode = g.Key.ManualArticleCode,
                                             ItemDescription = g.Key.Article,
                                             Category = g.Key.Category,
                                             UnitId = g.Key.UnitId,
                                             Unit = g.Key.Unit,
                                             Price = g.Key.Price,
                                             BegQty = g.Sum(a => a.Quantity)
                                         };
                if (beginningInventory.Any())
                {
                    foreach (var beginning in beginningInventory)
                    {
                        repInventoryReportPriceModels.Add(new RepInventoryReportPriceModel
                        {
                            BranchId = beginning.BranchId,
                            Branch = beginning.Branch,
                            ItemId = beginning.ItemId,
                            Barcode = beginning.Barcode,
                            ItemDescription = beginning.ItemDescription,
                            Category = beginning.Category,
                            UnitId = beginning.UnitId,
                            Unit = beginning.Unit,
                            Price = beginning.Price,
                            BeginningQty = beginning.BegQty,
                            InQty = 0,
                            OutQty = 0,
                            EndingQty = beginning.BegQty,
                            SellingAmount = beginning.Price * beginning.BegQty
                        });
                    }
                }

                var currentInventory = from d in db.TrnInventories
                                       where d.InventoryDate >= dateStart
                                       && d.InventoryDate <= dateEnd
                                       && d.MstArticle.IsInventory == true
                                       && d.MstArticle.IsLocked == true
                                       group d by new
                                       {
                                           d.BranchId,
                                           d.MstBranch.Branch,
                                           d.ItemId,
                                           d.MstArticle.ManualArticleCode,
                                           d.MstArticle.Article,
                                           d.MstArticle.UnitId,
                                           d.MstArticle.MstUnit.Unit,
                                           d.MstArticle.Price,
                                           d.MstArticle.Category
                                       }
                                       into g
                                       select new
                                       {
                                           BranchId = g.Key.BranchId,
                                           Branch = g.Key.Branch,
                                           ItemId = g.Key.ItemId,
                                           Barcode = g.Key.ManualArticleCode,
                                           ItemDescription = g.Key.Article,
                                           Category = g.Key.Category,
                                           UnitId = g.Key.UnitId,
                                           Unit = g.Key.Unit,
                                           Price = g.Key.Price,
                                           InQty = g.Sum(a => a.QuantityIn),
                                           OutQty = g.Sum(a => a.QuantityOut),
                                           EndingQty = g.Sum(a => a.Quantity)
                                       };
                if (currentInventory.Any())
                {
                    foreach (var current in currentInventory)
                    {
                        repInventoryReportPriceModels.Add(new RepInventoryReportPriceModel
                        {
                            BranchId = current.BranchId,
                            Branch = current.Branch,
                            ItemId = current.ItemId,
                            Barcode = current.Barcode,
                            ItemDescription = current.ItemDescription,
                            Category = current.Category,
                            UnitId = current.UnitId,
                            Unit = current.Unit,
                            Price = current.Price,
                            BeginningQty = 0,
                            InQty = current.InQty,
                            OutQty = current.OutQty,
                            EndingQty = current.EndingQty,
                            SellingAmount = current.Price * current.EndingQty
                        });
                    }
                }

                var inventoryReportPrice = from d in repInventoryReportPriceModels
                                           group d by new
                                           {
                                               d.BranchId,
                                               d.Branch,
                                               d.ItemId,
                                               d.Barcode,
                                               d.ItemDescription,
                                               d.UnitId,
                                               d.Unit,
                                               d.Price,
                                               d.Category
                                           }
                                          into g
                                           select new RepInventoryReportPriceModel
                                           {
                                               BranchId = g.Key.BranchId,
                                               Branch = g.Key.Branch,
                                               ItemId = g.Key.ItemId,
                                               Barcode = g.Key.Barcode,
                                               ItemDescription = g.Key.ItemDescription,
                                               Category = g.Key.Category,
                                               UnitId = g.Key.UnitId,
                                               Unit = g.Key.Unit,
                                               Price = g.Key.Price,
                                               BeginningQty = g.Sum(a => a.BeginningQty),
                                               InQty = g.Sum(a => a.InQty),
                                               OutQty = g.Sum(a => a.OutQty),
                                               EndingQty = g.Sum(a => a.EndingQty),
                                               SellingAmount = g.Sum(a => a.SellingAmount)
                                           };
                return inventoryReportPrice.ToList();
            }
            else if (branchId == 0 && itemId != 0)
            {
                var beginningInventory = from d in db.TrnInventories
                                         where d.InventoryDate < dateStart
                                         && d.ItemId == itemId
                                         && d.MstArticle.IsInventory == true
                                         && d.MstArticle.IsLocked == true
                                         group d by new
                                         {
                                             d.BranchId,
                                             d.MstBranch.Branch,
                                             d.ItemId,
                                             d.MstArticle.ManualArticleCode,
                                             d.MstArticle.Article,
                                             d.MstArticle.UnitId,
                                             d.MstArticle.MstUnit.Unit,
                                             d.MstArticle.Price,
                                             d.MstArticle.Category
                                         }
                                         into g
                                         select new
                                         {
                                             BranchId = g.Key.BranchId,
                                             Branch = g.Key.Branch,
                                             ItemId = g.Key.ItemId,
                                             Barcode = g.Key.ManualArticleCode,
                                             ItemDescription = g.Key.Article,
                                             Category = g.Key.Category,
                                             UnitId = g.Key.UnitId,
                                             Unit = g.Key.Unit,
                                             Price = g.Key.Price,
                                             BegQty = g.Sum(a => a.Quantity)
                                         };
                if (beginningInventory.Any())
                {
                    foreach (var beginning in beginningInventory)
                    {
                        repInventoryReportPriceModels.Add(new RepInventoryReportPriceModel
                        {
                            BranchId = beginning.BranchId,
                            Branch = beginning.Branch,
                            ItemId = beginning.ItemId,
                            Barcode = beginning.Barcode,
                            ItemDescription = beginning.ItemDescription,
                            Category = beginning.Category,
                            UnitId = beginning.UnitId,
                            Unit = beginning.Unit,
                            Price = beginning.Price,
                            BeginningQty = beginning.BegQty,
                            InQty = 0,
                            OutQty = 0,
                            EndingQty = beginning.BegQty,
                            SellingAmount = beginning.Price * beginning.BegQty
                        });
                    }
                }

                var currentInventory = from d in db.TrnInventories
                                       where d.InventoryDate >= dateStart
                                       && d.InventoryDate <= dateEnd
                                       && d.ItemId == itemId
                                       && d.MstArticle.IsInventory == true
                                       && d.MstArticle.IsLocked == true
                                       group d by new
                                       {
                                           d.BranchId,
                                           d.MstBranch.Branch,
                                           d.ItemId,
                                           d.MstArticle.ManualArticleCode,
                                           d.MstArticle.Article,
                                           d.MstArticle.UnitId,
                                           d.MstArticle.MstUnit.Unit,
                                           d.MstArticle.Price,
                                           d.MstArticle.Category
                                       }
                                       into g
                                       select new
                                       {
                                           BranchId = g.Key.BranchId,
                                           Branch = g.Key.Branch,
                                           ItemId = g.Key.ItemId,
                                           Barcode = g.Key.ManualArticleCode,
                                           ItemDescription = g.Key.Article,
                                           Category = g.Key.Category,
                                           UnitId = g.Key.UnitId,
                                           Unit = g.Key.Unit,
                                           Price = g.Key.Price,
                                           InQty = g.Sum(a => a.QuantityIn),
                                           OutQty = g.Sum(a => a.QuantityOut),
                                           EndingQty = g.Sum(a => a.Quantity)
                                       };
                if (currentInventory.Any())
                {
                    foreach (var current in currentInventory)
                    {
                        repInventoryReportPriceModels.Add(new RepInventoryReportPriceModel
                        {
                            BranchId = current.BranchId,
                            Branch = current.Branch,
                            ItemId = current.ItemId,
                            Barcode = current.Barcode,
                            ItemDescription = current.ItemDescription,
                            Category = current.Category,
                            UnitId = current.UnitId,
                            Unit = current.Unit,
                            Price = current.Price,
                            BeginningQty = 0,
                            InQty = current.InQty,
                            OutQty = current.OutQty,
                            EndingQty = current.EndingQty,
                            SellingAmount = current.Price * current.EndingQty
                        });
                    }
                }

                var inventoryReportPrice = from d in repInventoryReportPriceModels
                                           group d by new
                                           {
                                               d.BranchId,
                                               d.Branch,
                                               d.ItemId,
                                               d.Barcode,
                                               d.ItemDescription,
                                               d.UnitId,
                                               d.Unit,
                                               d.Price,
                                               d.Category
                                           }
                                          into g
                                           select new RepInventoryReportPriceModel
                                           {
                                               BranchId = g.Key.BranchId,
                                               Branch = g.Key.Branch,
                                               ItemId = g.Key.ItemId,
                                               Barcode = g.Key.Barcode,
                                               ItemDescription = g.Key.ItemDescription,
                                               Category = g.Key.Category,
                                               UnitId = g.Key.UnitId,
                                               Unit = g.Key.Unit,
                                               Price = g.Key.Price,
                                               BeginningQty = g.Sum(a => a.BeginningQty),
                                               InQty = g.Sum(a => a.InQty),
                                               OutQty = g.Sum(a => a.OutQty),
                                               EndingQty = g.Sum(a => a.EndingQty),
                                               SellingAmount = g.Sum(a => a.SellingAmount),
                                           };
                return inventoryReportPrice.ToList();
            }
            else
            {
                return null;
            }
        }
        public List<MstArticleModel> ItemList(int itemGroupId)
        {
            if (itemGroupId != 0)
            {
                var items = from d in db.MstArticles
                            where d.ArticleTypeId == 1
                            && d.IsLocked == true
                            && d.ArticleGroupId == itemGroupId
                            select new MstArticleModel
                            {
                                Id = d.Id,
                                ArticleCode = d.ArticleCode,
                                ManualArticleCode = d.ManualArticleCode,
                                Article = d.Article,
                                Category = d.Category,
                                UnitId = d.UnitId,
                                Unit = d.MstUnit.Unit,
                                Cost = string.Format("{0:#,0.00}", d.Cost),
                                Price = string.Format("{0:#,0.00}", d.Price)
                            };

                return items.ToList();
            }
            else
            {
                var items = from d in db.MstArticles
                            where d.ArticleTypeId == 1
                            && d.IsLocked == true
                            select new MstArticleModel
                            {
                                Id = d.Id,
                                ArticleCode = d.ArticleCode,
                                ManualArticleCode = d.ManualArticleCode,
                                Article = d.Article,
                                Category = d.Category,
                                UnitId = d.UnitId,
                                Unit = d.MstUnit.Unit,
                                Cost = string.Format("{0:#,0.00}", d.Cost),
                                Price = string.Format("{0:#,0.00}", d.Price)
                            };

                return items.ToList();
            }
        }
        public List<RepInventoryReportStockInDetailReportModel> StockInDetailReport(string startDate, string endDate, int branchId)
        {
            if (branchId != 0)
            {
                var stockInItems = from d in db.TrnStockInItems
                                   where d.TrnStockIn.IsLocked == true
                                   && d.TrnStockIn.INDate >= Convert.ToDateTime(startDate)
                                   && d.TrnStockIn.INDate <= Convert.ToDateTime(endDate)
                                   && d.TrnStockIn.BranchId == branchId
                                   select new RepInventoryReportStockInDetailReportModel
                                   {
                                       BranchId = d.TrnStockIn.BranchId,
                                       Branch = d.TrnStockIn.MstBranch.Branch,
                                       INId = d.INId,
                                       INNumber = d.TrnStockIn.INNumber,
                                       INDate = d.TrnStockIn.INDate.ToShortDateString(),
                                       ItemId = d.ItemId,
                                       Barcode = d.MstArticle.ManualArticleCode,
                                       ItemDescription = d.MstArticle.Article,
                                       Quantity = d.Quantity,
                                       UnitId = d.UnitId,
                                       Unit = d.MstUnit.Unit,
                                       Cost = d.Cost,
                                       TotalAmount = d.Amount
                                   };
                return stockInItems.OrderBy(a => a.INNumber).ToList();
            }
            else
            {
                var stockInItems = from d in db.TrnStockInItems
                                   where d.TrnStockIn.IsLocked == true
                                   && d.TrnStockIn.INDate >= Convert.ToDateTime(startDate)
                                   && d.TrnStockIn.INDate <= Convert.ToDateTime(endDate)
                                   select new RepInventoryReportStockInDetailReportModel
                                   {
                                       BranchId = d.TrnStockIn.BranchId,
                                       Branch = d.TrnStockIn.MstBranch.Branch,
                                       INId = d.INId,
                                       INNumber = d.TrnStockIn.INNumber,
                                       INDate = d.TrnStockIn.INDate.ToShortDateString(),
                                       ItemId = d.ItemId,
                                       Barcode = d.MstArticle.ManualArticleCode,
                                       ItemDescription = d.MstArticle.Article,
                                       Quantity = d.Quantity,
                                       UnitId = d.UnitId,
                                       Unit = d.MstUnit.Unit,
                                       Cost = d.Cost,
                                       TotalAmount = d.Amount
                                   };
                return stockInItems.OrderBy(a => a.INNumber).ToList();
            }
        }
        public List<RepInventoryReportStockOutDetailReportModel> StockOutDetailReport(string startDate, string endDate, int branchId)
        {
            if (branchId != 0)
            {
                var stockOutItems = from d in db.TrnStockOutItems
                                    where d.TrnStockOut.IsLocked == true
                                    && d.TrnStockOut.OTDate >= Convert.ToDateTime(startDate)
                                    && d.TrnStockOut.OTDate <= Convert.ToDateTime(endDate)
                                    && d.TrnStockOut.BranchId == branchId
                                    select new RepInventoryReportStockOutDetailReportModel
                                    {
                                        BranchId = d.TrnStockOut.BranchId,
                                        Branch = d.TrnStockOut.MstBranch.Branch,
                                        OTId = d.OTId,
                                        OTNumber = d.TrnStockOut.OTNumber,
                                        OTDate = d.TrnStockOut.OTDate.ToShortDateString(),
                                        ItemId = d.ItemId,
                                        Barcode = d.MstArticle.ManualArticleCode,
                                        ItemDescription = d.MstArticle.Article,
                                        Quantity = d.Quantity,
                                        UnitId = d.UnitId,
                                        Unit = d.MstUnit.Unit,
                                        Cost = d.Cost,
                                        TotalAmount = d.Amount
                                    };
                return stockOutItems.OrderBy(a => a.OTNumber).ToList();
            }
            else
            {
                var stockOutItems = from d in db.TrnStockOutItems
                                    where d.TrnStockOut.IsLocked == true
                                    && d.TrnStockOut.OTDate >= Convert.ToDateTime(startDate)
                                    && d.TrnStockOut.OTDate <= Convert.ToDateTime(endDate)
                                    select new RepInventoryReportStockOutDetailReportModel
                                    {
                                        BranchId = d.TrnStockOut.BranchId,
                                        Branch = d.TrnStockOut.MstBranch.Branch,
                                        OTId = d.OTId,
                                        OTNumber = d.TrnStockOut.OTNumber,
                                        OTDate = d.TrnStockOut.OTDate.ToShortDateString(),
                                        ItemId = d.ItemId,
                                        Barcode = d.MstArticle.ManualArticleCode,
                                        ItemDescription = d.MstArticle.Article,
                                        Quantity = d.Quantity,
                                        UnitId = d.UnitId,
                                        Unit = d.MstUnit.Unit,
                                        Cost = d.Cost,
                                        TotalAmount = d.Amount
                                    };
                return stockOutItems.OrderBy(a => a.OTNumber).ToList();
            }
        }
        public List<RepInventoryReportStockCardModel> StockCardReport(string startDate, string endDate, int branchId, int itemId)
        {
            DateTime dateStart = Convert.ToDateTime(startDate + " " + "12:00:00 am");
            DateTime dateEnd = Convert.ToDateTime(endDate + " " + "11:59:59 pm");
            List<RepInventoryReportStockCardModel> listStockCardReport = new List<RepInventoryReportStockCardModel>();
            if(branchId != 0)
            {
                var beginningInventory = from d in db.TrnInventories
                                         where d.InventoryDate < dateStart
                                         && d.ItemId == itemId
                                         && d.MstArticle.IsInventory == true
                                         && d.MstArticle.IsLocked == true
                                         && d.BranchId == branchId
                                         group d by new
                                         {
                                             d.ItemId,
                                             d.MstArticle.ManualArticleCode,
                                             d.MstArticle.Article,
                                             d.MstArticle.UnitId,
                                             d.MstArticle.MstUnit.Unit
                                         }
                                     into g
                                         select new RepInventoryReportStockCardModel
                                         {
                                             InventoryDate = Convert.ToDateTime(startDate),
                                             Document = "Beginning",
                                             DocumentNo = "NA",
                                             ItemId = g.Key.ItemId,
                                             Barcode = g.Key.ManualArticleCode,
                                             ItemDescription = g.Key.Article,
                                             UnitId = g.Key.UnitId,
                                             Unit = g.Key.Unit,
                                             BeginningQty = g.Sum(a => a.Quantity),
                                             InQty = 0,
                                             OutQty = 0,
                                             EndingQty = g.Sum(a => a.Quantity)
                                         };
                if (beginningInventory.Any())
                {
                    foreach (var beginning in beginningInventory)
                    {
                        listStockCardReport.Add(new RepInventoryReportStockCardModel
                        {
                            InventoryDate = beginning.InventoryDate,
                            Document = beginning.Document,
                            DocumentNo = beginning.DocumentNo,
                            ItemId = beginning.ItemId,
                            Barcode = beginning.Barcode,
                            ItemDescription = beginning.ItemDescription,
                            UnitId = beginning.UnitId,
                            Unit = beginning.Unit,
                            BeginningQty = beginning.BeginningQty,
                            InQty = 0,
                            OutQty = 0,
                            EndingQty = beginning.EndingQty
                        });
                    }
                }
                var currentInventory = from d in db.TrnInventories.OrderBy(a => a.InventoryDate)
                                       where d.InventoryDate >= dateStart
                                       && d.InventoryDate <= dateEnd
                                       && d.ItemId == itemId
                                       && d.MstArticle.IsInventory == true
                                       && d.MstArticle.IsLocked == true
                                       && d.BranchId == branchId
                                       select new RepInventoryReportStockCardModel
                                       {
                                           InventoryDate = d.InventoryDate,
                                           Document = d.SIId != null ? "Charge" : d.INId != null ? "Stock-In" : d.OTId != null ? "Stock-Out" : "Return",
                                           DocumentNo = d.SIId != null ? d.TrnSalesInvoice.SINumber : d.INId != null ? d.TrnStockIn.INNumber : d.OTId != null ? d.TrnStockOut.OTNumber : d.TrnReturn.ReturnNumber,
                                           ItemId = d.ItemId,
                                           Barcode = d.MstArticle.ManualArticleCode,
                                           ItemDescription = d.MstArticle.Article,
                                           UnitId = d.MstArticle.UnitId,
                                           Unit = d.MstArticle.MstUnit.Unit,
                                           BeginningQty = 0,
                                           InQty = d.QuantityIn,
                                           OutQty = d.QuantityOut,
                                           EndingQty = d.Quantity
                                       };
                if (currentInventory.Any())
                {
                    foreach (var current in currentInventory)
                    {
                        listStockCardReport.Add(new RepInventoryReportStockCardModel
                        {
                            InventoryDate = current.InventoryDate,
                            Document = current.Document,
                            DocumentNo = current.DocumentNo,
                            ItemId = current.ItemId,
                            Barcode = current.Barcode,
                            ItemDescription = current.ItemDescription,
                            UnitId = current.UnitId,
                            Unit = current.Unit,
                            BeginningQty = current.BeginningQty,
                            InQty = current.InQty,
                            OutQty = current.OutQty,
                            EndingQty = current.EndingQty
                        });
                    }
                }
                return listStockCardReport.ToList();
            }
            else
            {
                var beginningInventory = from d in db.TrnInventories
                                         where d.InventoryDate < dateStart
                                         && d.ItemId == itemId
                                         && d.MstArticle.IsInventory == true
                                         && d.MstArticle.IsLocked == true
                                         group d by new
                                         {
                                             d.ItemId,
                                             d.MstArticle.ManualArticleCode,
                                             d.MstArticle.Article,
                                             d.MstArticle.UnitId,
                                             d.MstArticle.MstUnit.Unit
                                         }
                                     into g
                                         select new RepInventoryReportStockCardModel
                                         {
                                             InventoryDate = Convert.ToDateTime(startDate),
                                             Document = "Beginning",
                                             DocumentNo = "NA",
                                             ItemId = g.Key.ItemId,
                                             Barcode = g.Key.ManualArticleCode,
                                             ItemDescription = g.Key.Article,
                                             UnitId = g.Key.UnitId,
                                             Unit = g.Key.Unit,
                                             BeginningQty = g.Sum(a => a.Quantity),
                                             InQty = 0,
                                             OutQty = 0,
                                             EndingQty = g.Sum(a => a.Quantity)
                                         };
                if (beginningInventory.Any())
                {
                    foreach (var beginning in beginningInventory)
                    {
                        listStockCardReport.Add(new RepInventoryReportStockCardModel
                        {
                            InventoryDate = beginning.InventoryDate,
                            Document = beginning.Document,
                            DocumentNo = beginning.DocumentNo,
                            ItemId = beginning.ItemId,
                            Barcode = beginning.Barcode,
                            ItemDescription = beginning.ItemDescription,
                            UnitId = beginning.UnitId,
                            Unit = beginning.Unit,
                            BeginningQty = beginning.BeginningQty,
                            InQty = 0,
                            OutQty = 0,
                            EndingQty = beginning.EndingQty
                        });
                    }
                }
                var currentInventory = from d in db.TrnInventories.OrderBy(a => a.InventoryDate)
                                       where d.InventoryDate >= dateStart
                                       && d.InventoryDate <= dateEnd
                                       && d.ItemId == itemId
                                       && d.MstArticle.IsInventory == true
                                       && d.MstArticle.IsLocked == true
                                       select new RepInventoryReportStockCardModel
                                       {
                                           InventoryDate = d.InventoryDate,
                                           Document = d.SIId != null ? "Charge" : d.INId != null ? "Stock-In" : d.OTId != null ? "Stock-Out" : "Return",
                                           DocumentNo = d.SIId != null ? d.TrnSalesInvoice.SINumber : d.INId != null ? d.TrnStockIn.INNumber : d.OTId != null ? d.TrnStockOut.OTNumber : d.TrnReturn.ReturnNumber,
                                           ItemId = d.ItemId,
                                           Barcode = d.MstArticle.ManualArticleCode,
                                           ItemDescription = d.MstArticle.Article,
                                           UnitId = d.MstArticle.UnitId,
                                           Unit = d.MstArticle.MstUnit.Unit,
                                           BeginningQty = 0,
                                           InQty = d.QuantityIn,
                                           OutQty = d.QuantityOut,
                                           EndingQty = d.Quantity
                                       };
                if (currentInventory.Any())
                {
                    foreach (var current in currentInventory)
                    {
                        listStockCardReport.Add(new RepInventoryReportStockCardModel
                        {
                            InventoryDate = current.InventoryDate,
                            Document = current.Document,
                            DocumentNo = current.DocumentNo,
                            ItemId = current.ItemId,
                            Barcode = current.Barcode,
                            ItemDescription = current.ItemDescription,
                            UnitId = current.UnitId,
                            Unit = current.Unit,
                            BeginningQty = current.BeginningQty,
                            InQty = current.InQty,
                            OutQty = current.OutQty,
                            EndingQty = current.EndingQty
                        });
                    }
                }
                return listStockCardReport.ToList();
            }
        }
    }
}
