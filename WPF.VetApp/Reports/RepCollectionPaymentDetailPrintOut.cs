using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WPF.VetApp.DataAccess;

namespace WPF.VetApp.Reports
{
    public partial class RepCollectionPaymentDetailPrintOut : Form
    {
        public int _id;
        public SysCurrentRepository sysCurrentRepository;
        public TrnCollectionRepository collectionRepository;
        public TrnVetRecordRepository vetRecordRepository;
        public TrnCollectionLineRepository collectionLineRepository;
        public TrnSalesInvoiceItemRepository salesLineRepository;
        public MstCompanyRepository companyRepository;
        public RepCollectionPaymentDetailPrintOut(int id)
        {
            InitializeComponent();
            _id = id;
            sysCurrentRepository = new SysCurrentRepository();
            collectionRepository = new TrnCollectionRepository();
            vetRecordRepository = new TrnVetRecordRepository();
            collectionLineRepository = new TrnCollectionLineRepository();
            salesLineRepository = new TrnSalesInvoiceItemRepository();
            companyRepository = new MstCompanyRepository();
            PrintReport();
        }
        public void PrintReport()
        {
            try
            {
                iTextSharp.text.Font fontHelvetica9 = FontFactory.GetFont(BaseFont.HELVETICA, 9);
                iTextSharp.text.Font fontHelvetica9Bold = FontFactory.GetFont(BaseFont.HELVETICA, 9, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fontHelvetica10 = FontFactory.GetFont(BaseFont.HELVETICA, 10);
                iTextSharp.text.Font fontHelvetica11 = FontFactory.GetFont(BaseFont.HELVETICA, 11);
                iTextSharp.text.Font fontHelvetica10Italic = FontFactory.GetFont(BaseFont.HELVETICA, 10, iTextSharp.text.Font.ITALIC);
                iTextSharp.text.Font fontHelvetica9Italic = FontFactory.GetFont(BaseFont.HELVETICA, 9, iTextSharp.text.Font.ITALIC);
                iTextSharp.text.Font fontHelvetica10Bold = FontFactory.GetFont(BaseFont.HELVETICA, 10, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fontHelvetica11Bold = FontFactory.GetFont(BaseFont.HELVETICA, 11, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fontHelvetica12Bold = FontFactory.GetFont(BaseFont.HELVETICA, 12, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fontHelvetica14Bold = FontFactory.GetFont(BaseFont.HELVETICA, 14, iTextSharp.text.Font.BOLD);

                Paragraph line = new Paragraph(new Chunk(new iTextSharp.text.pdf.draw.LineSeparator(0.5F, 100.0F, BaseColor.DARK_GRAY, Element.ALIGN_MIDDLE, 10F)));

                Encoding utf32 = Encoding.UTF32;
                var fileName = "PaymentSummary" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".pdf";

                var pgSize = new iTextSharp.text.Rectangle(215f, 13999f);
                Document document = new Document(pgSize);
                document.SetMargins(0f, 0f, 0f, 0f);

                PdfWriter pdfWriter = PdfWriter.GetInstance(document, new FileStream(fileName, FileMode.Create));

                document.Open();
                var company = companyRepository.Get(sysCurrentRepository.GetCurrentSettings().CurrentCompanyId);
                var collection = collectionRepository.Get(_id);
                var vetRecord = vetRecordRepository.Get(collection.VRId);
                var collectionLines = collectionLineRepository.GetAll(collection.Id);
                var collectionLinesVetRecord = collectionLineRepository.GetAllPerVetRecord(collection.VRId);
                var salesLines = salesLineRepository.GetAllPerVetRecord(collection.VRId, Convert.ToDateTime(collection.ORDate));

                string documentTitle = "ACKNOWLEDGEMENT RECEIPT";
                string companyName = sysCurrentRepository.GetCurrentSettings().CurrentCompanyName;
                string address = company.Address;
                string collectionNumber = collection.ORNumber;
                string collectionDate = collection.ORDate;
                string billingNumber = vetRecord.VetRecordNumber;
                string billingDate = vetRecord.VetRecordDate;
                string preparedBy = collection.CreatedByUsername;
                string printedDate = "Printed Date " + DateTime.Now.ToLongDateString() + " " + DateTime.Now.ToLongTimeString();
                string customerName = collection.Customer;
                string petName = vetRecord.PetName;
                string customerAddress = vetRecord.Address;

                PdfPTable header = new PdfPTable(2);
                header.SetWidths(new float[] { 100f, 90f });
                header.WidthPercentage = 100;

                header.AddCell(new PdfPCell(new Phrase(companyName.ToUpper(), fontHelvetica12Bold)) { Colspan = 2, Border = 0, PaddingTop = 5f, HorizontalAlignment = 1 });
                header.AddCell(new PdfPCell(new Phrase(address, fontHelvetica10)) { Colspan = 2, Border = 0, PaddingTop = 5f, HorizontalAlignment = 1 });
                header.AddCell(new PdfPCell(new Phrase(documentTitle, fontHelvetica11Bold)) { Colspan = 2, Border = 0, HorizontalAlignment = 1, Padding = 5f });

                header.AddCell(new PdfPCell(new Phrase("  Payment No. : ", fontHelvetica10Bold)) { Border = 0, PaddingTop = 5f, HorizontalAlignment = 0 });
                header.AddCell(new PdfPCell(new Phrase(collectionNumber, fontHelvetica10)) { Border = 0, PaddingTop = 5f, HorizontalAlignment = 0 });

                header.AddCell(new PdfPCell(new Phrase("  Payment Date : ", fontHelvetica10Bold)) { Border = 0, HorizontalAlignment = 0 });
                header.AddCell(new PdfPCell(new Phrase(collectionDate, fontHelvetica10)) { Border = 0, HorizontalAlignment = 0 });

                header.AddCell(new PdfPCell(new Phrase("  Bill No. : ", fontHelvetica10Bold)) { Border = 0, PaddingTop = 5f, HorizontalAlignment = 0 });
                header.AddCell(new PdfPCell(new Phrase(billingNumber, fontHelvetica10)) { Border = 0, PaddingTop = 5f, HorizontalAlignment = 0 });

                header.AddCell(new PdfPCell(new Phrase("  Bill Date : ", fontHelvetica10Bold)) { Border = 0, HorizontalAlignment = 0 });
                header.AddCell(new PdfPCell(new Phrase(billingDate, fontHelvetica9)) { Border = 0, HorizontalAlignment = 0 });

                header.AddCell(new PdfPCell(new Phrase(printedDate, fontHelvetica9Italic)) { Colspan = 2, Border = 0, HorizontalAlignment = 1, PaddingTop = 10f, PaddingBottom = 5f });

                header.AddCell(new PdfPCell(new Phrase(line)) { Colspan = 2, Border = 0, PaddingBottom = -5f });
                header.AddCell(new PdfPCell(new Phrase(" Customer Name :", fontHelvetica10Bold)) { Border = 0, HorizontalAlignment = 0, Padding = 5f });
                header.AddCell(new PdfPCell(new Phrase(customerName, fontHelvetica10)) { Border = 0, HorizontalAlignment = 0 });
                header.AddCell(new PdfPCell(new Phrase(" Pet Name :", fontHelvetica10Bold)) { Border = 0, HorizontalAlignment = 0, Padding = 5f });
                header.AddCell(new PdfPCell(new Phrase(petName, fontHelvetica10)) { Border = 0, HorizontalAlignment = 0 });
                header.AddCell(new PdfPCell(new Phrase(" Address :", fontHelvetica10Bold)) { Border = 0, HorizontalAlignment = 0, Padding = 5f });
                header.AddCell(new PdfPCell(new Phrase(customerAddress, fontHelvetica10)) { Border = 0, HorizontalAlignment = 0 });
                header.AddCell(new PdfPCell(new Phrase(line)) { Colspan = 2, Border = 0, PaddingBottom = -5f });

                document.Add(header);

                PdfPTable detailItem = new PdfPTable(3);
                detailItem.SetWidths(new float[] { 100f, 30f, 60f });
                detailItem.WidthPercentage = 100;

                decimal totalSales = 0;
                if (salesLines.Any())
                {
                    detailItem.AddCell(new PdfPCell(new Phrase("Item", fontHelvetica9Bold)) { Border = 0, HorizontalAlignment = 0, Padding = 5f });
                    detailItem.AddCell(new PdfPCell(new Phrase("Qty.", fontHelvetica9Bold)) { Border = 0, HorizontalAlignment = 0, Padding = 5f });
                    detailItem.AddCell(new PdfPCell(new Phrase("Amount", fontHelvetica9Bold)) { Border = 0, HorizontalAlignment = 0, Padding = 5f });
                    foreach (var salesLine in salesLines)
                    {
                        detailItem.AddCell(new PdfPCell(new Phrase(salesLine.Item, fontHelvetica9)) { Border = 0, HorizontalAlignment = 0, Padding = 5f });
                        detailItem.AddCell(new PdfPCell(new Phrase(salesLine.Quantity.ToString(), fontHelvetica9)) { Border = 0, HorizontalAlignment = 0, Padding = 5f });
                        detailItem.AddCell(new PdfPCell(new Phrase(salesLine.Amount.ToString(), fontHelvetica9)) { Border = 0, HorizontalAlignment = 0, Padding = 5f });
                        totalSales += Convert.ToDecimal(salesLine.Amount);
                    }

                    detailItem.AddCell(new PdfPCell(new Phrase(line)) { Colspan = 3, Border = 0, PaddingBottom = -5f });
                }
                document.Add(detailItem);

                decimal totalPaid = 0;
                if (collectionLinesVetRecord.Any())
                {
                    foreach (var collectionLine in collectionLinesVetRecord)
                    {
                        totalPaid += Convert.ToDecimal(collectionLine.Amount);
                    }
                }

                decimal totalTenderAmount = 0;
                decimal totalChangeAmount = 0;
                if (collectionLines.Any())
                {
                    foreach (var collectionLine in collectionLines)
                    {
                        totalTenderAmount += Convert.ToDecimal(collectionLine.ReceivedAmount);
                        totalChangeAmount += Convert.ToDecimal(collectionLine.ChangeAmount);
                    }
                }

                PdfPTable detail = new PdfPTable(2);
                detail.SetWidths(new float[] { 100f, 90f });
                detail.WidthPercentage = 100;


                detail.AddCell(new PdfPCell(new Phrase("Total Sales: ", fontHelvetica10Bold)) { Border = 0, PaddingBottom = 3f, HorizontalAlignment = 2 });
                detail.AddCell(new PdfPCell(new Phrase(totalSales.ToString("#,##0.00"), fontHelvetica10)) { Border = 0, PaddingBottom = 3f, HorizontalAlignment = 1 });

                detail.AddCell(new PdfPCell(new Phrase("Total Paid: ", fontHelvetica10Bold)) { Border = 0, PaddingBottom = 3f, HorizontalAlignment = 2 });
                detail.AddCell(new PdfPCell(new Phrase(totalPaid.ToString("#,##0.00"), fontHelvetica10)) { Border = 0, PaddingBottom = 3f, HorizontalAlignment = 1 });

                detail.AddCell(new PdfPCell(new Phrase("Tender Amount: ", fontHelvetica10Bold)) { Border = 0, PaddingBottom = 6f, HorizontalAlignment = 2 });
                detail.AddCell(new PdfPCell(new Phrase(totalTenderAmount.ToString("#,##0.00"), fontHelvetica10)) { Border = 0, PaddingBottom = 6f, HorizontalAlignment = 1 });

                detail.AddCell(new PdfPCell(new Phrase("Change Amount: ", fontHelvetica10Bold)) { Border = 0, PaddingBottom = 6f, HorizontalAlignment = 2 });
                detail.AddCell(new PdfPCell(new Phrase(totalChangeAmount.ToString("#,##0.00"), fontHelvetica10)) { Border = 0, PaddingBottom = 6f, HorizontalAlignment = 1 });

                detail.AddCell(new PdfPCell(new Phrase(line)) { Colspan = 2, Border = 0, PaddingBottom = -5f });

                decimal vatSales = Convert.ToDecimal(collection.Amount) / 1.12M;
                decimal vatAmount = vatSales * 0.12M;
                detail.AddCell(new PdfPCell(new Phrase("VAT Sales: ", fontHelvetica10Bold)) { Border = 0, PaddingBottom = 3f, HorizontalAlignment = 2 });
                detail.AddCell(new PdfPCell(new Phrase(vatSales.ToString("#,##0.00"), fontHelvetica10)) { Border = 0, PaddingBottom = 3f, HorizontalAlignment = 1 });

                detail.AddCell(new PdfPCell(new Phrase("VAT Amount: ", fontHelvetica10Bold)) { Border = 0, PaddingBottom = 5f, HorizontalAlignment = 2 });
                detail.AddCell(new PdfPCell(new Phrase(vatAmount.ToString("#,##0.00"), fontHelvetica10)) { Border = 0, PaddingBottom = 5f, HorizontalAlignment = 1 });

                detail.AddCell(new PdfPCell(new Phrase(line)) { Colspan = 2, Border = 0, PaddingBottom = -5f });

                if (collectionLinesVetRecord.Any())
                {
                    detail.AddCell(new PdfPCell(new Phrase("Pay Type", fontHelvetica9Bold)) { Border = 0, HorizontalAlignment = 0, Padding = 5f });
                    detail.AddCell(new PdfPCell(new Phrase("Amount", fontHelvetica9Bold)) { Border = 0, HorizontalAlignment = 0, Padding = 5f });
                    foreach (var collectionLine in collectionLinesVetRecord)
                    {
                        detail.AddCell(new PdfPCell(new Phrase(collectionLine.PayType, fontHelvetica9)) { Border = 0, HorizontalAlignment = 0, Padding = 5f });
                        detail.AddCell(new PdfPCell(new Phrase(collectionLine.Amount.ToString(), fontHelvetica9)) { Border = 0, HorizontalAlignment = 0, Padding = 5f });
                    }
                }

                detail.AddCell(new PdfPCell(new Phrase(preparedBy, fontHelvetica10)) { Colspan = 2, Border = 0, PaddingTop= 20f, HorizontalAlignment = 1 });
                detail.AddCell(new PdfPCell(new Phrase(" T H A N K  Y O U !  C O M E  A G A I N !", fontHelvetica10Bold)) { Colspan = 2, Border = 0, PaddingBottom = 3f, HorizontalAlignment = 1 });

                document.Add(detail);

                document.Close();

                Process.Start(fileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
