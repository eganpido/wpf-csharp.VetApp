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
    /// Interaction logic for MstDoctorDetailView.xaml
    /// </summary>
    public partial class MstDoctorDetailView : Window
    {
        public MstDoctorDetailView(int id)
        {
            InitializeComponent();
            DataContext = new MstDoctorDetailViewModel(id);
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Keyboard.Focus(txtDoctorName);
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void txtDoctorName_GotFocus(object sender, RoutedEventArgs e)
        {
            txtDoctorName.SelectAll();
        }

        private void txtContactNumber_GotFocus(object sender, RoutedEventArgs e)
        {
            txtContactNumber.SelectAll();
        }

        private void txtAddress_GotFocus(object sender, RoutedEventArgs e)
        {
            txtAddress.SelectAll();
        }
    }
}
