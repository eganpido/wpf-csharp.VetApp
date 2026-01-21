using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WPF.VetApp.DataAccess;

namespace WPF.VetApp.Reports
{
    public partial class RepBillingPerCustomerDetails : Form
    {
        public int _customerId;
        public string _startDate;
        public string _endDate;
        public SysCurrentRepository sysCurrentRepository;
        public RepSalesRepository repSalesRepository;
        public RepBillingPerCustomerDetails(int customerId, string startDate, string endDate)
        {
            _customerId = customerId;
            _startDate = startDate;
            _endDate = endDate;
            sysCurrentRepository = new SysCurrentRepository();
            repSalesRepository = new RepSalesRepository();
            InitializeComponent();
            PrintReport();
        }
        public void PrintReport()
        {
            try
            {
                iTextSharp.text.Font fontHelvetica9 = FontFactory.GetFont(BaseFont.HELVETICA, 9);
                iTextSharp.text.Font fontHelvetica9Bold = FontFactory.GetFont(BaseFont.HELVETICA, 9, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fontHelvetica10 = FontFactory.GetFont(BaseFont.HELVETICA, 10);
                iTextSharp.text.Font fontHelvetica10Italic = FontFactory.GetFont(BaseFont.HELVETICA, 10, iTextSharp.text.Font.ITALIC);
                iTextSharp.text.Font fontHelvetica10Bold = FontFactory.GetFont(BaseFont.HELVETICA, 10, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fontHelvetica11Bold = FontFactory.GetFont(BaseFont.HELVETICA, 11, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fontHelvetica12Bold = FontFactory.GetFont(BaseFont.HELVETICA, 12, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fontHelvetica14Bold = FontFactory.GetFont(BaseFont.HELVETICA, 14, iTextSharp.text.Font.BOLD);

                Paragraph line = new Paragraph(new Chunk(new iTextSharp.text.pdf.draw.LineSeparator(0.5F, 100.0F, BaseColor.DARK_GRAY, Element.ALIGN_MIDDLE, 10F)));

                Encoding utf8 = Encoding.UTF8;
                var fileName = "BillperCustomerDetails" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".pdf";

                Document document = new Document(PageSize.A4);
                document.SetMargins(15f, 15f, 180f, 30f);

                PdfWriter pdfWriter = PdfWriter.GetInstance(document, new FileStream(fileName, FileMode.Create));
                pdfWriter.PageEvent = new ConfigureHeaderFooter(_customerId, _startDate, _endDate);

                var vetRecord = repSalesRepository.BillingPerCustomerDetails(_customerId, _startDate, _endDate);


                PdfPTable item = new PdfPTable(6);
                item.SetWidths(new float[] { 50f, 50f, 60f, 100f, 40f, 40f });
                item.WidthPercentage = 100;

                document.Open();

                var customerGroup = from d in vetRecord.OrderBy(a => a.Customer)
                                    group d by new
                                    {
                                        d.CustomerId,
                                        d.Customer,
                                        d.ContactNumber,
                                        d.Address
                                    }
                                into g
                                    select new
                                    {
                                        CustomerId = g.Key.CustomerId,
                                        Customer = g.Key.Customer,
                                        ContactNumber = g.Key.ContactNumber,
                                        Address = g.Key.Address
                                    };
                if (customerGroup.Any())
                {
                    decimal grandTotalPaid = 0;
                    decimal grandTotalBalance = 0;
                    foreach (var customer in customerGroup)
                    {
                        decimal subTotalPaid = 0;
                        decimal subTotalBalance = 0;
                        item.AddCell(new PdfPCell(new Phrase(customer.Customer, fontHelvetica10Bold)) { Colspan = 6, HorizontalAlignment = 0, Border = 0, PaddingTop = 2f, PaddingBottom = 3f });
                        item.AddCell(new PdfPCell(new Phrase(customer.ContactNumber, fontHelvetica10)) { Colspan = 6, HorizontalAlignment = 0, Border = 0, PaddingTop = 2f, PaddingBottom = 0 });
                        item.AddCell(new PdfPCell(new Phrase(customer.Address, fontHelvetica10)) { Colspan = 6, HorizontalAlignment = 0, Border = 0, PaddingTop = 2f, PaddingBottom = 0 });
                        var billing = from d in vetRecord.OrderBy(a => a.VetRecordDate)
                                      where d.CustomerId == customer.CustomerId
                                      select d;
                        if (billing.Any())
                        {
                            foreach (var bill in billing)
                            {
                                item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10)) { Colspan = 6, HorizontalAlignment = 0, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

                                item.AddCell(new PdfPCell(new Phrase("Bill No.", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase("Date", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase("Pet Name", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase("Diagnosis", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase("Balance", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase("Paid Amount", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });

                                item.AddCell(new PdfPCell(new Phrase(bill.VetRecordNumber, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(bill.VetRecordDate, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(bill.PetName, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(bill.Diagnosis, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(bill.BalanceAmount, fontHelvetica10)) { HorizontalAlignment = 2, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(bill.PaidAmount, fontHelvetica10)) { HorizontalAlignment = 2, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                subTotalBalance += Convert.ToDecimal(bill.BalanceAmount);
                                subTotalPaid += Convert.ToDecimal(bill.PaidAmount);

                                var clinicItems = repSalesRepository.BillingPerCustomerDetailsClinicItems(bill.Id);
                                if (clinicItems.Any())
                                {
                                    item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10)) { Colspan = 6, HorizontalAlignment = 0, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });
                                    item.AddCell(new PdfPCell(new Phrase("Clinic Items", fontHelvetica10Bold)) { Colspan = 6, HorizontalAlignment = 0, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });
                                    item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10)) { Colspan = 6, HorizontalAlignment = 0, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

                                    item.AddCell(new PdfPCell(new Phrase("Charge No.", fontHelvetica9Bold)) { Border = 0, HorizontalAlignment = 0, PaddingTop = 2f, PaddingBottom = 5f });
                                    item.AddCell(new PdfPCell(new Phrase("Date", fontHelvetica9Bold)) { Border = 0, HorizontalAlignment = 0, PaddingTop = 2f, PaddingBottom = 5f });
                                    item.AddCell(new PdfPCell(new Phrase("Quantity", fontHelvetica9Bold)) { Border = 0, HorizontalAlignment = 0, PaddingTop = 2f, PaddingBottom = 5f });
                                    item.AddCell(new PdfPCell(new Phrase("Item Description", fontHelvetica9Bold)) { Border = 0, HorizontalAlignment = 0, PaddingTop = 2f, PaddingBottom = 5f });
                                    item.AddCell(new PdfPCell(new Phrase("Amount", fontHelvetica9Bold)) { Border = 0, HorizontalAlignment = 0, PaddingTop = 2f, PaddingBottom = 5f });
                                    item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica9Bold)) { Border = 0, HorizontalAlignment = 0, PaddingTop = 2f, PaddingBottom = 5f });
                                    foreach (var clinicItem in clinicItems)
                                    {
                                        item.AddCell(new PdfPCell(new Phrase(clinicItem.SINumber, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                        item.AddCell(new PdfPCell(new Phrase(clinicItem.SIDate, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                        item.AddCell(new PdfPCell(new Phrase(clinicItem.Quantity, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                        item.AddCell(new PdfPCell(new Phrase(clinicItem.ItemDescription, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                        item.AddCell(new PdfPCell(new Phrase(clinicItem.Amount, fontHelvetica10)) { HorizontalAlignment = 1, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                        item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10)) { HorizontalAlignment = 2, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                    }
                                }

                                var payments = repSalesRepository.BillingPerCustomerDetailsPayments(bill.Id);
                                if (payments.Any())
                                {
                                    item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10)) { Colspan = 6, HorizontalAlignment = 0, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });
                                    item.AddCell(new PdfPCell(new Phrase("Payments", fontHelvetica10Bold)) { Colspan = 6, HorizontalAlignment = 0, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });
                                    item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10)) { Colspan = 6, HorizontalAlignment = 0, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

                                    item.AddCell(new PdfPCell(new Phrase("OR No.", fontHelvetica9Bold)) { Border = 0, HorizontalAlignment = 0, PaddingTop = 2f, PaddingBottom = 5f });
                                    item.AddCell(new PdfPCell(new Phrase("Date", fontHelvetica9Bold)) { Border = 0, HorizontalAlignment = 0, PaddingTop = 2f, PaddingBottom = 5f });
                                    item.AddCell(new PdfPCell(new Phrase("Amount", fontHelvetica9Bold)) { Border = 0, HorizontalAlignment = 0, PaddingTop = 2f, PaddingBottom = 5f });
                                    item.AddCell(new PdfPCell(new Phrase("Remarks", fontHelvetica9Bold)) { Border = 0, HorizontalAlignment = 0, PaddingTop = 2f, PaddingBottom = 5f });
                                    item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica9Bold)) { Border = 0, HorizontalAlignment = 0, PaddingTop = 2f, PaddingBottom = 5f });
                                    item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica9Bold)) { Border = 0, HorizontalAlignment = 0, PaddingTop = 2f, PaddingBottom = 5f });
                                    foreach (var payment in payments)
                                    {
                                        item.AddCell(new PdfPCell(new Phrase(payment.ORDate, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                        item.AddCell(new PdfPCell(new Phrase(payment.ORNumber, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                        item.AddCell(new PdfPCell(new Phrase(payment.Amount, fontHelvetica10)) { HorizontalAlignment = 1, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                        item.AddCell(new PdfPCell(new Phrase(payment.Remarks, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                        item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10)) { HorizontalAlignment = 2, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                        item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10)) { HorizontalAlignment = 2, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                    }
                                }
                            }
                            item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Colspan = 6, HorizontalAlignment = 2, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

                            item.AddCell(new PdfPCell(new Phrase("Sub-total :", fontHelvetica10Bold)) { Colspan = 4, HorizontalAlignment = 2, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });
                            item.AddCell(new PdfPCell(new Phrase(subTotalBalance.ToString("#,##0.00"), fontHelvetica10Bold)) { HorizontalAlignment = 2, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });
                            item.AddCell(new PdfPCell(new Phrase(subTotalPaid.ToString("#,##0.00"), fontHelvetica10Bold)) { HorizontalAlignment = 2, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

                            item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10)) { Colspan = 6, HorizontalAlignment = 0, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

                            grandTotalBalance += subTotalBalance;
                            grandTotalPaid += subTotalPaid;
                        }
                    }
                    item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Colspan = 6, HorizontalAlignment = 2, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

                    item.AddCell(new PdfPCell(new Phrase("Printed on :", fontHelvetica10Bold)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 0f });
                    item.AddCell(new PdfPCell(new Phrase(DateTime.Now.ToLongDateString(), fontHelvetica10Italic)) { Colspan = 2, HorizontalAlignment = 0, Border = 0, PaddingTop = 0f });
                    item.AddCell(new PdfPCell(new Phrase("Grand Total :", fontHelvetica11Bold)) { HorizontalAlignment = 2, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });
                    item.AddCell(new PdfPCell(new Phrase(grandTotalBalance.ToString("#,##0.00"), fontHelvetica11Bold)) { HorizontalAlignment = 2, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });
                    item.AddCell(new PdfPCell(new Phrase(grandTotalPaid.ToString("#,##0.00"), fontHelvetica11Bold)) { HorizontalAlignment = 2, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

                    item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10)) { Colspan = 6, HorizontalAlignment = 0, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

                    document.Add(item);

                    document.Close();

                    Process.Start(fileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        class ConfigureHeaderFooter : PdfPageEventHelper
        {
            public int _customerId;
            public string _startDate;
            public string _endDate;
            public SysCurrentRepository sysCurrentRepository;
            public TrnVetRecordRepository vetRecordRepository;
            public ConfigureHeaderFooter(int customerId, string startDate, string endDate)
            {
                _customerId = customerId;
                _startDate = startDate;
                _endDate = endDate;
                sysCurrentRepository = new SysCurrentRepository();
                vetRecordRepository = new TrnVetRecordRepository();
            }
            public override void OnEndPage(PdfWriter writer, Document document)
            {
                iTextSharp.text.Font fontHelvetica9Bold = FontFactory.GetFont(BaseFont.HELVETICA, 9, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fontHelvetica10 = FontFactory.GetFont(BaseFont.HELVETICA, 10);
                iTextSharp.text.Font fontHelvetica10Bold = FontFactory.GetFont(BaseFont.HELVETICA, 10, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fontHelvetica10Italic = FontFactory.GetFont(BaseFont.HELVETICA, 10, iTextSharp.text.Font.ITALIC);
                iTextSharp.text.Font fontHelvetica12Bold = FontFactory.GetFont(BaseFont.HELVETICA, 12, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fontHelvetica14Bold = FontFactory.GetFont(BaseFont.HELVETICA, 14, iTextSharp.text.Font.BOLD);

                Paragraph line = new Paragraph(new Chunk(new iTextSharp.text.pdf.draw.LineSeparator(0F, 100.0F, BaseColor.BLACK, Element.ALIGN_MIDDLE, 7F)));

                string documentTitle = "Bill Per Customer Summary";
                string imagePath = "/Images/StreetSmartLogo.png";

                PdfPTable header = new PdfPTable(4);
                header.SetWidths(new float[] { 20f, 30f, 20f, 50f });
                header.TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin;

                iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(Application.StartupPath + imagePath);
                img.ScaleToFit(300f, 300f);
                header.AddCell(new PdfPCell(img) { Border = 0, Colspan = 4, HorizontalAlignment = 1 });
                header.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Colspan = 4, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });

                header.AddCell(new PdfPCell(new Phrase(documentTitle, fontHelvetica14Bold)) { Colspan = 4, HorizontalAlignment = 1, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 0, PaddingBottom = 0 });
                header.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Colspan = 4, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });
                header.AddCell(new PdfPCell(new Phrase("From " + Convert.ToDateTime(_startDate).ToShortDateString() + " to " + Convert.ToDateTime(_endDate).ToShortDateString(), fontHelvetica10)) { Colspan = 4, HorizontalAlignment = 1, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 0, PaddingBottom = 0 });

                header.WriteSelectedRows(0, -1, document.LeftMargin, writer.PageSize.GetTop(document.TopMargin) + 140f, writer.DirectContent);
            }
        }
    }
}
