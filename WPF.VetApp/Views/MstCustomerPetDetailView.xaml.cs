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
    /// Interaction logic for MstCustomerPetDetailView.xaml
    /// </summary>
    public partial class MstCustomerPetDetailView : Window
    {
        public MstCustomerPetDetailView(int id, int customerId)
        {
            InitializeComponent();
            DataContext = new MstCustomerPetDetailViewModel(id, customerId, this);
            txtPetName.Focus();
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

        private void txtSpecies_GotFocus(object sender, RoutedEventArgs e)
        {
            txtSpecies.SelectAll();
        }

        private void txtPetName_GotFocus(object sender, RoutedEventArgs e)
        {
            txtPetName.SelectAll();
        }

        private void txtBreed_GotFocus(object sender, RoutedEventArgs e)
        {
            txtBreed.SelectAll();
        }
    }
}
