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
            SetActiveUserControl(articleTypeListView);
            SetBackGroundColor(articleTypeListView);
        }
        public void SetActiveUserControl(UserControl control)
        {
            articleTypeListView.Visibility = Visibility.Collapsed;
            articleGroupListView.Visibility = Visibility.Collapsed;
            categoryListView.Visibility = Visibility.Collapsed;
            payTypeListView.Visibility = Visibility.Collapsed;
            unitListView.Visibility = Visibility.Collapsed;
            taxTypeListView.Visibility = Visibility.Collapsed;
            termListView.Visibility = Visibility.Collapsed;
            doctorListView.Visibility = Visibility.Collapsed;

            control.Visibility = Visibility.Visible;
        }
        public void SetBackGroundColor(UserControl control)
        {
            if(control.Name == "articleTypeListView")
            {
                if (control.Visibility == Visibility.Visible)
                {
                    BrushConverter bc = new BrushConverter();
                    btnArticleType.Background = (Brush)bc.ConvertFrom("#049CE4");
                    btnArticleType.Height = 36;
                }
            }
            else
            {
                BrushConverter bc = new BrushConverter();
                btnArticleType.Background = (Brush)bc.ConvertFrom("#17709a");
                btnArticleType.Height = 40;
            }

            if (control.Name == "articleGroupListView")
            {
                if (control.Visibility == Visibility.Visible)
                {
                    BrushConverter bc = new BrushConverter();
                    btnArticleGroup.Background = (Brush)bc.ConvertFrom("#049CE4");
                    btnArticleGroup.Height = 36;
                }
            }
            else
            {
                BrushConverter bc = new BrushConverter();
                btnArticleGroup.Background = (Brush)bc.ConvertFrom("#17709a");
                btnArticleGroup.Height = 40;
            }

            if (control.Name == "categoryListView")
            {
                if (control.Visibility == Visibility.Visible)
                {
                    BrushConverter bc = new BrushConverter();
                    btnCategory.Background = (Brush)bc.ConvertFrom("#049CE4");
                    btnCategory.Height = 36;
                }
            }
            else
            {
                BrushConverter bc = new BrushConverter();
                btnCategory.Background = (Brush)bc.ConvertFrom("#17709a");
                btnCategory.Height = 40;
            }

            if (control.Name == "payTypeListView")
            {
                if (control.Visibility == Visibility.Visible)
                {
                    BrushConverter bc = new BrushConverter();
                    btnPayType.Background = (Brush)bc.ConvertFrom("#049CE4");
                    btnPayType.Height = 36;
                }
            }
            else
            {
                BrushConverter bc = new BrushConverter();
                btnPayType.Background = (Brush)bc.ConvertFrom("#17709a");
                btnPayType.Height = 40;
            }

            if (control.Name == "unitListView")
            {
                if (control.Visibility == Visibility.Visible)
                {
                    BrushConverter bc = new BrushConverter();
                    btnUnit.Background = (Brush)bc.ConvertFrom("#049CE4");
                    btnUnit.Height = 36;
                }
            }
            else
            {
                BrushConverter bc = new BrushConverter();
                btnUnit.Background = (Brush)bc.ConvertFrom("#17709a");
                btnUnit.Height = 40;
            }

            if (control.Name == "taxTypeListView")
            {
                if (control.Visibility == Visibility.Visible)
                {
                    BrushConverter bc = new BrushConverter();
                    btnTaxType.Background = (Brush)bc.ConvertFrom("#049CE4");
                    btnTaxType.Height = 36;
                }
            }
            else
            {
                BrushConverter bc = new BrushConverter();
                btnTaxType.Background = (Brush)bc.ConvertFrom("#17709a");
                btnTaxType.Height = 40;
            }

            if (control.Name == "termListView")
            {
                if (control.Visibility == Visibility.Visible)
                {
                    BrushConverter bc = new BrushConverter();
                    btnTerm.Background = (Brush)bc.ConvertFrom("#049CE4");
                    btnTerm.Height = 36;
                }
            }
            else
            {
                BrushConverter bc = new BrushConverter();
                btnTerm.Background = (Brush)bc.ConvertFrom("#17709a");
                btnTerm.Height = 40;
            }

            if (control.Name == "doctorListView")
            {
                if (control.Visibility == Visibility.Visible)
                {
                    BrushConverter bc = new BrushConverter();
                    btnDoctor.Background = (Brush)bc.ConvertFrom("#049CE4");
                    btnDoctor.Height = 36;
                }
            }
            else
            {
                BrushConverter bc = new BrushConverter();
                btnDoctor.Background = (Brush)bc.ConvertFrom("#17709a");
                btnDoctor.Height = 40;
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
            SetActiveUserControl(articleGroupListView);
            SetBackGroundColor(articleGroupListView);
        }

        private void btnArticleType_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(articleTypeListView);
            SetBackGroundColor(articleTypeListView);
        }

        private void btnPayType_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(payTypeListView);
            SetBackGroundColor(payTypeListView);
        }

        private void btnUnit_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(unitListView);
            SetBackGroundColor(unitListView);
        }

        private void btnTaxType_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(taxTypeListView);
            SetBackGroundColor(taxTypeListView);
        }

        private void btnTerm_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(termListView);
            SetBackGroundColor(termListView);
        }

        private void btnCategory_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(categoryListView);
            SetBackGroundColor(categoryListView);
        }

        private void btnDoctor_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(doctorListView);
            SetBackGroundColor(doctorListView);
        }
    }
}
