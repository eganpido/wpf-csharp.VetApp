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
    /// Interaction logic for MstItemDetailView.xaml
    /// </summary>
    public partial class MstItemDetailView : Window
    {
        public MstItemDetailView(int id)
        {
            InitializeComponent();
            DataContext = new MstItemDetailViewModel(id, this);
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

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Keyboard.Focus(txtManualArticleCode);
            txtManualArticleCode.SelectAll();
        }

        private void txtName_GotFocus(object sender, RoutedEventArgs e)
        {
            txtName.SelectAll();
        }

        private void txtCost_GotFocus(object sender, RoutedEventArgs e)
        {
            txtCost.SelectAll();
        }

        private void txtPrice_GotFocus(object sender, RoutedEventArgs e)
        {
            txtPrice.SelectAll();
        }

        private void txtParticulars_GotFocus(object sender, RoutedEventArgs e)
        {
            txtParticulars.SelectAll();
        }
        private void txtManualArticleCode_GotFocus(object sender, RoutedEventArgs e)
        {
            txtManualArticleCode.SelectAll();
        }

        private void btnUnlock_Click(object sender, RoutedEventArgs e)
        {
            txtManualArticleCode.Focusable = true;
            Keyboard.Focus(txtManualArticleCode);
        }
    }
}
