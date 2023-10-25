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
    /// Interaction logic for MstAccountCashFlowDetailView.xaml
    /// </summary>
    public partial class MstAccountCashFlowDetailView : Window
    {
        public MstAccountCashFlowDetailView(int id)
        {
            InitializeComponent();
            DataContext = new MstAccountCashFlowDetailViewModel(id);
            txtAccountCashFlowCode.Focus();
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
            Keyboard.Focus(txtAccountCashFlowCode);
        }

        private void txtAccountCashFlowCode_GotFocus(object sender, RoutedEventArgs e)
        {
            txtAccountCashFlowCode.SelectAll();
        }

        private void txtAccountCashFlow_GotFocus(object sender, RoutedEventArgs e)
        {
            txtAccountCashFlow.SelectAll();
        }
    }
}
