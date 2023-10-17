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
using WPF.VetApp.ViewModels;

namespace WPF.VetApp.Views
{
    /// <summary>
    /// Interaction logic for SysSystemTablesView.xaml
    /// </summary>
    public partial class SysSystemTablesView : UserControl
    {
        public SysSystemTablesView()
        {
            InitializeComponent();
            DataContext = new SysSystemTablesViewModel();
            //SetActiveUserControl(accountView);
            //SetBackGroundColor(accountView);
        }
        public void SetActiveUserControl(UserControl control)
        {
            //accountView.Visibility = Visibility.Collapsed;
            //accountTypeView.Visibility = Visibility.Collapsed;
            //accountCashFlowView.Visibility = Visibility.Collapsed;
            //accountCategoryView.Visibility = Visibility.Collapsed;

            control.Visibility = Visibility.Visible;
        }
        public void SetBackGroundColor(UserControl control)
        {
            if(control.Name == "accountView")
            {
                if (control.Visibility == Visibility.Visible)
                {
                    BrushConverter bc = new BrushConverter();
                    //btnAccount.Background = (Brush)bc.ConvertFrom("#FAA0A0");
                    //btnAccount.Height = 36;
                }
            }
            else
            {
                BrushConverter bc = new BrushConverter();
                //btnAccount.Background = (Brush)bc.ConvertFrom("#C41E3A");
                //btnAccount.Height = 40;
            }

            if (control.Name == "accountTypeView")
            {
                if (control.Visibility == Visibility.Visible)
                {
                    BrushConverter bc = new BrushConverter();
                    //btnAccountType.Background = (Brush)bc.ConvertFrom("#FAA0A0");
                    //btnAccountType.Height = 36;
                }
            }
            else
            {
                BrushConverter bc = new BrushConverter();
                //btnAccountType.Background = (Brush)bc.ConvertFrom("#C41E3A");
                //btnAccountType.Height = 40;
            }

            if (control.Name == "accountCashFlowView")
            {
                if (control.Visibility == Visibility.Visible)
                {
                    BrushConverter bc = new BrushConverter();
                    //btnAccountCashFlow.Background = (Brush)bc.ConvertFrom("#FAA0A0");
                    //btnAccountCashFlow.Height = 36;
                }
            }
            else
            {
                BrushConverter bc = new BrushConverter();
                //btnAccountCashFlow.Background = (Brush)bc.ConvertFrom("#C41E3A");
                //btnAccountCashFlow.Height = 40;
            }

            if (control.Name == "accountCategoryView")
            {
                if (control.Visibility == Visibility.Visible)
                {
                    BrushConverter bc = new BrushConverter();
                    //btnAccountCategory.Background = (Brush)bc.ConvertFrom("#FAA0A0");
                    //btnAccountCategory.Height = 36;
                }
            }
            else
            {
                BrushConverter bc = new BrushConverter();
                //btnAccountCategory.Background = (Brush)bc.ConvertFrom("#C41E3A");
                //btnAccountCategory.Height = 40;
            }
        }

        private void btnAccount_Click(object sender, RoutedEventArgs e)
        {
            //SetActiveUserControl(accountView);
            //SetBackGroundColor(accountView);
        }

        private void btnAccountType_Click(object sender, RoutedEventArgs e)
        {
            //SetActiveUserControl(accountTypeView);
            //SetBackGroundColor(accountTypeView);
        }

        private void btnAccountCashFlow_Click(object sender, RoutedEventArgs e)
        {
            //SetActiveUserControl(accountCashFlowView);
            //SetBackGroundColor(accountCashFlowView);
        }

        private void btnAccountCategory_Click(object sender, RoutedEventArgs e)
        {
            //SetActiveUserControl(accountCategoryView);
            //SetBackGroundColor(accountCategoryView);
        }

        private void btnDiscount_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnArticleGroup_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnArticleType_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnPayType_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnUnit_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnTaxType_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnTerm_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
