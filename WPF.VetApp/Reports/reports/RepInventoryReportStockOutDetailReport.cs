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
    public partial class RepInventoryReportStockOutDetailReport : Form
    {
        public string _startDate;
        public string _endDate;
        public int _branchId;
        public RepInventoryRepository repInventoryRepository;
        public MstBranchRepository branchRepository;
        public RepInventoryReportStockOutDetailReport(string startDate, string endDate, int branchId)
        {
            _startDate = startDate;
            _endDate = endDate;
            _branchId = branchId;
            repInventoryRepository = new RepInventoryRepository();
            branchRepository = new MstBranchRepository();
            InitializeComponent();
            PrintReport();
        }
        public void PrintReport()
        {
            try
            {
                iTextSharp.text.Font fontHelvetica8 = FontFactory.GetFont(BaseFont.HELVETICA, 8);
                iTextSharp.text.Font fontHelvetica8Bold = FontFactory.GetFont(BaseFont.HELVETICA, 8, iTextSharp.text.Font.BOLD);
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
                var fileName = "StockOutDetailReport" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".pdf";

                Document document = new Document(PageSize.LETTER);
                document.SetMargins(15f, 15f, 140f, 30f);

                PdfWriter pdfWriter = PdfWriter.GetInstance(document, new FileStream(fileName, FileMode.Create));
                pdfWriter.PageEvent = new ConfigureHeaderFooter(_startDate, _endDate, _branchId);

                var stockOutItems = repInventoryRepository.StockOutDetailReport(_startDate, _endDate, _branchId);


                PdfPTable item = new PdfPTable(8);
                item.SetWidths(new float[] { 70f, 70f, 100f, 200f, 40f, 40f, 40f, 60f });
                item.WidthPercentage = 100;

                document.Open();

                string selectedBranch = _branchId != 0 ? branchRepository.Get(_branchId).Branch : "All Branches";
                item.AddCell(new PdfPCell(new Phrase(selectedBranch, fontHelvetica11Bold)) { Colspan = 8, HorizontalAlignment = 0, Border = 0, PaddingTop = 2f, PaddingBottom = 3f });
                item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica8)) { Colspan = 8, HorizontalAlignment = 0, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

                item.AddCell(new PdfPCell(new Phrase("OT Number", fontHelvetica8Bold)) { HorizontalAlignment = 1, VerticalAlignment = 2, PaddingTop = 2f, PaddingBottom = 5f });
                item.AddCell(new PdfPCell(new Phrase("OT Date", fontHelvetica8Bold)) { HorizontalAlignment = 1, VerticalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                item.AddCell(new PdfPCell(new Phrase("Barcode", fontHelvetica8Bold)) { HorizontalAlignment = 1, VerticalAlignment = 2, PaddingTop = 2f, PaddingBottom = 5f });
                item.AddCell(new PdfPCell(new Phrase("Item Description", fontHelvetica8Bold)) { HorizontalAlignment = 1, VerticalAlignment = 2, PaddingTop = 2f, PaddingBottom = 5f });
                item.AddCell(new PdfPCell(new Phrase("Quantity", fontHelvetica8Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                item.AddCell(new PdfPCell(new Phrase("Unit", fontHelvetica8Bold)) { HorizontalAlignment = 1, VerticalAlignment = 2, PaddingTop = 2f, PaddingBottom = 5f });
                item.AddCell(new PdfPCell(new Phrase("Cost", fontHelvetica8Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                item.AddCell(new PdfPCell(new Phrase("Amount", fontHelvetica8Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });

                var outNumberGroup = from d in stockOutItems.OrderBy(a => a.OTNumber)
                                    group d by new
                                    {
                                        d.OTNumber
                                    }
                                  into g
                                    select new
                                    {
                                        OTNumber = g.Key.OTNumber,
                                    };
                if (outNumberGroup.Any())
                {
                    decimal grandTotal = 0;
                    foreach (var outNumber in outNumberGroup)
                    {
                        decimal subTotal = 0;
                        var listStockOutItems = from d in stockOutItems.OrderBy(a => a.ItemDescription)
                                               where d.OTNumber == outNumber.OTNumber
                                               select d;
                        if (listStockOutItems.Any())
                        {
                            foreach (var stockItem in listStockOutItems)
                            {
                                item.AddCell(new PdfPCell(new Phrase(stockItem.OTNumber, fontHelvetica8)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(stockItem.OTDate, fontHelvetica8)) { HorizontalAlignment = 1, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(stockItem.Barcode, fontHelvetica8)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(stockItem.ItemDescription, fontHelvetica8)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(stockItem.Quantity.ToString("#,##0.00"), fontHelvetica8)) { HorizontalAlignment = 2, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(stockItem.Unit, fontHelvetica8)) { HorizontalAlignment = 1, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(stockItem.Cost.ToString("#,##0.00"), fontHelvetica8)) { HorizontalAlignment = 2, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(stockItem.TotalAmount.ToString("#,##0.00"), fontHelvetica8)) { HorizontalAlignment = 2, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                subTotal += stockItem.TotalAmount;
                            }
                            item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica8Bold)) { Colspan = 8, HorizontalAlignment = 2, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

                            item.AddCell(new PdfPCell(new Phrase("Sub-total :", fontHelvetica8Bold)) { Colspan = 7, HorizontalAlignment = 2, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });
                            item.AddCell(new PdfPCell(new Phrase(subTotal.ToString("#,##0.00"), fontHelvetica8Bold)) { HorizontalAlignment = 2, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

                            item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica8)) { Colspan = 8, HorizontalAlignment = 0, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

                            grandTotal += subTotal;
                        }
                    }
                    item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica8Bold)) { Colspan = 8, HorizontalAlignment = 2, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

                    item.AddCell(new PdfPCell(new Phrase("Printed on :", fontHelvetica10Bold)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 0f });
                    item.AddCell(new PdfPCell(new Phrase(DateTime.Now.ToLongDateString(), fontHelvetica10Italic)) { Colspan = 2, HorizontalAlignment = 0, Border = 0, PaddingTop = 0f });
                    item.AddCell(new PdfPCell(new Phrase("Grand Total :", fontHelvetica10Bold)) { Colspan = 4, HorizontalAlignment = 2, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });
                    item.AddCell(new PdfPCell(new Phrase(grandTotal.ToString("#,##0.00"), fontHelvetica10Bold)) { HorizontalAlignment = 2, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

                    item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica9)) { Colspan = 8, HorizontalAlignment = 0, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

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
            public int _branchId;
            public RepInventoryRepository repInventoryRepository;
            public SysCurrentRepository sysCurrentRepository;
            public MstCompanyRepository companyRepository;
            public ConfigureHeaderFooter(string startDate, string endDate, int branchId)
            {
                _startDate = startDate;
                _endDate = endDate;
                _branchId = branchId;
                repInventoryRepository = new RepInventoryRepository();
                sysCurrentRepository = new SysCurrentRepository();
                companyRepository = new MstCompanyRepository();
            }
            public override void OnEndPage(PdfWriter writer, Document document)
            {
                iTextSharp.text.Font fontHelvetica9Bold = FontFactory.GetFont(BaseFont.HELVETICA, 9, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fontHelvetica10 = FontFactory.GetFont(BaseFont.HELVETICA, 10);
                iTextSharp.text.Font fontHelvetica10Bold = FontFactory.GetFont(BaseFont.HELVETICA, 10, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fontHelvetica10Italic = FontFactory.GetFont(BaseFont.HELVETICA, 10, iTextSharp.text.Font.ITALIC);
                iTextSharp.text.Font fontHelvetica12Bold = FontFactory.GetFont(BaseFont.HELVETICA, 12, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fontHelvetica12 = FontFactory.GetFont(BaseFont.HELVETICA, 12, iTextSharp.text.Font.NORMAL);
                iTextSharp.text.Font fontHelvetica14Bold = FontFactory.GetFont(BaseFont.HELVETICA, 14, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fontHelvetica16Bold = FontFactory.GetFont(BaseFont.HELVETICA, 16, iTextSharp.text.Font.BOLD);

                Paragraph line = new Paragraph(new Chunk(new iTextSharp.text.pdf.draw.LineSeparator(0F, 100.0F, BaseColor.BLACK, Element.ALIGN_MIDDLE, 7F)));

                string documentTitle = "Stock - Out Detail Report";
                string company = sysCurrentRepository.GetCurrentSettings().CurrentCompanyName.ToUpper();
                string address = companyRepository.Get(sysCurrentRepository.GetCurrentSettings().CurrentCompanyId).Address;
                string contactNumber = companyRepository.Get(sysCurrentRepository.GetCurrentSettings().CurrentCompanyId).ContactNumber;

                PdfPTable header = new PdfPTable(4);
                header.SetWidths(new float[] { 20f, 30f, 20f, 50f });
                header.TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin;


                header.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Colspan = 4, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });

                header.AddCell(new PdfPCell(new Phrase(company, fontHelvetica16Bold)) { HorizontalAlignment = 0, Colspan = 2, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });
                header.AddCell(new PdfPCell(new Phrase(documentTitle, fontHelvetica16Bold)) { HorizontalAlignment = 2, Colspan = 2, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });

                header.AddCell(new PdfPCell(new Phrase(address, fontHelvetica12)) { HorizontalAlignment = 0, Colspan = 2, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });
                header.AddCell(new PdfPCell(new Phrase("From " + Convert.ToDateTime(_startDate).ToShortDateString() + " to " + Convert.ToDateTime(_endDate).ToShortDateString(), fontHelvetica10)) { Colspan = 4, HorizontalAlignment = 2, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 0, PaddingBottom = 0 });

                header.AddCell(new PdfPCell(new Phrase(contactNumber, fontHelvetica12)) { HorizontalAlignment = 0, Colspan = 4, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });

                header.WriteSelectedRows(0, -1, document.LeftMargin, writer.PageSize.GetTop(document.TopMargin) + 100f, writer.DirectContent);
            }
        }
    }
}
