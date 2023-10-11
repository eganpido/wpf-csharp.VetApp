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
    /// Interaction logic for TrnVetRecordServiceDetailView.xaml
    /// </summary>
    public partial class TrnVetRecordServiceDetailView : Window
    {
        public TrnVetRecordServiceDetailView(int id, int vrId)
        {
            InitializeComponent();
            DataContext = new TrnVetRecordServiceDetailViewModel(id, vrId, this);
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Keyboard.Focus(txtServiceDate);
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void txtActivity_GotFocus(object sender, RoutedEventArgs e)
        {
            txtActivity.SelectAll();
        }
    }
}
