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
    /// Interaction logic for SysSystemTablesView.xaml
    /// </summary>
    public partial class SysSystemTablesView : UserControl
    {
        public SysSystemTablesView()
        {
            InitializeComponent();
            SetActiveUserControl(accountView);
            SetBackGroundColor(accountView);
        }
        public void SetActiveUserControl(UserControl control)
        {
            accountView.Visibility = Visibility.Collapsed;
            accountTypeView.Visibility = Visibility.Collapsed;

            control.Visibility = Visibility.Visible;
        }
        public void SetBackGroundColor(UserControl control)
        {
            if(control.Name == "accountView")
            {
                if (control.Visibility == Visibility.Visible)
                {
                    BrushConverter bc = new BrushConverter();
                    btnAccount.Background = (Brush)bc.ConvertFrom("#DC143C");
                }
            }
            else
            {
                BrushConverter bc = new BrushConverter();
                btnAccount.Background = (Brush)bc.ConvertFrom("#C41E3A");
            }

            if (control.Name == "accountTypeView")
            {
                if (control.Visibility == Visibility.Visible)
                {
                    BrushConverter bc = new BrushConverter();
                    btnAccountType.Background = (Brush)bc.ConvertFrom("#DC143C");
                }
            }
            else
            {
                BrushConverter bc = new BrushConverter();
                btnAccountType.Background = (Brush)bc.ConvertFrom("#C41E3A");
            }
        }

        private void btnAccount_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(accountView);
            SetBackGroundColor(accountView);
        }

        private void btnAccountType_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(accountTypeView);
            SetBackGroundColor(accountTypeView);
        }
    }
}
