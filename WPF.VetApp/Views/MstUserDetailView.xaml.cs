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
    /// Interaction logic for MstUserDetailView.xaml
    /// </summary>
    public partial class MstUserDetailView : Window
    {
        public MstUserDetailView(int id)
        {
            InitializeComponent();
            DataContext = new MstUserDetailViewModel(id);
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Keyboard.Focus(txtUsername);
            txtUsername.SelectAll();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void txtUsername_GotFocus(object sender, RoutedEventArgs e)
        {
            txtUsername.SelectAll();
        }

        private void txtFullName_GotFocus(object sender, RoutedEventArgs e)
        {
            txtFullName.SelectAll();
        }

        private void txtSearch_GotFocus(object sender, RoutedEventArgs e)
        {
            dgUserFormList.SelectedItem = null;
            dgUserFunctionList.SelectedItem = null;
        }

        private void dgUserFormList_GotFocus(object sender, RoutedEventArgs e)
        {
            dgUserFunctionList.SelectedItem = null;
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            dgUserFormList.SelectedItem = null;
            dgUserFunctionList.SelectedItem = null;
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            dgUserFormList.SelectedItem = null;
            dgUserFunctionList.SelectedItem = null;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            dgUserFormList.SelectedItem = null;
            dgUserFunctionList.SelectedItem = null;
        }

        private void btnUnlock_Click(object sender, RoutedEventArgs e)
        {
            dgUserFormList.SelectedItem = null;
            dgUserFunctionList.SelectedItem = null;
        }

        private void btnLock_Click(object sender, RoutedEventArgs e)
        {
            dgUserFormList.SelectedItem = null;
            dgUserFunctionList.SelectedItem = null;
        }
    }
}
