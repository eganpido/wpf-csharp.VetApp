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
    public partial class RepSalesCustomerWithPetDetails : Form
    {
        public int _customerId;
        public RepSalesRepository repSalesRepository;
        public RepSalesCustomerWithPetDetails(int customerId)
        {
            _customerId = customerId;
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
                var fileName = "CustomerInformationwithPetDetails" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".pdf";

                Document document = new Document(PageSize.A4);
                document.SetMargins(15f, 15f, 180f, 30f);

                PdfWriter pdfWriter = PdfWriter.GetInstance(document, new FileStream(fileName, FileMode.Create));
                pdfWriter.PageEvent = new ConfigureHeaderFooter(_customerId);

                var customers = repSalesRepository.CustomerList(_customerId);


                PdfPTable item = new PdfPTable(5);
                item.SetWidths(new float[] { 70f, 60f, 60f, 40f, 40f });
                item.WidthPercentage = 100;

                document.Open();

                if (customers.Any())
                {
                    foreach (var customer in customers)
                    {
                        item.AddCell(new PdfPCell(new Phrase(customer.Article, fontHelvetica10Bold)) { Colspan = 5, HorizontalAlignment = 0, Border = 0, PaddingTop = 2f, PaddingBottom = 3f });
                        item.AddCell(new PdfPCell(new Phrase(customer.ContactNumber, fontHelvetica10)) { Colspan = 5, HorizontalAlignment = 0, Border = 0, PaddingTop = 2f, PaddingBottom = 0 });
                        item.AddCell(new PdfPCell(new Phrase(customer.Address, fontHelvetica10)) { Colspan = 5, HorizontalAlignment = 0, Border = 0, PaddingTop = 2f, PaddingBottom = 0 });

                        var pets = repSalesRepository.CustomerPetList(customer.Id);
                        if (pets.Any())
                        {
                            item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10)) { Colspan = 5, HorizontalAlignment = 0, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });

                            item.AddCell(new PdfPCell(new Phrase("Pet Name", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                            item.AddCell(new PdfPCell(new Phrase("Species", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                            item.AddCell(new PdfPCell(new Phrase("Breed", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                            item.AddCell(new PdfPCell(new Phrase("Date of Birth", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });
                            item.AddCell(new PdfPCell(new Phrase("Gender", fontHelvetica9Bold)) { HorizontalAlignment = 1, PaddingTop = 2f, PaddingBottom = 5f });

                            foreach (var pet in pets)
                            {
                                item.AddCell(new PdfPCell(new Phrase(pet.PetName, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(pet.Species, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(pet.Breed, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(pet.DateOfBirth, fontHelvetica10)) { HorizontalAlignment = 0, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                                item.AddCell(new PdfPCell(new Phrase(pet.Gender, fontHelvetica10)) { HorizontalAlignment = 2, Border = 0, PaddingTop = 5f, PaddingBottom = 5f });
                            }
                            item.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica10)) { Colspan = 5, HorizontalAlignment = 0, Border = 0, PaddingTop = 1f, PaddingBottom = 3f });
                        }
                    }
                }
                document.Add(item);

                document.Close();

                Process.Start(fileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        class ConfigureHeaderFooter : PdfPageEventHelper
        {
            public int _customerId;
            public RepSalesRepository repSalesRepository;
            public ConfigureHeaderFooter(int customerId)
            {
                _customerId = customerId;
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

                string documentTitle = "Customer Information with Pet Details";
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

                header.WriteSelectedRows(0, -1, document.LeftMargin, writer.PageSize.GetTop(document.TopMargin) + 140f, writer.DirectContent);
            }
        }
    }
}
