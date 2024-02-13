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
    /// Interaction logic for TrnVetRecordPrescriptionListView.xaml
    /// </summary>
    public partial class TrnVetRecordPrescriptionListView : UserControl
    {
        public TrnVetRecordPrescriptionListView()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            dgPrescriptionList.SelectedItem = null;
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            dgPrescriptionList.SelectedItem = null;
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            dgPrescriptionList.SelectedItem = null;
        }

        private void btnSelect_Click(object sender, RoutedEventArgs e)
        {
            dgPrescriptionList.SelectedItem = null;
        }

        private void btnPreview_Click(object sender, RoutedEventArgs e)
        {
            dgPrescriptionList.SelectedItem = null;
        }
    }
}
