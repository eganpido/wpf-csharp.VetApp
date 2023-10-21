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
            iTextSharp.text.Font fontHelvetica9 = FontFactory.GetFont(BaseFont.HELVETICA, 9);
            iTextSharp.text.Font fontHelvetica10 = FontFactory.GetFont(BaseFont.HELVETICA, 10);
            iTextSharp.text.Font fontHelvetica10Italic = FontFactory.GetFont(BaseFont.HELVETICA, 10, iTextSharp.text.Font.ITALIC);
            iTextSharp.text.Font fontHelvetica10Bold = FontFactory.GetFont(BaseFont.HELVETICA, 10, iTextSharp.text.Font.BOLD);
            iTextSharp.text.Font fontHelvetica14Bold = FontFactory.GetFont(BaseFont.HELVETICA, 14, iTextSharp.text.Font.BOLD);

            Paragraph line = new Paragraph(new Chunk(new iTextSharp.text.pdf.draw.LineSeparator(0.5F, 100.0F, BaseColor.DARK_GRAY, Element.ALIGN_MIDDLE, 10F)));

            Encoding utf8 = Encoding.UTF8;
            var fileName = "BillingStatement" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".pdf";

            Document document = new Document(PageSize.A4);
            document.SetMargins(15f, 15f, 157f, 30f);

            PdfWriter pdfWriter = PdfWriter.GetInstance(document, new FileStream(fileName, FileMode.Create));
            pdfWriter.PageEvent = new ConfigureHeaderFooter(_vrId);

            document.Open();
            var salesDetails = repSalesDetailPrintOutRepository.GetAllLocked(_vrId);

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
                foreach (var date in dateGroups)
                {
                    PdfPTable item = new PdfPTable(3);
                    item.SetWidths(new float[] { 20f, 70f, 30f });
                    item.WidthPercentage = 100;

                    var records = from d in salesDetails
                                  where d.SIDate == date.SIDate
                                  select d;
                    if (records.Any())
                    {
                        item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Colspan = 3, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f, HorizontalAlignment = 0, Border = 0 });
                        item.AddCell(new PdfPCell(new Phrase(date.SIDate, fontHelvetica10Bold)) { Colspan = 3, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f, HorizontalAlignment = 0, Border = 0 });
                        item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Colspan = 3, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 3f, HorizontalAlignment = 0, Border = 0 });
                        foreach (var record in records)
                        {
                            item.AddCell(new PdfPCell(new Phrase(record.Barcode, fontHelvetica9)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 0f });
                            item.AddCell(new PdfPCell(new Phrase(record.ItemDescription, fontHelvetica9)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 0f });
                            item.AddCell(new PdfPCell(new Phrase(record.Amount, fontHelvetica9)) { Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingTop = 3f, PaddingBottom = 0f, HorizontalAlignment = 2 });
                        }
                    }
                    document.Add(item);
                }
            }
            document.Close();

            Process.Start(fileName);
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

                PdfPTable header = new PdfPTable(4);
                header.SetWidths(new float[] { 20f, 30f, 20f, 50f });
                header.TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin;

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
                header.WriteSelectedRows(0, -1, document.LeftMargin, writer.PageSize.GetTop(document.TopMargin) + 140f, writer.DirectContent);
            }
        }
    }
}
