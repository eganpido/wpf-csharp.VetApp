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
    /// Interaction logic for MstBranchDetailView.xaml
    /// </summary>
    public partial class MstBranchDetailView : Window
    {
        public MstBranchDetailView(int id, int companyId)
        {
            InitializeComponent();
            DataContext = new MstBranchDetailViewModel(id, companyId);
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void txtBranch_GotFocus(object sender, RoutedEventArgs e)
        {
            txtBranch.SelectAll();
        }

        private void txtAddress_GotFocus(object sender, RoutedEventArgs e)
        {
            txtAddress.SelectAll();
        }

        private void txtContactNumber_GotFocus(object sender, RoutedEventArgs e)
        {
            txtContactNumber.SelectAll();
        }

        private void txtTaxNumber_GotFocus(object sender, RoutedEventArgs e)
        {
            txtTaxNumber.SelectAll();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Keyboard.Focus(txtBranch);
        }
    }
}
