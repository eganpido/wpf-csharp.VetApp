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
    public partial class RepStockOutDetailPrintOut : Form
    {
        public int _inId;
        public SysCurrentRepository sysCurrentRepository;
        public TrnStockOutRepository stockOutRepository;
        public TrnStockOutItemRepository stockOutItemRepository;
        public RepStockOutDetailPrintOut(int inId)
        {
            _inId = inId;
            sysCurrentRepository = new SysCurrentRepository();
            stockOutRepository = new TrnStockOutRepository();
            stockOutItemRepository = new TrnStockOutItemRepository();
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
                var fileName = "StockInDetail" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".pdf";

                Document document = new Document(PageSize.LETTER);
                document.SetMargins(15f, 15f, 175f, 50f);

                PdfWriter pdfWriter = PdfWriter.GetInstance(document, new FileStream(fileName, FileMode.Create));
                pdfWriter.PageEvent = new ConfigureHeaderFooter(_inId);

                var stockOutItems = stockOutItemRepository.GetAll(_inId);

                PdfPTable item = new PdfPTable(6);
                item.SetWidths(new float[] { 20f, 20f, 20f, 70f, 30f, 30f });
                item.WidthPercentage = 100;

                document.Open();

                if (stockOutItems.Any())
                {
                    decimal totalAmount = 0;

                    foreach (var record in stockOutItems)
                    {
                        item.AddCell(new PdfPCell(new Phrase(record.Quantity, fontHelvetica9)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f });
                        item.AddCell(new PdfPCell(new Phrase(record.Unit, fontHelvetica9)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f });
                        item.AddCell(new PdfPCell(new Phrase(record.Barcode, fontHelvetica9)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f });
                        item.AddCell(new PdfPCell(new Phrase(record.Item, fontHelvetica9)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f });
                        item.AddCell(new PdfPCell(new Phrase(record.Cost, fontHelvetica9)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f, HorizontalAlignment = 2 });
                        item.AddCell(new PdfPCell(new Phrase(record.Amount, fontHelvetica9)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f, HorizontalAlignment = 2 });
                        totalAmount += Convert.ToDecimal(record.Amount);
                    }
                    item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Colspan = 6, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, HorizontalAlignment = 2 });
                    item.AddCell(new PdfPCell(new Phrase(line)) { Colspan = 6, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, HorizontalAlignment = 2 });
                    item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Colspan = 6, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, HorizontalAlignment = 2 });
                    item.AddCell(new PdfPCell(new Phrase("Total :", fontHelvetica10Bold)) { Colspan = 5, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, HorizontalAlignment = 2 });
                    item.AddCell(new PdfPCell(new Phrase(totalAmount.ToString("#,##0.00"), fontHelvetica11Bold)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f, HorizontalAlignment = 2 });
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
            public int _inId;
            public SysCurrentRepository sysCurrentRepository;
            public MstCompanyRepository companyRepository;
            public MstUserRepository userRepository;
            public TrnStockOutRepository stockOutRepository;
            public ConfigureHeaderFooter(int inId)
            {
                _inId = inId;
                sysCurrentRepository = new SysCurrentRepository();
                stockOutRepository = new TrnStockOutRepository();
                companyRepository = new MstCompanyRepository();
                userRepository = new MstUserRepository();
            }
            public override void OnEndPage(PdfWriter writer, Document document)
            {
                iTextSharp.text.Font fontHelvetica9Bold = FontFactory.GetFont(BaseFont.HELVETICA, 9, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fontHelvetica10 = FontFactory.GetFont(BaseFont.HELVETICA, 10);
                iTextSharp.text.Font fontHelvetica10Italic = FontFactory.GetFont(BaseFont.HELVETICA, 10, iTextSharp.text.Font.ITALIC);
                iTextSharp.text.Font fontHelvetica10Bold = FontFactory.GetFont(BaseFont.HELVETICA, 10, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fontHelvetica12Bold = FontFactory.GetFont(BaseFont.HELVETICA, 12, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fontHelvetica12 = FontFactory.GetFont(BaseFont.HELVETICA, 12);
                iTextSharp.text.Font fontHelvetica14Bold = FontFactory.GetFont(BaseFont.HELVETICA, 14, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fontHelvetica16Bold = FontFactory.GetFont(BaseFont.HELVETICA, 16, iTextSharp.text.Font.BOLD);

                Paragraph line = new Paragraph(new Chunk(new iTextSharp.text.pdf.draw.LineSeparator(0F, 100.0F, BaseColor.BLACK, Element.ALIGN_MIDDLE, 7F)));

                var stockIn = stockOutRepository.Get(_inId);

                string documentTitle = "STOCK - OUT";
                string company = sysCurrentRepository.GetCurrentSettings().CurrentCompanyName.ToUpper();
                string address = companyRepository.Get(sysCurrentRepository.GetCurrentSettings().CurrentCompanyId).Address;
                string contactNumber = companyRepository.Get(sysCurrentRepository.GetCurrentSettings().CurrentCompanyId).ContactNumber;
                string branch = sysCurrentRepository.GetCurrentSettings().CurrentBranchName;
                string preparedBy = userRepository.Get(sysCurrentRepository.GetCurrentSettings().CurrentUserId).FullName;

                PdfPTable header = new PdfPTable(4);
                header.SetWidths(new float[] { 20f, 30f, 20f, 50f });
                header.TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin;

                header.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Colspan = 4, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });

                header.AddCell(new PdfPCell(new Phrase(company, fontHelvetica16Bold)) { HorizontalAlignment = 0, Colspan = 2, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });
                header.AddCell(new PdfPCell(new Phrase(documentTitle, fontHelvetica16Bold)) { HorizontalAlignment = 2, Colspan = 2, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });

                header.AddCell(new PdfPCell(new Phrase(address, fontHelvetica12)) { HorizontalAlignment = 0, Colspan = 2, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });
                header.AddCell(new PdfPCell(new Phrase(branch, fontHelvetica12Bold)) { HorizontalAlignment = 2, Colspan = 2, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });

                header.AddCell(new PdfPCell(new Phrase(contactNumber, fontHelvetica12)) { HorizontalAlignment = 0, Colspan = 4, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });

                header.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Colspan = 4, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });

                header.AddCell(new PdfPCell(new Phrase("Stock-Out No. : ", fontHelvetica10Bold)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });
                header.AddCell(new PdfPCell(new Phrase(stockIn.OTNumber, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });
                header.AddCell(new PdfPCell(new Phrase("Manual Out No. : ", fontHelvetica10Bold)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });
                header.AddCell(new PdfPCell(new Phrase(stockIn.ManualOTNumber, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });

                header.AddCell(new PdfPCell(new Phrase("Particulars : ", fontHelvetica10Bold)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });
                header.AddCell(new PdfPCell(new Phrase(stockIn.Particulars, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });
                header.AddCell(new PdfPCell(new Phrase("Date : ", fontHelvetica10Bold)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });
                header.AddCell(new PdfPCell(new Phrase(stockIn.OTDate, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f });

                PdfPTable item = new PdfPTable(6);
                item.SetWidths(new float[] { 20f, 20f, 20f, 70f, 30f, 30f });
                item.TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin;
                item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Border = 0, Colspan = 6, PaddingTop = 0f });
                item.AddCell(new PdfPCell(new Phrase("Quantity", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                item.AddCell(new PdfPCell(new Phrase("Unit", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                item.AddCell(new PdfPCell(new Phrase("Item Code", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                item.AddCell(new PdfPCell(new Phrase("Item Description", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                item.AddCell(new PdfPCell(new Phrase("Cost", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                item.AddCell(new PdfPCell(new Phrase("Amount", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });

                header.AddCell(new PdfPCell(item) { Border = 0, Colspan = 4, PaddingBottom = -5f, PaddingLeft = 0f, PaddingRight = 0f });
                header.WriteSelectedRows(0, -1, document.LeftMargin, writer.PageSize.GetTop(document.TopMargin) + 160f, writer.DirectContent);

                PdfPTable footer = new PdfPTable(2);
                footer.SetWidths(new float[] { 20f, 100f });
                footer.TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin;
                footer.AddCell(new PdfPCell(new Phrase("Prepared By :", fontHelvetica10Bold)) { Border = 0, Colspan = 2, PaddingTop = 0f });
                footer.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Colspan = 2, Border = 0, PaddingTop = 0f });
                footer.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Colspan = 2, Border = 0, PaddingTop = 0f });
                footer.AddCell(new PdfPCell(new Phrase(line)) { Border = 0, PaddingTop = 0f });
                footer.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Border = 0, PaddingTop = 0f });
                footer.AddCell(new PdfPCell(new Phrase(preparedBy, fontHelvetica10Bold)) { HorizontalAlignment = 0, Border = 0, Colspan = 2, PaddingTop = 0f });
                footer.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Colspan = 2, Border = 0, PaddingTop = 0f });
                footer.AddCell(new PdfPCell(new Phrase("Printed on :", fontHelvetica10Bold)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 0f });
                footer.AddCell(new PdfPCell(new Phrase(DateTime.Now.ToLongDateString(), fontHelvetica10Italic)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 0f });
                footer.WriteSelectedRows(0, -1, document.LeftMargin, writer.PageSize.GetBottom(document.BottomMargin) + 60f, writer.DirectContent);
            }
        }
    }
}
