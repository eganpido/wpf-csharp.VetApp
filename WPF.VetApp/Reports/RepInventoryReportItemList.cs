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
    public partial class RepInventoryReportItemList : Form
    {
        public int _itemGroupId;
        public RepInventoryRepository repInventoryRepository;
        public MstArticleGroupRepository articleGroupRepository;
        public RepInventoryReportItemList(int itemGroupId)
        {
            _itemGroupId = itemGroupId;
            repInventoryRepository = new RepInventoryRepository();
            articleGroupRepository = new MstArticleGroupRepository();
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
                var fileName = "ItemList" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".pdf";

                Document document = new Document(PageSize.LETTER);
                document.SetMargins(15f, 15f, 140f, 30f);

                PdfWriter pdfWriter = PdfWriter.GetInstance(document, new FileStream(fileName, FileMode.Create));
                pdfWriter.PageEvent = new ConfigureHeaderFooter();

                var itemList = repInventoryRepository.ItemList(_itemGroupId);


                PdfPTable item = new PdfPTable(6);
                item.SetWidths(new float[] { 100f, 100f, 200f, 60f, 60f, 60f });
                item.WidthPercentage = 100;

                document.Open();

                string selectedItemGroup = _itemGroupId != 0 ? articleGroupRepository.Get(_itemGroupId).ArticleGroup : "All Item Group";
                item.AddCell(new PdfPCell(new Phrase(selectedItemGroup, fontHelvetica11Bold)) { Colspan = 9, HorizontalAlignment = 0, Border = 0, PaddingTop = 2f, PaddingBottom = 3f });
                item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica8)) { Colspan = 9, HorizontalAlignment = 0, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

                item.AddCell(new PdfPCell(new Phrase("Code", fontHelvetica8Bold)) { HorizontalAlignment = 1, VerticalAlignment = 2, PaddingTop = 2f, PaddingBottom = 5f });
                item.AddCell(new PdfPCell(new Phrase("Barcode", fontHelvetica8Bold)) { HorizontalAlignment = 1, VerticalAlignment = 2, PaddingTop = 2f, PaddingBottom = 5f });
                item.AddCell(new PdfPCell(new Phrase("Item Description", fontHelvetica8Bold)) { HorizontalAlignment = 1, VerticalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                item.AddCell(new PdfPCell(new Phrase("Unit", fontHelvetica8Bold)) { HorizontalAlignment = 1, VerticalAlignment = 2, PaddingTop = 2f, PaddingBottom = 5f });
                item.AddCell(new PdfPCell(new Phrase("Cost", fontHelvetica8Bold)) { HorizontalAlignment = 1, VerticalAlignment = 2, PaddingTop = 2f, PaddingBottom = 5f });
                item.AddCell(new PdfPCell(new Phrase("Price", fontHelvetica8Bold)) { HorizontalAlignment = 1, VerticalAlignment = 2, PaddingTop = 2f, PaddingBottom = 5f });

                var categoryGroup = from d in itemList.OrderBy(a => a.Category)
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
                    foreach (var category in categoryGroup)
                    {
                        var listItem = from d in itemList.OrderBy(a => a.Article)
                                             where d.Category == category.Category
                                             select d;
                        if (listItem.Any())
                        {
                            item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica8)) { Colspan = 9, HorizontalAlignment = 0, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });
                            item.AddCell(new PdfPCell(new Phrase(category.Category, fontHelvetica11Bold)) { Colspan = 9, HorizontalAlignment = 0, Border = 0, PaddingTop = 2f, PaddingBottom = 3f });
                            item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica8)) { Colspan = 9, HorizontalAlignment = 0, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

                            foreach (var list in listItem)
                            {
                                item.AddCell(new PdfPCell(new Phrase(list.ArticleCode, fontHelvetica8)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(list.ManualArticleCode, fontHelvetica8)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(list.Article, fontHelvetica8)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(list.Unit, fontHelvetica8)) { HorizontalAlignment = 2, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(list.Cost, fontHelvetica8)) { HorizontalAlignment = 2, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(list.Price, fontHelvetica8)) { HorizontalAlignment = 2, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                            }
                        }
                    }
                    item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica8Bold)) { Colspan = 9, HorizontalAlignment = 2, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

                    item.AddCell(new PdfPCell(new Phrase("Printed on :", fontHelvetica10Bold)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 0f });
                    item.AddCell(new PdfPCell(new Phrase(DateTime.Now.ToLongDateString(), fontHelvetica10Italic)) { Colspan = 2, HorizontalAlignment = 0, Border = 0, PaddingTop = 0f });
                    item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Colspan = 5, HorizontalAlignment = 2, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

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
            public RepInventoryRepository repInventoryRepository;
            public SysCurrentRepository sysCurrentRepository;
            public MstCompanyRepository companyRepository;
            public ConfigureHeaderFooter()
            {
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

                string documentTitle = "Item List";
                string company = sysCurrentRepository.GetCurrentSettings().CurrentCompanyName.ToUpper();
                string address = companyRepository.Get(sysCurrentRepository.GetCurrentSettings().CurrentCompanyId).Address;
                string contactNumber = companyRepository.Get(sysCurrentRepository.GetCurrentSettings().CurrentCompanyId).ContactNumber;

                PdfPTable header = new PdfPTable(4);
                header.SetWidths(new float[] { 20f, 30f, 20f, 50f });
                header.TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin;


                header.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Colspan = 4, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });

                header.AddCell(new PdfPCell(new Phrase(company, fontHelvetica16Bold)) { HorizontalAlignment = 0, Colspan = 2, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });
                header.AddCell(new PdfPCell(new Phrase(documentTitle, fontHelvetica16Bold)) { HorizontalAlignment = 2, Colspan = 2, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });

                header.AddCell(new PdfPCell(new Phrase(address, fontHelvetica12)) { HorizontalAlignment = 0, Colspan = 4, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });

                header.AddCell(new PdfPCell(new Phrase(contactNumber, fontHelvetica12)) { HorizontalAlignment = 0, Colspan = 4, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });

                header.WriteSelectedRows(0, -1, document.LeftMargin, writer.PageSize.GetTop(document.TopMargin) + 100f, writer.DirectContent);
            }
        }
    }
}
