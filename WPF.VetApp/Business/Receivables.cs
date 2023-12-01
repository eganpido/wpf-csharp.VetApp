using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.DataAccess;

namespace WPF.VetApp.Business
{
    public class Receivables
    {
        private vetappdbDataContext db = null;
        public Receivables()
        {
            db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
        }
        public void UpdateReceivables(int vrId)
        {
            decimal billingAmount = 0;
            decimal paymentAmount = 0;
            decimal returnAmount = 0;
            decimal balanceAmount = 0;
            var billings = from d in db.TrnSalesInvoices
                           where d.VRId == vrId
                           && d.IsLocked == true
                           select d;
            if (billings.Any())
            {
                billingAmount = billings.Sum(a => a.Amount);
            }

            var payments = from d in db.TrnCollections
                           where d.VRId == vrId
                           && d.IsLocked == true
                           select d;
            if (payments.Any())
            {
                paymentAmount = payments.Sum(a => a.Amount);
            }

            var returns = from d in db.TrnReturns
                           where d.VRId == vrId
                           && d.IsLocked == true
                           select d;
            if (returns.Any())
            {
                returnAmount = returns.Sum(a => a.Amount);
            }

            balanceAmount = billingAmount - paymentAmount + returnAmount;

            var record = (from d in db.TrnVetRecords where d.Id == vrId select d).Single();
            if (record != null)
            {
                record.BilledAmount = billingAmount;
                record.PaidAmount = paymentAmount;
                record.ReturnAmount = returnAmount;
                record.BalanceAmount = balanceAmount;
                db.SubmitChanges();
            }
        }
    }
}
