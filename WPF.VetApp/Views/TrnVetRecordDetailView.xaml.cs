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
    /// Interaction logic for TrnVetRecordDetailView.xaml
    /// </summary>
    public partial class TrnVetRecordDetailView : Window
    {
        public TrnVetRecordDetailView(int id)
        {
            InitializeComponent();
            DataContext = new TrnVetRecordDetailViewModel(id);
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Keyboard.Focus(txtVetRecordDate);
        }

        private void txtDoctorNotes_GotFocus(object sender, RoutedEventArgs e)
        {
            txtDoctorNotes.SelectAll();
        }

        private void txtWeight_GotFocus(object sender, RoutedEventArgs e)
        {
            txtWeight.SelectAll();
        }

        private void txtTemperature_GotFocus(object sender, RoutedEventArgs e)
        {
           txtTemperature.SelectAll();
        }

        private void txtNote_GotFocus(object sender, RoutedEventArgs e)
        {
            txtNote.SelectAll();
        }

        private void txtDiagnosis_GotFocus(object sender, RoutedEventArgs e)
        {
            txtDiagnosis.SelectAll();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
