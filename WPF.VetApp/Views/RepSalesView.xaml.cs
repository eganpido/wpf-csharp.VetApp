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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WPF.VetApp.Views
{
    /// <summary>
    /// Interaction logic for RepSalesView.xaml
    /// </summary>
    public partial class RepSalesView : UserControl
    {
        public RepSalesView()
        {
            InitializeComponent();
        }

        private void btnPreview_Click(object sender, RoutedEventArgs e)
        {

        }

        private void listSalesReport_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ListBox lb = sender as ListBox;
            ListBoxItem lbi = lb.SelectedItem as ListBoxItem;

            
        }
    }
}
