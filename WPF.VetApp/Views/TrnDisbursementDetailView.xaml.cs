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
    /// <summary>
    /// Interaction logic for TrnDisbursementDetailView.xaml
    /// </summary>
    public partial class TrnDisbursementDetailView : Window
    {
        public TrnDisbursementDetailView(int id)
        {
            InitializeComponent();
            DataContext = new TrnDisbursementDetailViewModel(id, this);
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Keyboard.Focus(txtRemittanceDate);
        }
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void txtRemarks_GotFocus(object sender, RoutedEventArgs e)
        {
            txtRemarks.SelectAll();
        }

        private void txtAmount_GotFocus(object sender, RoutedEventArgs e)
        {
            txtAmount.SelectAll();
        }

        private void txtAmount1000_GotFocus(object sender, RoutedEventArgs e)
        {
            txtAmount1000.SelectAll();
        }

        private void txtAmount500_GotFocus(object sender, RoutedEventArgs e)
        {
            txtAmount500.SelectAll();
        }

        private void txtAmount200_GotFocus(object sender, RoutedEventArgs e)
        {
            txtAmount200.SelectAll();
        }

        private void txtAmount100_GotFocus(object sender, RoutedEventArgs e)
        {
            txtAmount100.SelectAll();
        }

        private void txtAmount50_GotFocus(object sender, RoutedEventArgs e)
        {
            txtAmount50.SelectAll();
        }

        private void txtAmount20_GotFocus(object sender, RoutedEventArgs e)
        {
            txtAmount20.SelectAll();
        }

        private void txtAmount10_GotFocus(object sender, RoutedEventArgs e)
        {
            txtAmount10.SelectAll();
        }

        private void txtAmount5_GotFocus(object sender, RoutedEventArgs e)
        {
            txtAmount5.SelectAll();
        }

        private void txtAmount1_GotFocus(object sender, RoutedEventArgs e)
        {
            txtAmount1.SelectAll();
        }

        private void txtAmount025_GotFocus(object sender, RoutedEventArgs e)
        {
            txtAmount025.SelectAll();
        }

        private void txtAmount010_GotFocus(object sender, RoutedEventArgs e)
        {
            txtAmount010.SelectAll();
        }

        private void txtAmount005_GotFocus(object sender, RoutedEventArgs e)
        {
            txtAmount005.SelectAll();
        }

        private void txtAmount001_GotFocus(object sender, RoutedEventArgs e)
        {
            txtAmount001.SelectAll();
        }

        private void btnUnlock_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnRemittance_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
