using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class RepSalesDetailPrintOutRepository
    {
        private vetappdbDataContext db = null;
        public RepSalesDetailPrintOutRepository()
        {
            db = new vetappdbDataContext();
        }
        public List<RepSalesDetailPrintOutSalesInvoiceModel> GetAllLocked(int vrId)
        {
            var invoices = from d in db.TrnSalesInvoiceItems
                           where d.TrnSalesInvoice.VRId == vrId
                           select new RepSalesDetailPrintOutSalesInvoiceModel
                           {
                               SIDate = d.TrnSalesInvoice.SIDate.ToShortDateString(),
                               Barcode = d.MstArticle.ManualArticleCode,
                               ItemDescription = d.MstArticle.Article,
                               Amount = string.Format("{0:#,0.00}", d.Amount)
                           };
            return invoices.ToList();
        }
    }
}
