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
using WPF.VetApp.Models;
using WPF.VetApp.ViewModels;

namespace WPF.VetApp.Views
{
    public partial class MstCustomerDetailView : Window
    {
        public MstCustomerDetailView(int id)
        {
            InitializeComponent();
            DataContext = new MstCustomerDetailViewModel(id, this);
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void txtManualArticleCode_GotFocus(object sender, RoutedEventArgs e)
        {
            txtManualArticleCode.SelectAll();
        }

        private void txtName_GotFocus(object sender, RoutedEventArgs e)
        {
            txtName.SelectAll();
        }

        private void txtAddress_GotFocus(object sender, RoutedEventArgs e)
        {
            txtAddress.SelectAll();
        }

        private void txtContactNumber_GotFocus(object sender, RoutedEventArgs e)
        {
            txtContactNumber.SelectAll();
        }

        private void txtContactPerson_GotFocus(object sender, RoutedEventArgs e)
        {
            txtContactPerson.SelectAll();
        }

        private void txtTaxNumber_GotFocus(object sender, RoutedEventArgs e)
        {
            txtTaxNumber.SelectAll();
        }

        private void txtParticulars_GotFocus(object sender, RoutedEventArgs e)
        {
            txtParticulars.SelectAll();
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Keyboard.Focus(txtManualArticleCode);
            txtManualArticleCode.SelectAll();
        }

        private void btnUnlock_Click(object sender, RoutedEventArgs e)
        {
            Keyboard.Focus(txtManualArticleCode);
            txtManualArticleCode.SelectAll();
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
    }
}
