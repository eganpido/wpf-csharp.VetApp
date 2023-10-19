using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF.VetApp.Models
{
    public class TrnInventoryModel
    {
        public int Id;
        public int BranchId;
        public string BranchName;
        public string InventoryDate;
        public int ItemId;
        public string Barcode;
        public string Item;
        public int? SIId;
        public string SINumber;
        public int? INId;
        public string INNumber;
        public int? OTId;
        public string OTNumber;
        public int? ReturnId;
        public string ReturnNumber;
        public string QuantityIn;
        public string QuantityOut;
        public string Quantity;
        public string Amount;
        public string Particulars;

        public ObservableCollection<TrnInventoryModel> inventories;
    }
}
