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
            DataContext = new MstCustomerDetailViewModel(id);
            txtManualArticleCode.Focus();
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
    }
}
