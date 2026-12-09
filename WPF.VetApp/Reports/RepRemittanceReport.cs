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
    public partial class RepRemittanceReport : Form
    {
        public int _id;
        public SysCurrentRepository sysCurrentRepository;
        public TrnDisbursementRepository disbursementRepository;
        public TrnCollectionLineRepository collectionLineRepository;
        public RepRemittanceReport(int Id)
        {
            InitializeComponent();
            _id = Id;
            sysCurrentRepository = new SysCurrentRepository();
            disbursementRepository = new TrnDisbursementRepository();
            collectionLineRepository = new TrnCollectionLineRepository();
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
                iTextSharp.text.Font fontHelvetica10Bold = FontFactory.GetFont(BaseFont.HELVETICA, 10, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fontHelvetica11Bold = FontFactory.GetFont(BaseFont.HELVETICA, 11, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fontHelvetica12Bold = FontFactory.GetFont(BaseFont.HELVETICA, 12, iTextSharp.text.Font.BOLD);
                iTextSharp.text.Font fontHelvetica14Bold = FontFactory.GetFont(BaseFont.HELVETICA, 14, iTextSharp.text.Font.BOLD);

                Paragraph line = new Paragraph(new Chunk(new iTextSharp.text.pdf.draw.LineSeparator(0.5F, 100.0F, BaseColor.DARK_GRAY, Element.ALIGN_MIDDLE, 10F)));

                Encoding utf32 = Encoding.UTF32;
                var fileName = "RemittanceReport" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".pdf";

                // 76mm = ~215.4 points
                var pgSize = new iTextSharp.text.Rectangle(215f, 13999f);
                Document document = new Document(pgSize);

                document.SetMargins(6f, 6f, 0f, 0f);

                PdfWriter pdfWriter = PdfWriter.GetInstance(document, new FileStream(fileName, FileMode.Create));

                document.Open();

                var disbursement = disbursementRepository.Get(_id);
                var payments = disbursementRepository.GetPaymentsGroupByPayType(disbursement.DisbursementDate);
                var paymentDetails = disbursementRepository.GetAllCollectionExceptCash(disbursement.DisbursementDate);
                decimal cashCollected = disbursementRepository.GetPaymentsGroupByPayType(disbursement.DisbursementDate).Where(a => a.PayTypeId == 1).Sum(a => Convert.ToDecimal(a.Amount));
                decimal cashInOut = disbursementRepository.GetAllCashInOut(disbursement.DisbursementDate, disbursement.Id, sysCurrentRepository.GetCurrentSettings().CurrentBranchId).Sum(a => Convert.ToDecimal(a.Amount));

                string documentTitle = "R E M I T T A N C E";
                string branch = sysCurrentRepository.GetCurrentSettings().CurrentBranchName;
                string disbursementNumber = disbursement.DisbursementNumber;
                string disbursementDate = disbursement.DisbursementDate;
                string payType = disbursement.PayType;
                string amount = disbursement.Amount;
                string amount1000 = disbursement.Amount1000;
                string amount500 = disbursement.Amount500;
                string amount200 = disbursement.Amount200;
                string amount100 = disbursement.Amount100;
                string amount50 = disbursement.Amount50;
                string amount20 = disbursement.Amount20;
                string amount10 = disbursement.Amount10;
                string amount5 = disbursement.Amount5;
                string amount1 = disbursement.Amount1;
                string amount025 = disbursement.Amount025;
                string amount010 = disbursement.Amount010;
                string amount005 = disbursement.Amount005;
                string amount001 = disbursement.Amount001;
                string remarks = disbursement.Remarks;
                string preparedBy = disbursement.CreatedByUsername;

                decimal overShort = Convert.ToDecimal(amount) - cashCollected + cashInOut;
                string overShortDisplay = overShort >= 0 ? overShort.ToString("#,##0.00") : "(" + Math.Abs(overShort).ToString("#,##0.00") + ")";

                PdfPTable detail = new PdfPTable(2);
                detail.SetWidths(new float[] { 100f, 90f });
                detail.WidthPercentage = 100;

                detail.AddCell(new PdfPCell(new Phrase(documentTitle, fontHelvetica11Bold)) { Colspan = 2, Border = 0, HorizontalAlignment = 1, Padding = 5f });
                detail.AddCell(new PdfPCell(new Phrase(branch, fontHelvetica10Bold)) { Colspan = 2, Border = 0, PaddingTop = 5f, HorizontalAlignment = 1 });
                detail.AddCell(new PdfPCell(new Phrase(preparedBy, fontHelvetica10)) { Colspan = 2, Border = 0, PaddingTop = 5f, HorizontalAlignment = 1 });
                detail.AddCell(new PdfPCell(new Phrase(line)) { Colspan = 2, Border = 0, PaddingTop = 5f });

                if (payments.Any())
                {
                    detail.AddCell(new PdfPCell(new Phrase("Payment", fontHelvetica10Bold)) { Colspan = 2, Border = 0, PaddingTop = -5f, HorizontalAlignment = 1 });
                    detail.AddCell(new PdfPCell(new Phrase(line)) { Colspan = 2, Border = 0, PaddingTop = 5f });

                    detail.AddCell(new PdfPCell(new Phrase("Pay Type", fontHelvetica10Bold)) { Border = 0, PaddingTop = -5f, HorizontalAlignment = 0 });
                    detail.AddCell(new PdfPCell(new Phrase("Amount", fontHelvetica10Bold)) { Border = 0, PaddingTop = -5f, HorizontalAlignment = 2 });
                    decimal totalPaidAmount = 0;
                    foreach (var payment in payments)
                    {
                        detail.AddCell(new PdfPCell(new Phrase(payment.PayType, fontHelvetica10)) { Border = 0, PaddingTop = 5f, HorizontalAlignment = 0 });
                        detail.AddCell(new PdfPCell(new Phrase(payment.Amount, fontHelvetica10)) { Border = 0, PaddingTop = 5f, HorizontalAlignment = 2 });
                        totalPaidAmount += Convert.ToDecimal(payment.Amount);
                    }
                    detail.AddCell(new PdfPCell(new Phrase(totalPaidAmount.ToString("#,##0.00"), fontHelvetica11Bold)) { Colspan = 2, Border = 0, PaddingTop = 5f, HorizontalAlignment = 2 });
                    detail.AddCell(new PdfPCell(new Phrase(line)) { Colspan = 2, Border = 0, PaddingTop = 5f });
                }

                detail.AddCell(new PdfPCell(new Phrase("Disbursement No. : ", fontHelvetica10Bold)) { Border = 0, PaddingTop = -5f, HorizontalAlignment = 2 });
                detail.AddCell(new PdfPCell(new Phrase(disbursementNumber, fontHelvetica10)) { Border = 0, PaddingTop = -5f, HorizontalAlignment = 0 });

                detail.AddCell(new PdfPCell(new Phrase("Disbursement Date : ", fontHelvetica10Bold)) { Border = 0, HorizontalAlignment = 2 });
                detail.AddCell(new PdfPCell(new Phrase(disbursementDate, fontHelvetica10)) { Border = 0, HorizontalAlignment = 0 });

                detail.AddCell(new PdfPCell(new Phrase("Pay Type : ", fontHelvetica10Bold)) { Border = 0, HorizontalAlignment = 2 });
                detail.AddCell(new PdfPCell(new Phrase(payType, fontHelvetica10)) { Border = 0, HorizontalAlignment = 0 });

                detail.AddCell(new PdfPCell(new Phrase(line)) { Colspan = 2, Border = 0, PaddingBottom = -5f });
                detail.AddCell(new PdfPCell(new Phrase("Amount Denomination", fontHelvetica10Bold)) { Colspan = 2, Border = 0, HorizontalAlignment = 1, Padding = 5f });
                detail.AddCell(new PdfPCell(new Phrase(line)) { Colspan = 2, Border = 0, PaddingBottom = -5f });
                document.Add(detail);

                PdfPTable denomination = new PdfPTable(4);
                denomination.SetWidths(new float[] { 30f, 30f, 30f, 30f });
                denomination.WidthPercentage = 100;

                denomination.AddCell(new PdfPCell(new Phrase(amount1000, fontHelvetica11)) { Border = 0, HorizontalAlignment = 1, PaddingLeft = 15f });
                denomination.AddCell(new PdfPCell(new Phrase(" x 1,000 ", fontHelvetica11Bold)) { Border = 0, HorizontalAlignment = 0, PaddingLeft = -20f });
                denomination.AddCell(new PdfPCell(new Phrase(amount5, fontHelvetica11)) { Border = 0, HorizontalAlignment = 1, PaddingLeft = 15f });
                denomination.AddCell(new PdfPCell(new Phrase(" x  5", fontHelvetica11Bold)) { Border = 0, HorizontalAlignment = 0, PaddingLeft = -20f });

                denomination.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica11Bold)) { Colspan = 4, Border = 0, Padding = -1f });

                denomination.AddCell(new PdfPCell(new Phrase(amount500, fontHelvetica11)) { Border = 0, HorizontalAlignment = 1, PaddingLeft = 15f });
                denomination.AddCell(new PdfPCell(new Phrase(" x  500", fontHelvetica11Bold)) { Border = 0, HorizontalAlignment = 0, PaddingLeft = -20f });
                denomination.AddCell(new PdfPCell(new Phrase(amount1, fontHelvetica11)) { Border = 0, HorizontalAlignment = 1, PaddingLeft = 15f });
                denomination.AddCell(new PdfPCell(new Phrase(" x  1", fontHelvetica11Bold)) { Border = 0, HorizontalAlignment = 0, PaddingLeft = -20f });

                denomination.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica11Bold)) { Colspan = 4, Border = 0, Padding = -1f });

                denomination.AddCell(new PdfPCell(new Phrase(amount200, fontHelvetica11)) { Border = 0, HorizontalAlignment = 1, PaddingLeft = 15f });
                denomination.AddCell(new PdfPCell(new Phrase(" x  200", fontHelvetica11Bold)) { Border = 0, HorizontalAlignment = 0, PaddingLeft = -20f });
                denomination.AddCell(new PdfPCell(new Phrase(amount025, fontHelvetica11)) { Border = 0, HorizontalAlignment = 1, PaddingLeft = 15f });
                denomination.AddCell(new PdfPCell(new Phrase(" x  0.25", fontHelvetica11Bold)) { Border = 0, HorizontalAlignment = 0, PaddingLeft = -20f });

                denomination.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica11Bold)) { Colspan = 4, Border = 0, Padding = -1f });

                denomination.AddCell(new PdfPCell(new Phrase(amount100, fontHelvetica11)) { Border = 0, HorizontalAlignment = 1, PaddingLeft = 15f });
                denomination.AddCell(new PdfPCell(new Phrase(" x  100", fontHelvetica11Bold)) { Border = 0, HorizontalAlignment = 0, PaddingLeft = -20f });
                denomination.AddCell(new PdfPCell(new Phrase(amount010, fontHelvetica11)) { Border = 0, HorizontalAlignment = 1, PaddingLeft = 15f });
                denomination.AddCell(new PdfPCell(new Phrase(" x  0.10", fontHelvetica11Bold)) { Border = 0, HorizontalAlignment = 0, PaddingLeft = -20f });

                denomination.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica11Bold)) { Colspan = 4, Border = 0, Padding = -1f });

                denomination.AddCell(new PdfPCell(new Phrase(amount50, fontHelvetica11)) { Border = 0, HorizontalAlignment = 1, PaddingLeft = 15f });
                denomination.AddCell(new PdfPCell(new Phrase(" x  50", fontHelvetica11Bold)) { Border = 0, HorizontalAlignment = 0, PaddingLeft = -20f });
                denomination.AddCell(new PdfPCell(new Phrase(amount005, fontHelvetica11)) { Border = 0, HorizontalAlignment = 1, PaddingLeft = 15f });
                denomination.AddCell(new PdfPCell(new Phrase(" x  0.05", fontHelvetica11Bold)) { Border = 0, HorizontalAlignment = 0, PaddingLeft = -20f });

                denomination.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica11Bold)) { Colspan = 4, Border = 0, Padding = -1f });

                denomination.AddCell(new PdfPCell(new Phrase(amount20, fontHelvetica11)) { Border = 0, HorizontalAlignment = 1, PaddingLeft = 15f });
                denomination.AddCell(new PdfPCell(new Phrase(" x  20", fontHelvetica11Bold)) { Border = 0, HorizontalAlignment = 0, PaddingLeft = -20f });
                denomination.AddCell(new PdfPCell(new Phrase(amount001, fontHelvetica11)) { Border = 0, HorizontalAlignment = 1, PaddingLeft = 15f });
                denomination.AddCell(new PdfPCell(new Phrase(" x  0.01", fontHelvetica11Bold)) { Border = 0, HorizontalAlignment = 0, PaddingLeft = -20f });

                denomination.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica11Bold)) { Colspan = 4, Border = 0, Padding = -1f });

                denomination.AddCell(new PdfPCell(new Phrase(amount10, fontHelvetica11)) { Border = 0, HorizontalAlignment = 1, PaddingLeft = 15f });
                denomination.AddCell(new PdfPCell(new Phrase(" x  10", fontHelvetica11Bold)) { Border = 0, HorizontalAlignment = 0, PaddingLeft = -20f });
                denomination.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica11)) { Border = 0, HorizontalAlignment = 1, PaddingLeft = 15f });
                denomination.AddCell(new PdfPCell(new Phrase(" ", fontHelvetica11Bold)) { Border = 0, HorizontalAlignment = 0, PaddingLeft = -20f });
                document.Add(denomination);

                PdfPTable detail1 = new PdfPTable(2);
                detail1.SetWidths(new float[] { 100f, 90f });
                detail1.WidthPercentage = 100;

                detail1.AddCell(new PdfPCell(new Phrase(line)) { Colspan = 2, Border = 0, PaddingBottom = -5f, PaddingTop = 10f });
                detail1.AddCell(new PdfPCell(new Phrase("Remitted Cash : ", fontHelvetica10Bold)) { Border = 0, HorizontalAlignment = 0, Padding = 5f });
                detail1.AddCell(new PdfPCell(new Phrase(amount, fontHelvetica10)) { Border = 0, HorizontalAlignment = 2, Padding = 5f });
                detail1.AddCell(new PdfPCell(new Phrase("Cash Collected : ", fontHelvetica10Bold)) { Border = 0, HorizontalAlignment = 0, Padding = 5f });
                detail1.AddCell(new PdfPCell(new Phrase(cashCollected.ToString("#,##0.00"), fontHelvetica10)) { Border = 0, HorizontalAlignment = 2, Padding = 5f });
                detail1.AddCell(new PdfPCell(new Phrase("Cash In/Out : ", fontHelvetica10Bold)) { Border = 0, HorizontalAlignment = 0, Padding = 5f });
                detail1.AddCell(new PdfPCell(new Phrase(cashInOut.ToString("#,##0.00"), fontHelvetica10)) { Border = 0, HorizontalAlignment = 2, Padding = 5f });
                detail1.AddCell(new PdfPCell(new Phrase("Over/(Short) : ", fontHelvetica10Bold)) { Border = 0, HorizontalAlignment = 0, Padding = 5f });
                detail1.AddCell(new PdfPCell(new Phrase(overShortDisplay, fontHelvetica10)) { Border = 0, HorizontalAlignment = 2, Padding = 5f });
                detail1.AddCell(new PdfPCell(new Phrase(line)) { Colspan = 2, Border = 0, PaddingBottom = 5f, PaddingTop = 3f });
                document.Add(detail1);

                PdfPTable detail2 = new PdfPTable(3);
                detail2.SetWidths(new float[] { 60f, 90f, 60f });
                detail2.WidthPercentage = 100;
                if (paymentDetails.Any())
                {
                    detail2.AddCell(new PdfPCell(new Phrase("Payment Details Except Cash", fontHelvetica10Bold)) { Colspan = 3, Border = 0, PaddingTop = -5f, HorizontalAlignment = 1 });
                    detail2.AddCell(new PdfPCell(new Phrase(line)) { Colspan = 3, Border = 0, PaddingTop = 5f });

                    detail2.AddCell(new PdfPCell(new Phrase("Pay Type", fontHelvetica10Bold)) { Border = 0, PaddingTop = 5f, HorizontalAlignment = 0 });
                    detail2.AddCell(new PdfPCell(new Phrase("Particulars", fontHelvetica10Bold)) { Border = 0, PaddingTop = 5f, HorizontalAlignment = 0 });
                    detail2.AddCell(new PdfPCell(new Phrase("Amount", fontHelvetica10Bold)) { Border = 0, PaddingTop = 5f, HorizontalAlignment = 2 });
                    decimal total = 0;
                    foreach (var payment in paymentDetails)
                    {
                        detail2.AddCell(new PdfPCell(new Phrase(payment.PayType, fontHelvetica10)) { Border = 0, PaddingTop = 5f, HorizontalAlignment = 0 });
                        detail2.AddCell(new PdfPCell(new Phrase(payment.Particulars, fontHelvetica10)) { Border = 0, PaddingTop = 5f, HorizontalAlignment = 0 });
                        detail2.AddCell(new PdfPCell(new Phrase(payment.Amount, fontHelvetica10)) { Border = 0, PaddingTop = 5f, HorizontalAlignment = 2 });
                        total += Convert.ToDecimal(payment.Amount);
                    }
                    detail2.AddCell(new PdfPCell(new Phrase(total.ToString("#,##0.00"), fontHelvetica11Bold)) { Colspan = 3, Border = 0, PaddingTop = 5f, HorizontalAlignment = 2 });
                    detail2.AddCell(new PdfPCell(new Phrase(line)) { Colspan = 3, Border = 0, PaddingTop = 5f });
                }
                document.Add(detail2);

                PdfPTable footer = new PdfPTable(2);
                footer.SetWidths(new float[] { 30f, 100f });
                footer.WidthPercentage = 100;
                footer.AddCell(new PdfPCell(new Phrase("Printed :", fontHelvetica10Bold)) { Border = 0, HorizontalAlignment = 0, PaddingLeft = 10f, PaddingTop = 20f, PaddingBottom = 5f });
                footer.AddCell(new PdfPCell(new Phrase(DateTime.Now.ToLongDateString() + " " + DateTime.Now.ToShortTimeString(), fontHelvetica10Italic)) { Border = 0, HorizontalAlignment = 0, PaddingLeft = 0f, PaddingTop = 20f, PaddingBottom = 5f });
                document.Add(footer);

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
