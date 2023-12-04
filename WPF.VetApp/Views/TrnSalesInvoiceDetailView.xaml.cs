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
    public partial class TrnSalesInvoiceDetailView : Window
    {
        public TrnSalesInvoiceDetailView(int siId, int customerId, int vrId)
        {
            InitializeComponent();
            DataContext = new TrnSalesInvoiceDetailViewModel(siId, customerId, vrId);
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Keyboard.Focus(txtBillingDate);
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void txtRemarks_GotFocus(object sender, RoutedEventArgs e)
        {
            txtRemarks.SelectAll();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            dgSalesInvoiceItemList.SelectedItem = null;
        }

        private void btnEditItem_Click(object sender, RoutedEventArgs e)
        {
            dgSalesInvoiceItemList.SelectedItem = null;
        }

        private void btnAddItem_Click(object sender, RoutedEventArgs e)
        {
            dgSalesInvoiceItemList.SelectedItem = null;
        }

        private void btnUnlock_Click(object sender, RoutedEventArgs e)
        {
            dgSalesInvoiceItemList.SelectedItem = null;
        }

        private void btnLock_Click(object sender, RoutedEventArgs e)
        {
            dgSalesInvoiceItemList.SelectedItem = null;
        }
    }
}
