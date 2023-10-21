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
            db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
        }
        public List<RepSalesDetailPrintOutSalesInvoiceModel> GetAllSalesInvoiceLocked(int vrId)
        {
            var invoices = from d in db.TrnSalesInvoiceItems
                           where d.TrnSalesInvoice.VRId == vrId
                           && d.TrnSalesInvoice.IsLocked == true
                           select new RepSalesDetailPrintOutSalesInvoiceModel
                           {
                               SIDate = d.TrnSalesInvoice.SIDate.ToShortDateString(),
                               Barcode = d.MstArticle.ManualArticleCode,
                               ItemDescription = d.MstArticle.Article,
                               Amount = string.Format("{0:#,0.00}", d.Amount)
                           };
            return invoices.ToList();
        }
        public List<RepSalesDetailPrintOutCollectionModel> GetAllCollectionLocked(int vrId)
        {
            var payments = from d in db.TrnCollections
                           where d.VRId == vrId
                           && d.IsLocked == true
                           select new RepSalesDetailPrintOutCollectionModel
                           {
                               ORDate = d.ORDate.ToShortDateString(),
                               ORNumber = d.ORNumber,
                               Amount = string.Format("{0:#,0.00}", d.Amount)
                           };
            return payments.ToList();
        }
        public List<RepSalesDetailPrintOutReturnModel> GetAllReturnLocked(int vrId)
        {
            var returns = from d in db.TrnReturnItems
                           where d.TrnReturn.VRId == vrId
                           && d.TrnReturn.IsLocked == true
                           select new RepSalesDetailPrintOutReturnModel
                           {
                               ReturnDate = d.TrnReturn.ReturnDate.ToShortDateString(),
                               Barcode = d.MstArticle.ManualArticleCode,
                               ItemDescription = d.MstArticle.Article,
                               Amount = string.Format("{0:#,0.00}", d.Amount)
                           };
            return returns.ToList();
        }
    }
}
