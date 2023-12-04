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
    /// Interaction logic for TrnStockOutDetailView.xaml
    /// </summary>
    public partial class TrnStockOutDetailView : Window
    {
        public TrnStockOutDetailView(int id)
        {
            InitializeComponent();
            DataContext = new TrnStockOutDetailViewModel(id);
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Keyboard.Focus(txtOTDate);
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void txtParticulars_GotFocus(object sender, RoutedEventArgs e)
        {
            txtParticulars.SelectAll();
        }
        private void btnAddItem_Click(object sender, RoutedEventArgs e)
        {
            dgStockOutItemList.SelectedItem = null;
        }

        private void btnEditItem_Click(object sender, RoutedEventArgs e)
        {
            dgStockOutItemList.SelectedItem = null;
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            dgStockOutItemList.SelectedItem = null;
        }

        private void txtManualOTNumber_GotFocus(object sender, RoutedEventArgs e)
        {
            txtManualOTNumber.SelectAll();
        }

        private void btnUnlock_Click(object sender, RoutedEventArgs e)
        {
            dgStockOutItemList.SelectedItem = null;
        }

        private void btnLock_Click(object sender, RoutedEventArgs e)
        {
            dgStockOutItemList.SelectedItem = null;
        }
    }
}
