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
using WPF.VetApp.ViewModels;

namespace WPF.VetApp.Views
{
    public partial class TrnVetRecordListView : UserControl
    {
        public TrnVetRecordListView()
        {
            InitializeComponent();
            DataContext = new TrnVetRecordViewModel();
        }

        private void txtSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            dgVeterinaryRecordList.SelectedItem = null;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            dgVeterinaryRecordList.SelectedItem = null;
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            dgVeterinaryRecordList.SelectedItem = null;
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            dgVeterinaryRecordList.SelectedItem = null;
        }
        private void txtStartDate_GotFocus(object sender, RoutedEventArgs e)
        {
            dgVeterinaryRecordList.SelectedItem = null;
        }

        private void txtEndDate_GotFocus(object sender, RoutedEventArgs e)
        {
            dgVeterinaryRecordList.SelectedItem = null;
        }

        private void btnPrint_Click(object sender, RoutedEventArgs e)
        {
            dgVeterinaryRecordList.SelectedItem = null;
        }
    }
}
