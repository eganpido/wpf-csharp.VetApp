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
using WPF.VetApp.ViewModels;

namespace WPF.VetApp.Views
{
    public partial class TrnSalesInvoiceListView : Window
    {
        public TrnSalesInvoiceListView(int vrId, int customerId)
        {
            InitializeComponent();
            DataContext = new TrnSalesInvoiceViewModel(vrId, customerId, this);
        }
        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            dgSalesInvoiceList.SelectedItem = null;
        }
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            dgSalesInvoiceList.SelectedItem = null;
        }
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            dgSalesInvoiceList.SelectedItem = null;
        }
        private void txtSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            dgSalesInvoiceList.SelectedItem = null;
        }

        private void btnPrint_Click(object sender, RoutedEventArgs e)
        {
            dgSalesInvoiceList.SelectedItem = null;
        }
    }
}
