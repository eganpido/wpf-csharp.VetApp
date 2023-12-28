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
using WPF.VetApp.Business;
using WPF.VetApp.DataAccess;
using WPF.VetApp.ViewModels;

namespace WPF.VetApp.Views
{
    public partial class SysMenuView : Window
    {
        public int formId;
        public bool proceed;
        public UserRights userRights;
        public SysCurrentRepository currentRepository;
        public static DataGrid dataGridCustomerList;
        public SysMenuView()
        {
            userRights = new UserRights();
            currentRepository = new SysCurrentRepository();
            InitializeComponent();
            DataContext = new SysMenuViewModel();
            SetActiveUserControl(homeView);
        }
        public void SetActiveUserControl(UserControl control)
        {
            homeView.Visibility = Visibility.Collapsed;
            customerView.Visibility = Visibility.Collapsed;
            itemView.Visibility = Visibility.Collapsed;
            userView.Visibility = Visibility.Collapsed;
            systemTablesView.Visibility = Visibility.Collapsed;
            vetRecordView.Visibility = Visibility.Collapsed;
            stockInView.Visibility = Visibility.Collapsed;
            stockOutView.Visibility = Visibility.Collapsed;
            disbursementView.Visibility = Visibility.Collapsed;
            companyView.Visibility = Visibility.Collapsed;
            salesReportView.Visibility = Visibility.Collapsed;
            inventoryReportView.Visibility = Visibility.Collapsed;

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
            formId = userRights.GetFormId("MstCustomerListView");
            proceed = userRights.CanView(currentRepository.GetCurrentSettings().CurrentUserId, formId);
            if (proceed)
            {
                SetActiveUserControl(customerView);
                customerView.dgCustomerList.SelectedItem = null;
                customerView.DataContext = new MstCustomerViewModel(customerView);
            }
            else
            {
                MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void homeItemMenu_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(homeView);
            homeView.displayDays();
        }

        private void menuItemItem_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(itemView);
            itemView.dgItemList.SelectedItem = null;
            itemView.DataContext = new MstItemViewModel();
        }

        private void menuItemSystemTables_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(systemTablesView);
            systemTablesView.DataContext = new SysSystemTablesViewModel();
        }
        private void menuItemVetRecord_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(vetRecordView);
            vetRecordView.dgVeterinaryRecordList.SelectedItem = null;
            vetRecordView.DataContext = new TrnVetRecordViewModel();
        }
        private void menuItemStockIn_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(stockInView);
            stockInView.dgStockInList.SelectedItem = null;
            stockInView.DataContext = new TrnStockInViewModel();
        }

        private void menuItemStockOut_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(stockOutView);
            stockOutView.dgStockOutList.SelectedItem = null;
            stockOutView.DataContext = new TrnStockOutViewModel();
        }

        private void menuItemCompany_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(companyView);
            companyView.dgCompanyList.SelectedItem = null;
            companyView.DataContext = new MstCompanyViewModel();
        }

        private void menuItemCashInOut_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(disbursementView);
            disbursementView.dgDisbursementList.SelectedItem = null;
            disbursementView.DataContext = new TrnDisbursementViewModel();
        }

        private void menuItemSalesReport_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(salesReportView);
            salesReportView.DataContext = new RepSalesViewModel(salesReportView);
        }

        private void menuItemInventoryReport_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(inventoryReportView);
            inventoryReportView.DataContext = new RepInventoryViewModel(inventoryReportView);
        }

        private void menuItemUser_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(userView);
            userView.dgUserList.SelectedItem = null;
            userView.DataContext = new MstUserViewModel();
        }
    }
}
