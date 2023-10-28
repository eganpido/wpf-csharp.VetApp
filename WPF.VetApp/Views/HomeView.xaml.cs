using System;
using System.Collections.Generic;
using System.Globalization;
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
using WPF.VetApp.Controls;

namespace WPF.VetApp.Views
{
    /// <summary>
    /// Interaction logic for HomeView.xaml
    /// </summary>
    public partial class HomeView : UserControl
    {
        public int month;
        public int year;
        public HomeView()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            displayDays();
        }
        public void displayDays()
        {
            wrapDaysContainer.Children.Clear();

            DateTime now = DateTime.Now;

            month = now.Month;
            year = now.Year;

            string monthName = DateTimeFormatInfo.CurrentInfo.GetMonthName(month);
            txtMonth.Text = monthName;
            txtYear.Text = year.ToString();

            DateTime startDayOfTheMonth = new DateTime(year, month, 1);

            int days = DateTime.DaysInMonth(year, month);

            int dayOfTheWeek = Convert.ToInt32(startDayOfTheMonth.DayOfWeek.ToString("d"));

            for (int i = 0; i < dayOfTheWeek; i++)
            {
                BlankDaysControl blankDays = new BlankDaysControl();
                wrapDaysContainer.Children.Add(blankDays);
            }

            for (int i = 1; i <= days; i++)
            {
                DaysControl daysControl = new DaysControl(month, i, year, this);
                daysControl.days(i);
                wrapDaysContainer.Children.Add(daysControl);
            }
        }

        private void btnPrevious_Click(object sender, RoutedEventArgs e)
        {
            wrapDaysContainer.Children.Clear();

            month--;

            if (month == 0)
            {
                month = 12;
                year--;
            }

            string monthName = DateTimeFormatInfo.CurrentInfo.GetMonthName(month);
            txtMonth.Text = monthName;
            txtYear.Text = year.ToString();

            DateTime startDayOfTheMonth = new DateTime(year, month, 1);

            int days = DateTime.DaysInMonth(year, month);

            int dayOfTheWeek = Convert.ToInt32(startDayOfTheMonth.DayOfWeek.ToString("d"));

            for (int i = 0; i < dayOfTheWeek; i++)
            {
                BlankDaysControl blankDays = new BlankDaysControl();
                wrapDaysContainer.Children.Add(blankDays);
            }

            for (int i = 1; i <= days; i++)
            {
                DaysControl daysControl = new DaysControl(month, i, year, this);
                daysControl.days(i);
                wrapDaysContainer.Children.Add(daysControl);
            }
        }

        private void btnNext_Click(object sender, RoutedEventArgs e)
        {
            wrapDaysContainer.Children.Clear();

            month++;

            if(month == 13)
            {
                month = 1;
                year++;
            }

            string monthName = DateTimeFormatInfo.CurrentInfo.GetMonthName(month);
            txtMonth.Text = monthName;
            txtYear.Text = year.ToString();

            DateTime startDayOfTheMonth = new DateTime(year, month, 1);

            int days = DateTime.DaysInMonth(year, month);

            int dayOfTheWeek = Convert.ToInt32(startDayOfTheMonth.DayOfWeek.ToString("d"));

            for (int i = 0; i < dayOfTheWeek; i++)
            {
                BlankDaysControl blankDays = new BlankDaysControl();
                wrapDaysContainer.Children.Add(blankDays);
            }

            for (int i = 1; i <= days; i++)
            {
                DaysControl daysControl = new DaysControl(month, i, year, this);
                daysControl.days(i);
                wrapDaysContainer.Children.Add(daysControl);
            }
        }

        private void btnNotify_Click(object sender, RoutedEventArgs e)
        {

        }

        private void txtSearch_GotFocus(object sender, RoutedEventArgs e)
        {

        }
    }
}
