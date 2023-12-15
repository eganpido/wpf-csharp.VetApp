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
    /// Interaction logic for MstTaxTypeDetailView.xaml
    /// </summary>
    public partial class MstTaxTypeDetailView : Window
    {
        public MstTaxTypeDetailView(int id)
        {
            InitializeComponent();
            DataContext = new MstTaxTypeDetailViewModel(id, this);
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Keyboard.Focus(txtTaxType);
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void txtTaxType_GotFocus(object sender, RoutedEventArgs e)
        {
            txtTaxType.SelectAll();
        }

        private void txtTaxRate_GotFocus(object sender, RoutedEventArgs e)
        {
            txtTaxRate.SelectAll();
        }
    }
}
