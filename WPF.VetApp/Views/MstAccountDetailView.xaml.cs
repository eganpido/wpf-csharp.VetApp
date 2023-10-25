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
    /// Interaction logic for MstAccountDetailView.xaml
    /// </summary>
    public partial class MstAccountDetailView : Window
    {
        public MstAccountDetailView(int id)
        {
            InitializeComponent();
            DataContext = new MstAccountDetailViewModel(id);
            txtAccountCode.Focus();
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
            Keyboard.Focus(txtAccountCode);
        }

        private void txtAccountCode_GotFocus(object sender, RoutedEventArgs e)
        {
            txtAccountCode.SelectAll();
        }

        private void txtAccount_GotFocus(object sender, RoutedEventArgs e)
        {
            txtAccount.SelectAll();
        }
    }
}
