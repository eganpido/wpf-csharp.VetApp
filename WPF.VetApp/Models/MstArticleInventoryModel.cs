using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF.VetApp.Models
{
    public class MstArticleInventoryModel
    {
        public int Id;
        public int BranchId;
        public string BranchName;
        public int ItemId;
        public string Barcode;
        public string Item;
        public string Quantity;
        public string Amount;

        public ObservableCollection<MstArticleInventoryModel> articleInventories;
    }
}
