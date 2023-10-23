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
    /// Interaction logic for MstCustomerPetVetRecordListView.xaml
    /// </summary>
    public partial class MstCustomerPetVetRecordListView : Window
    {
        public MstCustomerPetVetRecordListView(int customerId, int petId)
        {
            InitializeComponent();
            DataContext = new MstCustomerPetVetRecordViewModel(customerId, petId);
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            dgVeterinaryRecordList.SelectedItem = null;
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            dgVeterinaryRecordList.SelectedItem = null;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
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

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void txtSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            dgVeterinaryRecordList.SelectedItem = null;
        }

        private void btnPrint_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
