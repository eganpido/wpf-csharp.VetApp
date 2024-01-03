using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF.VetApp.Models
{
    public class RepInventoryReportStockOutDetailReportModel
    {
        public int BranchId;
        public string Branch;
        public int OTId;
        public string OTNumber;
        public string OTDate;
        public int ItemId;
        public string Barcode;
        public string ItemDescription;
        public decimal Quantity;
        public int UnitId;
        public string Unit;
        public decimal Cost;
        public decimal TotalAmount;
    }
}
