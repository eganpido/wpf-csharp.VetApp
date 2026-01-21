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
    public partial class RepBillingItemsPerCategory : Form
    {
        public string _startDate;
        public string _endDate;
        public RepSalesRepository repSalesRepository;
        public RepBillingItemsPerCategory(string startDate, string endDate)
        {
            _startDate = startDate;
            _endDate = endDate;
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
                var fileName = "BillperCustomerSummary" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".pdf";

                Document document = new Document(PageSize.A4);
                document.SetMargins(15f, 15f, 180f, 30f);

                PdfWriter pdfWriter = PdfWriter.GetInstance(document, new FileStream(fileName, FileMode.Create));
                pdfWriter.PageEvent = new ConfigureHeaderFooter(_startDate, _endDate);

                var invoiceItems = repSalesRepository.BillingItemsPerCategory(_startDate, _endDate);


                PdfPTable item = new PdfPTable(4);
                item.SetWidths(new float[] { 60f, 100f, 40f, 60f });
                item.WidthPercentage = 100;

                document.Open();

                var categoryGroup = from d in invoiceItems.OrderBy(a => a.Category)
                                    group d by new
                                    {
                                        d.Category
                                    }
                                into g
                                    select new
                                    {
                                        Category = g.Key.Category,
                                    };
                if (categoryGroup.Any())
                {
                    decimal grandTotal = 0;
                    foreach (var category in categoryGroup)
                    {
                        decimal subTotal = 0;
                        item.AddCell(new PdfPCell(new Phrase(category.Category, fontHelvetica11Bold)) { Colspan = 6, HorizontalAlignment = 0, Border = 0, PaddingTop = 2f, PaddingBottom = 3f });
                        var billItems = from d in invoiceItems.OrderBy(a => a.ItemDescription)
                                        where d.Category == category.Category
                                        select d;
                        if (billItems.Any())
                        {
                            item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10)) { Colspan = 4, HorizontalAlignment = 0, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

                            item.AddCell(new PdfPCell(new Phrase("Barcode", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                            item.AddCell(new PdfPCell(new Phrase("Item Description", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                            item.AddCell(new PdfPCell(new Phrase("Quantity", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                            item.AddCell(new PdfPCell(new Phrase("Amount", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });

                            foreach (var billItem in billItems)
                            {
                                item.AddCell(new PdfPCell(new Phrase(billItem.Barcode, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(billItem.ItemDescription, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(billItem.Quantity, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(billItem.Amount, fontHelvetica10)) { HorizontalAlignment = 2, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                subTotal += Convert.ToDecimal(billItem.Amount);
                            }
                            item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Colspan = 4, HorizontalAlignment = 2, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

                            item.AddCell(new PdfPCell(new Phrase("Sub-total :", fontHelvetica10Bold)) { Colspan = 3, HorizontalAlignment = 2, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });
                            item.AddCell(new PdfPCell(new Phrase(subTotal.ToString("#,##0.00"), fontHelvetica10Bold)) { HorizontalAlignment = 2, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

                            item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10)) { Colspan = 4, HorizontalAlignment = 0, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

                            grandTotal += subTotal;
                        }
                    }
                    item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Colspan = 4, HorizontalAlignment = 2, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

                    item.AddCell(new PdfPCell(new Phrase("Printed on :", fontHelvetica10Bold)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 0f });
                    item.AddCell(new PdfPCell(new Phrase(DateTime.Now.ToLongDateString(), fontHelvetica10Italic)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 0f });
                    item.AddCell(new PdfPCell(new Phrase("Grand Total :", fontHelvetica11Bold)) { HorizontalAlignment = 2, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });
                    item.AddCell(new PdfPCell(new Phrase(grandTotal.ToString("#,##0.00"), fontHelvetica11Bold)) { HorizontalAlignment = 2, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

                    item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10)) { Colspan = 4, HorizontalAlignment = 0, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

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
            public string _startDate;
            public string _endDate;
            public RepSalesRepository repSalesRepository;
            public ConfigureHeaderFooter(string startDate, string endDate)
            {
                _startDate = startDate;
                _endDate = endDate;
                repSalesRepository = new RepSalesRepository();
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

                string documentTitle = "Billing Items per Category";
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
