using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Xps;
using System.Windows.Xps.Packaging;

namespace WPF.VetApp.Reports
{
    /// <summary>
    /// Interaction logic for TrnSalesDetailReport.xaml
    /// </summary>
    public partial class Sample : Window
    {
        public Sample()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //Fix the size of the document
            PrintDialog pd = new PrintDialog();
            FD.PageHeight = pd.PrintableAreaHeight;
            FD.PageWidth = pd.PrintableAreaWidth;
            FD.PagePadding = new Thickness(30);
            FD.ColumnGap = 0;
            FD.ColumnWidth = pd.PrintableAreaWidth;

            ////to print the document directly without print preview
            IDocumentPaginatorSource dps = FD;
            pd.PrintDocument(dps.DocumentPaginator, "flow doc");

            //Print preview the document before printing
            //if (File.Exists("printPreview.xps")) File.Delete("printPreview.xps");
            //var xpsDocument = new XpsDocument("printPreview.xps", FileAccess.ReadWrite);
            //XpsDocumentWriter writer = XpsDocument.CreateXpsDocumentWriter(xpsDocument);
            //writer.Write(((IDocumentPaginatorSource)FD).DocumentPaginator);
            //var doc = xpsDocument.GetFixedDocumentSequence();
            //xpsDocument.Close();
            //var windows = new PrintPreview(doc);
            //windows.ShowDialog();
        }
    }
}
