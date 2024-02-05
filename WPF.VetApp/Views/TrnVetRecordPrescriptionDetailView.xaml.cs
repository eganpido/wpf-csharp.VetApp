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
    /// Interaction logic for TrnVetRecordPrescriptionDetailView.xaml
    /// </summary>
    public partial class TrnVetRecordPrescriptionDetailView : Window
    {
        public TrnVetRecordPrescriptionDetailView(int id, int vrId)
        {
            InitializeComponent();
            DataContext = new TrnVetRecordPrescriptionDetailViewModel(id, vrId, this);
        }
        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Keyboard.Focus(cbItem);
        }
        private void txtQuantity_GotFocus(object sender, RoutedEventArgs e)
        {
            txtQuantity.SelectAll();
        }
        private void txtPrice_GotFocus(object sender, RoutedEventArgs e)
        {
            txtPrice.SelectAll();
        }
        private void txtRemarks_GotFocus(object sender, RoutedEventArgs e)
        {
            txtRemarks.SelectAll();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void txtSortNumber_GotFocus(object sender, RoutedEventArgs e)
        {
            txtSortNumber.SelectAll();
        }
    }
}
