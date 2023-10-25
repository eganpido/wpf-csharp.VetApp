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
    /// Interaction logic for MstAccountCategoryDetailView.xaml
    /// </summary>
    public partial class MstAccountCategoryDetailView : Window
    {
        public MstAccountCategoryDetailView(int id)
        {
            InitializeComponent();
            DataContext = new MstAccountCategoryDetailViewModel(id);
            txtAccountCategoryCode.Focus();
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

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Keyboard.Focus(txtAccountCategoryCode);
        }

        private void txtAccountCategoryCode_GotFocus(object sender, RoutedEventArgs e)
        {
            txtAccountCategoryCode.SelectAll();
        }

        private void txtAccountCategory_GotFocus(object sender, RoutedEventArgs e)
        {
            txtAccountCategory.SelectAll();
        }
    }
}
