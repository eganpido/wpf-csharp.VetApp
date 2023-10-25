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
    /// Interaction logic for MstAccountTypeDetailView.xaml
    /// </summary>
    public partial class MstAccountTypeDetailView : Window
    {
        public MstAccountTypeDetailView(int id)
        {
            InitializeComponent();
            DataContext = new MstAccountTypeDetailViewModel(id);
            txtAccountTypeCode.Focus();
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void txtAccountTypeCode_GotFocus(object sender, RoutedEventArgs e)
        {
            txtAccountTypeCode.SelectAll();
        }

        private void txtAccountType_GotFocus(object sender, RoutedEventArgs e)
        {
            txtAccountType.SelectAll();
        }

        private void txtSubCategoryDescription_GotFocus(object sender, RoutedEventArgs e)
        {
            txtSubCategoryDescription.SelectAll();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Keyboard.Focus(txtAccountTypeCode);
        }
    }
}
