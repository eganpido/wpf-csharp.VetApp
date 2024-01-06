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
    public partial class RepInventoryReportStockCard : Form
    {
        public string _startDate;
        public string _endDate;
        public int _branchId;
        public int _itemId;
        public RepInventoryRepository repInventoryRepository;
        public MstBranchRepository branchRepository;
        public RepInventoryReportStockCard(string startDate, string endDate, int branchId, int itemId)
        {
            _startDate = startDate;
            _endDate = endDate;
            _branchId = branchId;
            _itemId = itemId;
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
                var fileName = "StockCard" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".pdf";

                Document document = new Document(PageSize.LETTER);
                document.SetMargins(15f, 15f, 140f, 30f);

                PdfWriter pdfWriter = PdfWriter.GetInstance(document, new FileStream(fileName, FileMode.Create));
                pdfWriter.PageEvent = new ConfigureHeaderFooter(_startDate, _endDate, _branchId, _itemId);

                var stockCard = repInventoryRepository.StockCardReport(_startDate, _endDate, _branchId, _itemId);


                PdfPTable item = new PdfPTable(8);
                item.SetWidths(new float[] { 130f, 110f, 120f, 60f, 80f, 80f, 80f, 80f });
                item.WidthPercentage = 100;

                document.Open();

                string selectedBranch = _branchId != 0 ? branchRepository.Get(_branchId).Branch : "All Branches";
                item.AddCell(new PdfPCell(new Phrase(selectedBranch, fontHelvetica11Bold)) { Colspan = 8, HorizontalAlignment = 0, Border = 0, PaddingTop = 2f, PaddingBottom = 3f });
                item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica8)) { Colspan = 8, HorizontalAlignment = 0, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

                item.AddCell(new PdfPCell(new Phrase("Date", fontHelvetica8Bold)) { Rowspan = 2, HorizontalAlignment = 1, VerticalAlignment = 2, PaddingTop = 2f, PaddingBottom = 5f });
                item.AddCell(new PdfPCell(new Phrase("Document", fontHelvetica8Bold)) { Rowspan = 2, HorizontalAlignment = 1, VerticalAlignment = 2, PaddingTop = 2f, PaddingBottom = 5f });
                item.AddCell(new PdfPCell(new Phrase("Doc. Ref. No.", fontHelvetica8Bold)) { Rowspan = 2, HorizontalAlignment = 1, VerticalAlignment = 2, PaddingTop = 2f, PaddingBottom = 5f });
                item.AddCell(new PdfPCell(new Phrase("Unit", fontHelvetica8Bold)) { Rowspan = 2, HorizontalAlignment = 1, VerticalAlignment = 2, PaddingTop = 2f, PaddingBottom = 5f });
                item.AddCell(new PdfPCell(new Phrase("Quantity", fontHelvetica8Bold)) { Colspan = 4, HorizontalAlignment = 1, VerticalAlignment = 2, PaddingTop = 2f, PaddingBottom = 5f });
                item.AddCell(new PdfPCell(new Phrase("Beg.", fontHelvetica8Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                item.AddCell(new PdfPCell(new Phrase("In", fontHelvetica8Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                item.AddCell(new PdfPCell(new Phrase("Out", fontHelvetica8Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                item.AddCell(new PdfPCell(new Phrase("End", fontHelvetica8Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });

                var itemGroup = from d in stockCard.OrderBy(a => a.ItemDescription)
                                    group d by new
                                    {
                                        d.ItemDescription
                                    }
                                  into g
                                    select new
                                    {
                                        ItemDescription = g.Key.ItemDescription,
                                    };
                if (itemGroup.Any())
                {
                    decimal grandTotal = 0;
                    foreach (var itemDescription in itemGroup)
                    {
                        var inventoryItems = from d in stockCard.OrderBy(a => a.ItemDescription)
                                             where d.ItemDescription == itemDescription.ItemDescription
                                             select d;
                        if (inventoryItems.Any())
                        {
                            item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica8)) { Colspan = 8, HorizontalAlignment = 0, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });
                            item.AddCell(new PdfPCell(new Phrase(itemDescription.ItemDescription, fontHelvetica11Bold)) { Colspan = 8, HorizontalAlignment = 0, Border = 0, PaddingTop = 2f, PaddingBottom = 3f });
                            item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica8)) { Colspan = 8, HorizontalAlignment = 0, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

                            foreach (var invItem in inventoryItems)
                            {
                                item.AddCell(new PdfPCell(new Phrase(invItem.InventoryDate.ToShortDateString() + " " + invItem.InventoryDate.ToShortTimeString(), fontHelvetica8)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(invItem.Document, fontHelvetica8)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(invItem.DocumentNo, fontHelvetica8)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(invItem.Unit, fontHelvetica8)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(invItem.BeginningQty.ToString("#,##0.00"), fontHelvetica8)) { HorizontalAlignment = 2, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(invItem.InQty.ToString("#,##0.00"), fontHelvetica8)) { HorizontalAlignment = 2, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(invItem.OutQty.ToString("#,##0.00"), fontHelvetica8)) { HorizontalAlignment = 2, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(invItem.EndingQty.ToString("#,##0.00"), fontHelvetica8)) { HorizontalAlignment = 2, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                grandTotal += invItem.EndingQty;
                            }
                        }
                    }
                    item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica8Bold)) { Colspan = 8, HorizontalAlignment = 2, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

                    item.AddCell(new PdfPCell(new Phrase("Printed on :", fontHelvetica10Bold)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 0f });
                    item.AddCell(new PdfPCell(new Phrase(DateTime.Now.ToLongDateString(), fontHelvetica10Italic)) { Colspan = 3, HorizontalAlignment = 0, Border = 0, PaddingTop = 0f });
                    item.AddCell(new PdfPCell(new Phrase("Balance Qty :", fontHelvetica10Bold)) { Colspan = 3, HorizontalAlignment = 2, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });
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
            public int _itemId;
            public RepInventoryRepository repInventoryRepository;
            public SysCurrentRepository sysCurrentRepository;
            public MstCompanyRepository companyRepository;
            public ConfigureHeaderFooter(string startDate, string endDate, int branchId, int itemId)
            {
                _startDate = startDate;
                _endDate = endDate;
                _branchId = branchId;
                _itemId = itemId;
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

                string documentTitle = "Stock Card";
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
