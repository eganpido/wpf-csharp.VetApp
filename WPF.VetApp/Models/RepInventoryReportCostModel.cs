using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF.VetApp.Models
{
    public class RepInventoryReportCostModel
    {
        public int BranchId;
        public string Branch;
        public int ItemId;
        public string Barcode;
        public string ItemDescription;
        public string Category;
        public int UnitId;
        public string Unit;
        public decimal Cost;
        public decimal BeginningQty;
        public decimal InQty;
        public decimal OutQty;
        public decimal EndingQty;
        public decimal CostAmount;
    }
}
