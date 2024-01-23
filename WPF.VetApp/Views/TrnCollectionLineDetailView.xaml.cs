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
    /// Interaction logic for TrnCollectionLineDetailView.xaml
    /// </summary>
    public partial class TrnCollectionLineDetailView : Window
    {
        public TrnCollectionLineDetailView(int id, int orId, decimal salesBalanceAmount)
        {
            InitializeComponent();
            DataContext = new TrnCollectionLineDetailViewModel(id, orId, this, salesBalanceAmount);
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Keyboard.Focus(cbPayType);
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void txtParticulars_GotFocus(object sender, RoutedEventArgs e)
        {
            txtParticulars.SelectAll();
        }

        private void txtCheckBank_GotFocus(object sender, RoutedEventArgs e)
        {
            txtCheckBank.SelectAll();
        }

        private void txtAmount_GotFocus(object sender, RoutedEventArgs e)
        {
            txtAmount.SelectAll();
        }

        private void txtChangeAmount_GotFocus(object sender, RoutedEventArgs e)
        {

        }

        private void txtTotalAmount_GotFocus(object sender, RoutedEventArgs e)
        {

        }
    }
}
