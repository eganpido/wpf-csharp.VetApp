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
using WPF.VetApp.Data;
using WPF.VetApp.DataAccess;
using WPF.VetApp.ViewModels;
using WPF.VetApp.Views;

namespace WPF.VetApp.Controls
{
    /// <summary>
    /// Interaction logic for DaysControl.xaml
    /// </summary>
    public partial class DaysControl : UserControl
    {
        public HomeView homeView;
        public int _month;
        public int _day;
        public int _year;
        public DaysControl(int month, int day, int year, HomeView _homeView)
        {
            homeView = _homeView;
            _month = month;
            _day = day;
            _year = year;
            InitializeComponent();
            setBorderColor(month, day, year);
        }
        public void days(int numDay)
        {
            txtDays.Text = numDay + "";
        }
        public void setBorderColor(int month, int day, int year)
        {
            string strDate = month + "/" + day + "/" + year;
            DateTime dateValue = Convert.ToDateTime(strDate);

            using(var db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString()))
            {
                var activity = from d in db.TrnVetRecordServices
                               where d.ScheduleDate == dateValue
                               select d;
                if (activity.Any())
                {
                    Brush brush = (Brush)new BrushConverter().ConvertFrom("#046767");
                    borderDays.BorderBrush = brush;
                    borderDays.BorderThickness = new Thickness(1);
                    borderDays.CornerRadius = new CornerRadius(3);

                    imgPaw.Visibility = Visibility.Visible;
                }
            }
        }
        private void UserControl_MouseDown(object sender, MouseButtonEventArgs e)
        {
            string strDate = _month + "/" + _day + "/" + _year;
            DateTime dateValue = Convert.ToDateTime(strDate);
            homeView.txtSchedule.Text = dateValue.ToLongDateString();
            homeView.dgScheduleList.SelectedItem = null;
            homeView.DataContext = new HomeViewModel(dateValue);
        }
    }
}
