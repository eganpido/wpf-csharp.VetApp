using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF.VetApp.Models
{
    public class RepInventoryReportStockCardModel
    {
        public DateTime InventoryDate;
        public string Document;
        public string DocumentNo;
        public int ItemId;
        public string Barcode;
        public string ItemDescription;
        public int UnitId;
        public string Unit;
        public decimal BeginningQty;
        public decimal InQty;
        public decimal OutQty;
        public decimal EndingQty;
    }
}
