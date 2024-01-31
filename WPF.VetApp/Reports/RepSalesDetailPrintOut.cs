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
    public partial class RepSalesDetailPrintOut : Form
    {
        public int _vrId;
        public SysCurrentRepository sysCurrentRepository;
        public TrnVetRecordRepository vetRecordRepository;
        public RepSalesDetailPrintOutRepository repSalesDetailPrintOutRepository;
        public RepSalesDetailPrintOut(int vrId)
        {
            _vrId = vrId;
            sysCurrentRepository = new SysCurrentRepository();
            vetRecordRepository = new TrnVetRecordRepository();
            repSalesDetailPrintOutRepository = new RepSalesDetailPrintOutRepository();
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
                var fileName = "BillingStatement" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".pdf";

                Document document = new Document(PageSize.LEGAL);
                document.SetMargins(15f, 15f, 270f, 30f);

                PdfWriter pdfWriter = PdfWriter.GetInstance(document, new FileStream(fileName, FileMode.Create));
                pdfWriter.PageEvent = new ConfigureHeaderFooter(_vrId);

                var vetRecord = vetRecordRepository.Get(_vrId);

                var salesDetails = repSalesDetailPrintOutRepository.GetAllSalesInvoiceLocked(_vrId);

                PdfPTable item = new PdfPTable(3);
                item.SetWidths(new float[] { 20f, 70f, 30f });
                item.WidthPercentage = 100;

                document.Open();
                var dateGroups = from d in salesDetails
                                 group d by new
                                 {
                                     d.SIDate
                                 }
                                 into g
                                 select new
                                 {
                                     SIDate = g.Key.SIDate
                                 };
                if (dateGroups.Any())
                {
                    decimal totalAmount = 0;
                    foreach (var date in dateGroups)
                    {
                        decimal subTotalAmount = 0;
                        var records = from d in salesDetails
                                      where d.SIDate == date.SIDate
                                      select d;
                        if (records.Any())
                        {
                            item.AddCell(new PdfPCell(new Phrase(date.SIDate, fontHelvetica10Bold)) { Colspan = 3, HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                            foreach (var record in records)
                            {
                                item.AddCell(new PdfPCell(new Phrase(record.Barcode, fontHelvetica9)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f });
                                item.AddCell(new PdfPCell(new Phrase(record.ItemDescription, fontHelvetica9)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f });
                                item.AddCell(new PdfPCell(new Phrase(record.Amount, fontHelvetica9)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f, HorizontalAlignment = 2 });
                                subTotalAmount += Convert.ToDecimal(record.Amount);
                            }
                            item.AddCell(new PdfPCell(new Phrase("Sub-Total :", fontHelvetica10)) { Colspan = 2, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, HorizontalAlignment = 2 });
                            item.AddCell(new PdfPCell(new Phrase(subTotalAmount.ToString("#,##0.00"), fontHelvetica10)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f, HorizontalAlignment = 2 });
                        }
                        totalAmount += subTotalAmount;
                    }
                    item.AddCell(new PdfPCell(new Phrase("Total Bill :", fontHelvetica10Bold)) { Colspan = 2, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, HorizontalAlignment = 2 });
                    item.AddCell(new PdfPCell(new Phrase(totalAmount.ToString("#,##0.00"), fontHelvetica11Bold)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f, HorizontalAlignment = 2 });
                    document.Add(item);

                    PdfPTable _return = new PdfPTable(3);
                    _return.SetWidths(new float[] { 20f, 70f, 30f });
                    _return.WidthPercentage = 100;
                    _return.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Border = 0, Colspan = 3 });
                    _return.AddCell(new PdfPCell(new Phrase("Adjustments", fontHelvetica12Bold)) { HorizontalAlignment = 0, Border = 0, Colspan = 3, PaddingTop = 0f });
                    _return.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Border = 0, Colspan = 3 });


                    _return.AddCell(new PdfPCell(new Phrase("Item Code ", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                    _return.AddCell(new PdfPCell(new Phrase("Item Description", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                    _return.AddCell(new PdfPCell(new Phrase("Amount", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });

                    var returns = repSalesDetailPrintOutRepository.GetAllReturnLocked(_vrId);
                    var returnDateGroups = from d in returns
                                            group d by new
                                            {
                                                d.ReturnDate
                                            }
                                            into g
                                            select new
                                            {
                                                ReturnDate = g.Key.ReturnDate
                                            };
                    if (returnDateGroups.Any())
                    {
                        decimal totalReturnAmount = 0;
                        foreach (var date in returnDateGroups)
                        {
                            decimal subTotalReturnAmount = 0;
                            var records = from d in returns
                                          where d.ReturnDate == date.ReturnDate
                                          select d;
                            if (records.Any())
                            {
                                _return.AddCell(new PdfPCell(new Phrase(date.ReturnDate, fontHelvetica10Bold)) { Colspan = 3, HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                foreach (var record in records)
                                {
                                    _return.AddCell(new PdfPCell(new Phrase(record.Barcode, fontHelvetica9)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f });
                                    _return.AddCell(new PdfPCell(new Phrase(record.ItemDescription, fontHelvetica9)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f });
                                    _return.AddCell(new PdfPCell(new Phrase(record.Amount, fontHelvetica9)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f, HorizontalAlignment = 2 });
                                    subTotalReturnAmount += Convert.ToDecimal(record.Amount);
                                }
                                _return.AddCell(new PdfPCell(new Phrase("Sub-Total :", fontHelvetica10)) { Colspan = 2, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, HorizontalAlignment = 2 });
                                _return.AddCell(new PdfPCell(new Phrase(subTotalReturnAmount.ToString("#,##0.00"), fontHelvetica10)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f, HorizontalAlignment = 2 });
                            }
                            totalReturnAmount += subTotalReturnAmount;
                        }
                        _return.AddCell(new PdfPCell(new Phrase("Total Adjustment :", fontHelvetica10Bold)) { Colspan = 2, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, HorizontalAlignment = 2 });
                        _return.AddCell(new PdfPCell(new Phrase(totalReturnAmount.ToString("#,##0.00"), fontHelvetica11Bold)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f, HorizontalAlignment = 2 });

                        document.Add(_return);
                    }
                    PdfPTable payment = new PdfPTable(3);
                    payment.SetWidths(new float[] { 20f, 70f, 30f });
                    payment.WidthPercentage = 100;
                    payment.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Border = 0, Colspan = 3 });
                    payment.AddCell(new PdfPCell(new Phrase("Payments", fontHelvetica12Bold)) { HorizontalAlignment = 0, Border = 0, Colspan = 3, PaddingTop = 0f });
                    payment.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Border = 0, Colspan = 3 });


                    payment.AddCell(new PdfPCell(new Phrase("Receipt No. ", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                    payment.AddCell(new PdfPCell(new Phrase("", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                    payment.AddCell(new PdfPCell(new Phrase("Amount", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });

                    var collections = repSalesDetailPrintOutRepository.GetAllCollectionLocked(_vrId);
                    var paymentDateGroups = from d in collections
                                            group d by new
                                            {
                                                d.ORDate
                                            }
                                            into g
                                            select new
                                            {
                                                ORDate = g.Key.ORDate
                                            };
                    if (paymentDateGroups.Any())
                    {
                        decimal totalPaymentAmount = 0;
                        foreach (var date in paymentDateGroups)
                        {
                            decimal subTotalPaymentAmount = 0;
                            var records = from d in collections
                                          where d.ORDate == date.ORDate
                                          select d;
                            if (records.Any())
                            {
                                payment.AddCell(new PdfPCell(new Phrase(date.ORDate, fontHelvetica10Bold)) { Colspan = 3, HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                foreach (var record in records)
                                {
                                    payment.AddCell(new PdfPCell(new Phrase(record.ORNumber, fontHelvetica9)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f });
                                    payment.AddCell(new PdfPCell(new Phrase(line)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 9f });
                                    payment.AddCell(new PdfPCell(new Phrase(record.Amount, fontHelvetica9)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f, HorizontalAlignment = 2 });
                                    subTotalPaymentAmount += Convert.ToDecimal(record.Amount);
                                }
                                payment.AddCell(new PdfPCell(new Phrase("Sub-Total :", fontHelvetica10)) { Colspan = 2, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, HorizontalAlignment = 2 });
                                payment.AddCell(new PdfPCell(new Phrase(subTotalPaymentAmount.ToString("#,##0.00"), fontHelvetica10)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f, HorizontalAlignment = 2 });
                            }
                            totalPaymentAmount += subTotalPaymentAmount;
                        }
                        payment.AddCell(new PdfPCell(new Phrase("Total Payment :", fontHelvetica10Bold)) { Colspan = 2, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, HorizontalAlignment = 2 });
                        payment.AddCell(new PdfPCell(new Phrase(totalPaymentAmount.ToString("#,##0.00"), fontHelvetica11Bold)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f, HorizontalAlignment = 2 });

                        document.Add(payment);
                    }
                    PdfPTable balance = new PdfPTable(3);
                    balance.SetWidths(new float[] { 20f, 70f, 30f });
                    balance.WidthPercentage = 100;

                    balance.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Colspan = 3, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, HorizontalAlignment = 2 });
                    balance.AddCell(new PdfPCell(new Phrase("Balance Amount :", fontHelvetica11Bold)) { Colspan = 2, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, HorizontalAlignment = 2 });
                    balance.AddCell(new PdfPCell(new Phrase(vetRecord.BalanceAmount, fontHelvetica12Bold)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f, HorizontalAlignment = 2 });
                    document.Add(balance);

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
            public int _vrId;
            public SysCurrentRepository sysCurrentRepository;
            public TrnVetRecordRepository vetRecordRepository;
            public RepSalesDetailPrintOutRepository repSalesDetailPrintOutRepository;
            public ConfigureHeaderFooter(int vrId)
            {
                _vrId = vrId;
                sysCurrentRepository = new SysCurrentRepository();
                vetRecordRepository = new TrnVetRecordRepository();
                repSalesDetailPrintOutRepository = new RepSalesDetailPrintOutRepository();
            }
            public override void OnEndPage(PdfWriter writer, Document document)
            {
                iTextSharp.text.Font fontHelvetica9Bold = FontFactory.GetFont(BaseFont.HELVETICA, 9, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fontHelvetica10 = FontFactory.GetFont(BaseFont.HELVETICA, 10);
                iTextSharp.text.Font fontHelvetica10Bold = FontFactory.GetFont(BaseFont.HELVETICA, 10, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fontHelvetica12Bold = FontFactory.GetFont(BaseFont.HELVETICA, 12, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fontHelvetica14Bold = FontFactory.GetFont(BaseFont.HELVETICA, 14, iTextSharp.text.Font.BOLD);

                Paragraph line = new Paragraph(new Chunk(new iTextSharp.text.pdf.draw.LineSeparator(0F, 100.0F, BaseColor.BLACK, Element.ALIGN_MIDDLE, 7F)));

                var vetRecord = vetRecordRepository.Get(_vrId);

                string documentTitle = "Billing Statement";
                string owner = vetRecord.Customer;
                string vetRecordDate = vetRecord.VetRecordDate;
                string diagnosis = vetRecord.Diagnosis;
                string patientName = vetRecord.PetName;
                string address = vetRecord.Address;
                string phone = vetRecord.ContactNumber;
                string imagePath = "/Images/StreetSmartLogo.png";

                PdfPTable header = new PdfPTable(4);
                header.SetWidths(new float[] { 20f, 30f, 20f, 50f });
                header.TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin;

                iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(Application.StartupPath + imagePath);
                img.ScaleToFit(300f, 300f);
                header.AddCell(new PdfPCell(img) { Border = 0, Colspan = 4, HorizontalAlignment = 1});
                header.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Colspan = 4, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });

                header.AddCell(new PdfPCell(new Phrase("Owner : ", fontHelvetica10Bold)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });
                header.AddCell(new PdfPCell(new Phrase(owner, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });
                header.AddCell(new PdfPCell(new Phrase("Patient Name : ", fontHelvetica10Bold)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });
                header.AddCell(new PdfPCell(new Phrase(patientName, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });

                header.AddCell(new PdfPCell(new Phrase("Date : ", fontHelvetica10Bold)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });
                header.AddCell(new PdfPCell(new Phrase(vetRecordDate, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });
                header.AddCell(new PdfPCell(new Phrase("Address : ", fontHelvetica10Bold)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });
                header.AddCell(new PdfPCell(new Phrase(address, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });

                header.AddCell(new PdfPCell(new Phrase("Diagnosis : ", fontHelvetica10Bold)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });
                header.AddCell(new PdfPCell(new Phrase(diagnosis, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });
                header.AddCell(new PdfPCell(new Phrase("Phone : ", fontHelvetica10Bold)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });
                header.AddCell(new PdfPCell(new Phrase(phone, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });

                header.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Colspan = 4, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });
                header.AddCell(new PdfPCell(new Phrase(documentTitle, fontHelvetica14Bold)) { Colspan = 4, HorizontalAlignment = 1, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });

                PdfPTable item = new PdfPTable(3);
                item.SetWidths(new float[] { 20f, 70f, 30f });
                item.TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin;
                item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Border = 0, Colspan = 3, PaddingTop = 0f });

                item.AddCell(new PdfPCell(new Phrase("Clinic Items", fontHelvetica12Bold)) { HorizontalAlignment = 0, Border = 0, Colspan = 3, PaddingTop = 0f });
                item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Border = 0, Colspan = 3, PaddingTop = 0f });


                item.AddCell(new PdfPCell(new Phrase("Item Code", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                item.AddCell(new PdfPCell(new Phrase("Item Description", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                item.AddCell(new PdfPCell(new Phrase("Amount", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });

                header.AddCell(new PdfPCell(item) { Border = 0, Colspan = 4, PaddingBottom = -5f, PaddingLeft = 0f, PaddingRight = 0f });
                header.WriteSelectedRows(0, -1, document.LeftMargin, writer.PageSize.GetTop(document.TopMargin) + 250f, writer.DirectContent);
            }
        }
    }
}
