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
    public partial class RepPrescriptionPrintOut : Form
    {
        public int vrId;
        public SysCurrentRepository sysCurrentRepository;
        public TrnVetRecordPrescriptionRepository prescriptionRepository;
        public RepPrescriptionPrintOut(int _vrId)
        {
            vrId = _vrId;
            sysCurrentRepository = new SysCurrentRepository();
            prescriptionRepository = new TrnVetRecordPrescriptionRepository();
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

                string watermarkPath = "/Images/Health.png";
                iTextSharp.text.Image watermark = iTextSharp.text.Image.GetInstance(Application.StartupPath + watermarkPath);
                watermark.ScaleToFit(400, 400);
                watermark.Alignment = iTextSharp.text.Image.UNDERLYING;
                watermark.SetAbsolutePosition((PageSize.LETTER.Width - watermark.ScaledWidth) / 2, (PageSize.LETTER.Height - watermark.ScaledHeight) / 2);


                Paragraph line = new Paragraph(new Chunk(new iTextSharp.text.pdf.draw.LineSeparator(0.5F, 100.0F, BaseColor.DARK_GRAY, Element.ALIGN_MIDDLE, 10F)));

                Encoding utf8 = Encoding.UTF8;
                var fileName = "Prescription" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".pdf";

                Document document = new Document(PageSize.LETTER);
                document.SetMargins(20f, 15f, 245f, 50f);

                PdfWriter pdfWriter = PdfWriter.GetInstance(document, new FileStream(fileName, FileMode.Create));
                pdfWriter.PageEvent = new ConfigureHeaderFooter(vrId);

                var prescriptions = prescriptionRepository.GetAll(vrId).OrderBy(a => Convert.ToInt32(a.SortNumber));

                PdfPTable item = new PdfPTable(4);
                item.SetWidths(new float[] { 20f, 100f, 100f, 100f });
                item.WidthPercentage = 100;

                document.Open();

                document.Add(watermark);

                if (prescriptions.Any())
                {

                    foreach (var record in prescriptions)
                    {
                        item.AddCell(new PdfPCell(new Phrase(record.SortNumber + ".", fontHelvetica10Bold)) { HorizontalAlignment = 2, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingBottom = 10f });
                        item.AddCell(new PdfPCell(new Phrase(record.Item, fontHelvetica10Bold)) { HorizontalAlignment = 0, Colspan = 3, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingBottom = 10f });
                        item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { HorizontalAlignment = 0, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingBottom = 10f });
                        item.AddCell(new PdfPCell(new Phrase(record.Remarks, fontHelvetica10)) { HorizontalAlignment = 0, Colspan = 3, Border = 0, PaddingLeft = 3f, PaddingRight = 3f, PaddingBottom = 10f });
                    }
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
            public int vrId;
            public SysCurrentRepository sysCurrentRepository;
            public TrnVetRecordRepository vetRecordRepository;
            public MstBranchRepository branchRepository;
            public MstDoctorRepository doctorRepository;
            public ConfigureHeaderFooter(int _vrId)
            {
                vrId = _vrId;
                sysCurrentRepository = new SysCurrentRepository();
                vetRecordRepository = new TrnVetRecordRepository();
                branchRepository = new MstBranchRepository();
                doctorRepository = new MstDoctorRepository();
            }
            public override void OnEndPage(PdfWriter writer, Document document)
            {
                iTextSharp.text.Font fontHelvetica9Bold = FontFactory.GetFont(BaseFont.HELVETICA, 9, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fontHelvetica10 = FontFactory.GetFont(BaseFont.HELVETICA, 10);
                iTextSharp.text.Font fontHelvetica10Italic = FontFactory.GetFont(BaseFont.HELVETICA, 10, iTextSharp.text.Font.ITALIC);
                iTextSharp.text.Font fontHelvetica10Bold = FontFactory.GetFont(BaseFont.HELVETICA, 10, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fontHelvetica10BoldRed = FontFactory.GetFont(BaseFont.HELVETICA, 10, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.RED);
                iTextSharp.text.Font fontHelvetica12Bold = FontFactory.GetFont(BaseFont.HELVETICA, 12, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fontHelvetica12 = FontFactory.GetFont(BaseFont.HELVETICA, 12);
                iTextSharp.text.Font fontHelvetica14Bold = FontFactory.GetFont(BaseFont.HELVETICA, 14, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fontHelvetica16Bold = FontFactory.GetFont(BaseFont.HELVETICA, 16, iTextSharp.text.Font.BOLD);

                Paragraph line = new Paragraph(new Chunk(new iTextSharp.text.pdf.draw.LineSeparator(0F, 80.0F, BaseColor.BLACK, Element.ALIGN_MIDDLE, 7F)));

                int branchId = sysCurrentRepository.GetCurrentSettings().CurrentBranchId;
                var record = vetRecordRepository.Get(vrId);
                var branchRecord = branchRepository.Get(branchId);
                int? doctorId;
                string eSignature = "";
                if (record.DoctorId != null)
                {
                    doctorId = record.DoctorId;
                    eSignature = doctorRepository.Get(doctorId).SignatureAttachmentFileName;
                }

                string owner = record.Customer;
                string patientName = record.PetName;
                string recordDate = record.VetRecordDate;
                string returnOn = record.ReturnOn != null ? Convert.ToDateTime(record.ReturnOn).ToShortDateString() : null;
                string branchAddress = branchRecord.Address;
                string branchContact = branchRecord.ContactNumber;
                string imagePath = "/Images/StreetSmartLogo.png";
                string rxPath = "/Images/RX.png";
                string esignaturePath = "/ESignature/" + eSignature;
                

                PdfPTable header = new PdfPTable(2);
                header.SetWidths(new float[] { 10f, 50f });
                header.TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin;

                iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(Application.StartupPath + imagePath);
                iTextSharp.text.Image rx = iTextSharp.text.Image.GetInstance(Application.StartupPath + rxPath);
                iTextSharp.text.Image esignature = iTextSharp.text.Image.GetInstance(Application.StartupPath + esignaturePath);
                img.ScaleToFit(200f, 200f);
                rx.ScaleToFit(40f, 40f);
                esignature.ScaleToFit(100f, 50f);

                header.AddCell(new PdfPCell(img) { Border = 0, Colspan = 2, HorizontalAlignment = 0 });

                header.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Colspan = 2, Border = 0, PaddingLeft = 1f, PaddingRight = 1f, PaddingTop = 3f, PaddingBottom = 3f });
                header.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Colspan = 2, Border = 0, PaddingLeft = 1f, PaddingRight = 1f, PaddingTop = 3f, PaddingBottom = 3f });

                header.AddCell(new PdfPCell(new Phrase("Owner : ", fontHelvetica10Bold)) { HorizontalAlignment = 0, Border = 0, PaddingLeft = 1f, PaddingRight = 1f, PaddingTop = 3f, PaddingBottom = 3f });
                header.AddCell(new PdfPCell(new Phrase(owner, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingLeft = 1f, PaddingRight = 1f, PaddingTop = 3f, PaddingBottom = 3f });

                header.AddCell(new PdfPCell(new Phrase("Patient Name : ", fontHelvetica10Bold)) { HorizontalAlignment = 0, Border = 0, PaddingLeft = 1f, PaddingRight = 1f, PaddingTop = 3f, PaddingBottom = 3f });
                header.AddCell(new PdfPCell(new Phrase(patientName, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingLeft = 1f, PaddingRight = 1f, PaddingTop = 3f, PaddingBottom = 3f });

                header.AddCell(new PdfPCell(new Phrase("Date : ", fontHelvetica10Bold)) { HorizontalAlignment = 0, Border = 0, PaddingLeft = 1f, PaddingRight = 1f, PaddingTop = 3f, PaddingBottom = 3f });
                header.AddCell(new PdfPCell(new Phrase(recordDate, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingLeft = 1f, PaddingRight = 1f, PaddingTop = 3f, PaddingBottom = 3f });

                header.AddCell(new PdfPCell(new Phrase("Return On : ", fontHelvetica10Bold)) { HorizontalAlignment = 0, Border = 0, PaddingLeft = 1f, PaddingRight = 1f, PaddingTop = 3f, PaddingBottom = 3f });
                header.AddCell(new PdfPCell(new Phrase(returnOn, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingLeft = 1f, PaddingRight = 1f, PaddingTop = 3f, PaddingBottom = 3f });

                header.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10Bold)) { Colspan = 2, Border = 0, PaddingLeft = 1f, PaddingRight = 1f, PaddingTop = 3f, PaddingBottom = 3f });

                header.AddCell(new PdfPCell(rx) { Border = 0, Colspan = 2, HorizontalAlignment = 0 });

                header.WriteSelectedRows(0, -1, document.LeftMargin, writer.PageSize.GetTop(document.TopMargin) + 220f, writer.DirectContent);

                PdfPTable footer = new PdfPTable(2);
                footer.SetWidths(new float[] { 10f, 100f });
                footer.TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin;
                footer.AddCell(new PdfPCell(new Phrase("PRC No.", fontHelvetica10Bold)) { Border = 0, PaddingTop = 0f });
                footer.AddCell(new PdfPCell(esignature) { Rowspan = 2, HorizontalAlignment = 1, Border = 0, PaddingTop = 0f, PaddingLeft = -45f });
                footer.AddCell(new PdfPCell(new Phrase("PTR No. ", fontHelvetica10Bold)) {Border = 0, PaddingTop = 0f });
                footer.AddCell(new PdfPCell(new Phrase(line)) { HorizontalAlignment = 0, Colspan = 2, Border = 0, PaddingTop = -15f });
                footer.AddCell(new PdfPCell(new Phrase(branchAddress, fontHelvetica10BoldRed)) { HorizontalAlignment = 1, Border = 0, Colspan = 2, PaddingBottom = 5f });
                footer.AddCell(new PdfPCell(new Phrase(branchContact, fontHelvetica10BoldRed)) { HorizontalAlignment = 1, Border = 0, Colspan = 2, PaddingTop = 0f });
                footer.WriteSelectedRows(0, -1, document.LeftMargin, writer.PageSize.GetBottom(document.BottomMargin) + 60f, writer.DirectContent);
            }
        }
    }
}
