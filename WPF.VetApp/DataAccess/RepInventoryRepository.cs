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
            List<RepInventoryReportCostModel> repInventoryReportCostModels = new List<RepInventoryReportCostModel>();
            if (branchId != 0 && itemId != 0)
            {
                var beginningInventory = from d in db.TrnInventories
                                         where d.InventoryDate < Convert.ToDateTime(startDate)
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
                                       where d.InventoryDate >= Convert.ToDateTime(startDate)
                                       where d.InventoryDate <= Convert.ToDateTime(endDate)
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
                                         where d.InventoryDate < Convert.ToDateTime(startDate)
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
                                       where d.InventoryDate >= Convert.ToDateTime(startDate)
                                       where d.InventoryDate <= Convert.ToDateTime(endDate)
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
                                         where d.InventoryDate < Convert.ToDateTime(startDate)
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
                                       where d.InventoryDate >= Convert.ToDateTime(startDate)
                                       where d.InventoryDate <= Convert.ToDateTime(endDate)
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
                                         where d.InventoryDate < Convert.ToDateTime(startDate)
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
                                       where d.InventoryDate >= Convert.ToDateTime(startDate)
                                       where d.InventoryDate <= Convert.ToDateTime(endDate)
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
            List<RepInventoryReportPriceModel> repInventoryReportPriceModels = new List<RepInventoryReportPriceModel>();
            if (branchId != 0 && itemId != 0)
            {
                var beginningInventory = from d in db.TrnInventories
                                         where d.InventoryDate < Convert.ToDateTime(startDate)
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
                                       where d.InventoryDate >= Convert.ToDateTime(startDate)
                                       where d.InventoryDate <= Convert.ToDateTime(endDate)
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
                                         where d.InventoryDate < Convert.ToDateTime(startDate)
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
                                       where d.InventoryDate >= Convert.ToDateTime(startDate)
                                       where d.InventoryDate <= Convert.ToDateTime(endDate)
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
                                         where d.InventoryDate < Convert.ToDateTime(startDate)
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
                                       where d.InventoryDate >= Convert.ToDateTime(startDate)
                                       where d.InventoryDate <= Convert.ToDateTime(endDate)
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
                                         where d.InventoryDate < Convert.ToDateTime(startDate)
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
                                       where d.InventoryDate >= Convert.ToDateTime(startDate)
                                       where d.InventoryDate <= Convert.ToDateTime(endDate)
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
        public List<TrnVetRecordModel> BillingPerCustomerDetails(int customerId, string startDate, string endDate)
        {
            if (customerId != 0)
            {
                var records = from d in db.TrnVetRecords
                              where d.VetRecordDate >= Convert.ToDateTime(startDate)
                              && d.VetRecordDate <= Convert.ToDateTime(endDate)
                              && d.CustomerId == customerId
                              && d.IsLocked == true
                              select new TrnVetRecordModel
                              {
                                  Id = d.Id,
                                  BranchId = d.BranchId,
                                  BranchName = d.MstBranch.Branch,
                                  VetRecordNumber = d.VetRecordNumber,
                                  VetRecordDate = d.VetRecordDate.ToShortDateString(),
                                  CustomerId = d.CustomerId,
                                  Customer = d.MstArticle.Article,
                                  ContactNumber = d.MstArticle.ContactNumber,
                                  Address = d.MstArticle.Address,
                                  PetId = d.PetId,
                                  PetName = d.MstArticlePet.PetName,
                                  Weight = string.Format("{0:#,0.00}", d.Weight),
                                  Temperature = string.Format("{0:#,0.00}", d.Temperature),
                                  Note = d.Note,
                                  DoctorNotes = d.DoctorNotes,
                                  Diagnosis = d.Diagnosis,
                                  DoctorId = d.DoctorId,
                                  Doctor = d.MstDoctor.DoctorName,
                                  IsPrinted = d.IsPrinted,
                                  IsLocked = d.IsLocked,
                                  CreatedById = d.CreatedById,
                                  CreatedByUsername = d.MstUser.UserName,
                                  CreatedDateTime = d.CreatedDateTime,
                                  UpdatedById = d.UpdatedById,
                                  UpdatedByUsername = d.MstUser1.UserName,
                                  UpdatedDateTime = d.UpdatedDateTime,
                                  BilledAmount = string.Format("{0:#,0.00}", d.BilledAmount),
                                  PaidAmount = string.Format("{0:#,0.00}", d.PaidAmount),
                                  ReturnAmount = string.Format("{0:#,0.00}", d.ReturnAmount),
                                  BalanceAmount = string.Format("{0:#,0.00}", d.BalanceAmount)
                              };
                return records.ToList();
            }
            else
            {
                var records = from d in db.TrnVetRecords
                              where d.VetRecordDate >= Convert.ToDateTime(startDate)
                              && d.VetRecordDate <= Convert.ToDateTime(endDate)
                              && d.IsLocked == true
                              select new TrnVetRecordModel
                              {
                                  Id = d.Id,
                                  BranchId = d.BranchId,
                                  BranchName = d.MstBranch.Branch,
                                  VetRecordNumber = d.VetRecordNumber,
                                  VetRecordDate = d.VetRecordDate.ToShortDateString(),
                                  CustomerId = d.CustomerId,
                                  Customer = d.MstArticle.Article,
                                  ContactNumber = d.MstArticle.ContactNumber,
                                  Address = d.MstArticle.Address,
                                  PetId = d.PetId,
                                  PetName = d.MstArticlePet.PetName,
                                  Weight = string.Format("{0:#,0.00}", d.Weight),
                                  Temperature = string.Format("{0:#,0.00}", d.Temperature),
                                  Note = d.Note,
                                  DoctorNotes = d.DoctorNotes,
                                  Diagnosis = d.Diagnosis,
                                  DoctorId = d.DoctorId,
                                  Doctor = d.MstDoctor.DoctorName,
                                  IsPrinted = d.IsPrinted,
                                  IsLocked = d.IsLocked,
                                  CreatedById = d.CreatedById,
                                  CreatedByUsername = d.MstUser.UserName,
                                  CreatedDateTime = d.CreatedDateTime,
                                  UpdatedById = d.UpdatedById,
                                  UpdatedByUsername = d.MstUser1.UserName,
                                  UpdatedDateTime = d.UpdatedDateTime,
                                  BilledAmount = string.Format("{0:#,0.00}", d.BilledAmount),
                                  PaidAmount = string.Format("{0:#,0.00}", d.PaidAmount),
                                  ReturnAmount = string.Format("{0:#,0.00}", d.ReturnAmount),
                                  BalanceAmount = string.Format("{0:#,0.00}", d.BalanceAmount)
                              };
                return records.ToList();
            }
        }
        public List<RepSalesBillPerCustomerDetailClinicItemsModel> BillingPerCustomerDetailsClinicItems(int vrId)
        {
            var clinicItems = from d in db.TrnSalesInvoiceItems.OrderBy(a => a.TrnSalesInvoice.SIDate).ThenBy(a => a.TrnSalesInvoice.SINumber)
                              where d.TrnSalesInvoice.IsLocked == true
                              && d.TrnSalesInvoice.VRId == vrId
                              select new RepSalesBillPerCustomerDetailClinicItemsModel
                              {
                                  VRId = d.TrnSalesInvoice.VRId,
                                  SINumber = d.TrnSalesInvoice.SINumber,
                                  SIDate = d.TrnSalesInvoice.SIDate.ToShortDateString(),
                                  ItemDescription = d.MstArticle.Article,
                                  Quantity = string.Format("{0:#,0.00}", d.Quantity),
                                  Amount = string.Format("{0:#,0.00}", d.Amount)
                              };
            return clinicItems.ToList();
        }
        public List<RepSalesBillPerCustomerDetailPaymentsModel> BillingPerCustomerDetailsPayments(int vrId)
        {
            var payments = from d in db.TrnCollections.OrderBy(a => a.ORDate).ThenBy(a => a.ORNumber)
                           where d.IsLocked == true
                           && d.VRId == vrId
                           select new RepSalesBillPerCustomerDetailPaymentsModel
                           {
                               VRId = d.VRId,
                               ORNumber = d.ORNumber,
                               ORDate = d.ORDate.ToShortDateString(),
                               Remarks = d.Particulars,
                               Amount = string.Format("{0:#,0.00}", d.Amount)
                           };
            return payments.ToList();
        }
        public List<MstArticleModel> CustomerList(int customerId)
        {
            if (customerId != 0)
            {
                var customers = from d in db.MstArticles
                                where d.ArticleTypeId == 2
                                && d.IsLocked == true
                                && d.Id == customerId
                                select new MstArticleModel
                                {
                                    Id = d.Id,
                                    Article = d.Article,
                                    Address = d.Address,
                                    ContactNumber = d.ContactNumber,
                                };

                return customers.ToList();
            }
            else
            {
                var customers = from d in db.MstArticles
                                where d.ArticleTypeId == 2
                                && d.IsLocked == true
                                select new MstArticleModel
                                {
                                    Id = d.Id,
                                    Article = d.Article,
                                    Address = d.Address,
                                    ContactNumber = d.ContactNumber,
                                };

                return customers.ToList();
            }
        }
        public List<MstArticlePetModel> CustomerPetList(int customerId)
        {
            var pets = from d in db.MstArticlePets
                       where d.CustomerId == customerId
                       && d.IsLocked == true
                       select new MstArticlePetModel
                       {
                           Id = d.Id,
                           CustomerId = d.CustomerId,
                           PetName = d.PetName,
                           Species = d.Species,
                           Breed = d.Breed,
                           DateOfBirth = d.DateOfBirth.ToString() != null ? Convert.ToDateTime(d.DateOfBirth.ToString()).ToShortDateString() : null,
                           Gender = d.Gender,
                       };

            return pets.ToList();
        }
        public List<RepSalesBillingItemsPerCategoryModel> BillingItemsPerCategory(string startDate, string endDate)
        {
            var invoiceItems = from d in db.TrnSalesInvoiceItems
                               where d.TrnSalesInvoice.IsLocked == true
                                && d.TrnSalesInvoice.SIDate >= Convert.ToDateTime(startDate)
                                && d.TrnSalesInvoice.SIDate <= Convert.ToDateTime(endDate)
                               select new RepSalesBillingItemsPerCategoryModel
                               {
                                   Id = d.Id,
                                   SIId = d.SIId,
                                   ItemId = d.ItemId,
                                   Barcode = d.MstArticle.ManualArticleCode,
                                   ItemDescription = d.MstArticle.Article,
                                   Category = d.MstArticle.Category,
                                   Quantity = string.Format("{0:#,0.00}", d.Quantity),
                                   Amount = string.Format("{0:#,0.00}", d.Amount)
                               };
            return invoiceItems.ToList();
        }
    }
}
