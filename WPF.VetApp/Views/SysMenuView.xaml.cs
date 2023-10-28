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
    public partial class SysMenuView : Window
    {
        public static DataGrid dataGridCustomerList;
        public SysMenuView()
        {
            InitializeComponent();
            DataContext = new SysMenuViewModel();
            SetActiveUserControl(homeView);
        }
        public void SetActiveUserControl(UserControl control)
        {
            homeView.Visibility = Visibility.Collapsed;
            customerView.Visibility = Visibility.Collapsed;
            itemView.Visibility = Visibility.Collapsed;
            systemTablesView.Visibility = Visibility.Collapsed;
            vetRecordView.Visibility = Visibility.Collapsed;
            stockInView.Visibility = Visibility.Collapsed;
            stockOutView.Visibility = Visibility.Collapsed;
            disbursementView.Visibility = Visibility.Collapsed;
            companyView.Visibility = Visibility.Collapsed;

            control.Visibility = Visibility.Visible;
        }
        private void menuItemQuit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void menuItemLogout_Click(object sender, RoutedEventArgs e)
        {
            SysLoginView loginView = new SysLoginView();
            loginView.Show();
            Close();
        }

        private void menuItemCustomer_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(customerView);
        }

        private void homeItemMenu_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(homeView);
            homeView.displayDays();
        }

        private void menuItemItem_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(itemView);
        }

        private void menuItemSystemTables_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(systemTablesView);
        }
        private void menuItemVetRecord_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(vetRecordView);
        }
        private void menuItemStockIn_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(stockInView);
        }

        private void menuItemStockOut_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(stockOutView);
        }

        private void menuItemCompany_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(companyView);
        }

        private void menuItemCashInOut_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(disbursementView);
        }
    }
}
