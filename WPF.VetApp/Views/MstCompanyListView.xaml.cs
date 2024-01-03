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
    /// Interaction logic for MstCompanyListView.xaml
    /// </summary>
    public partial class MstCompanyListView : UserControl
    {
        public MstCompanyListView()
        {
            InitializeComponent();
        }

        private void txtSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            dgBranchList.SelectedItem = null;
            dgCompanyList.SelectedItem = null;
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            dgBranchList.SelectedItem = null;
            dgCompanyList.SelectedItem = null;
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            dgBranchList.SelectedItem = null;
            dgCompanyList.SelectedItem = null;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            dgBranchList.SelectedItem = null;
            dgCompanyList.SelectedItem = null;
        }

        private void txtSearchBranch_GotFocus(object sender, RoutedEventArgs e)
        {
            dgBranchList.SelectedItem = null;
        }

        private void btnEditBranch_Click(object sender, RoutedEventArgs e)
        {
            dgBranchList.SelectedItem = null;
        }

        private void btnDeleteBranch_Click(object sender, RoutedEventArgs e)
        {
            dgBranchList.SelectedItem = null;
        }

        private void btnAddBranch_Click(object sender, RoutedEventArgs e)
        {
            dgBranchList.SelectedItem = null;
        }

    }
}
