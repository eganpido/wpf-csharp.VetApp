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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WPF.VetApp.Views
{
    /// <summary>
    /// Interaction logic for MstCustomerPetVetRecordDetailInformationView.xaml
    /// </summary>
    public partial class MstCustomerPetVetRecordDetailInformationView : UserControl
    {
        public MstCustomerPetVetRecordDetailInformationView()
        {
            InitializeComponent();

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

        private void txtDoctorNotes_GotFocus(object sender, RoutedEventArgs e)
        {
            txtDoctorNotes.SelectAll();
        }

        private void txtDiagnosis_GotFocus(object sender, RoutedEventArgs e)
        {
            txtDiagnosis.SelectAll();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {

        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            Keyboard.Focus(txtWeight);
            txtWeight.SelectAll();
        }
    }
}
