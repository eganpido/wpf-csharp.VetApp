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
    /// <summary>
    /// Interaction logic for TrnDisbursementListView.xaml
    /// </summary>
    public partial class TrnDisbursementListView : UserControl
    {
        public TrnDisbursementListView()
        {
            InitializeComponent();
            DataContext = new TrnDisbursementViewModel();
        }

        private void txtStartDate_GotFocus(object sender, RoutedEventArgs e)
        {
            dgDisbursementList.SelectedItem = null;
        }

        private void txtEndDate_GotFocus(object sender, RoutedEventArgs e)
        {
            dgDisbursementList.SelectedItem = null;
        }

        private void txtSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            dgDisbursementList.SelectedItem = null;
        }

        private void btnPrint_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            dgDisbursementList.SelectedItem = null;
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            dgDisbursementList.SelectedItem = null;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            dgDisbursementList.SelectedItem = null;
        }
    }
}
