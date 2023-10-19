using System;
using System.Collections.Generic;
using System.Linq;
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

namespace WPF.VetApp.Reports
{
    /// <summary>
    /// Interaction logic for TrnSalesDetailReport.xaml
    /// </summary>
    public partial class TrnSalesDetailReport : Window
    {
        public TrnSalesDetailReport()
        {
            InitializeComponent();
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void btnPrint_Click(object sender, RoutedEventArgs e)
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
        }
    }
}
