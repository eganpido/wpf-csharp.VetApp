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
using WPF.VetApp.Models;
using WPF.VetApp.ViewModels;

namespace WPF.VetApp.Views
{
    public partial class MstCustomerListView : UserControl
    {
        public MstCustomerListView()
        {
            InitializeComponent();
        }

        private void txtSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            dgPetList.SelectedItem = null;
            dgCustomerList.SelectedItem = null;
        }
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            dgPetList.SelectedItem = null;
            dgCustomerList.SelectedItem = null;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            dgPetList.SelectedItem = null;
            dgCustomerList.SelectedItem = null;
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            dgCustomerList.SelectedItem = null;
            dgPetList.SelectedItem = null;
        }

        private void btnEditPet_Click(object sender, RoutedEventArgs e)
        {
            dgPetList.SelectedItem = null;
        }

        private void btnDeletePet_Click(object sender, RoutedEventArgs e)
        {
            dgPetList.SelectedItem = null;
        }

        private void btnAddPet_Click(object sender, RoutedEventArgs e)
        {
            dgPetList.SelectedItem = null;
        }

        private void btnAddVetRecord_Click(object sender, RoutedEventArgs e)
        {
            dgPetList.SelectedItem = null;
        }

        private void dgCustomerList_GotFocus(object sender, RoutedEventArgs e)
        {
            dgPetList.SelectedItem = null;
        }
    }
}
