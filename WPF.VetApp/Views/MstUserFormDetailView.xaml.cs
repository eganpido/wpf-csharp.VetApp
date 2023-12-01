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
    /// Interaction logic for MstUserFormDetailView.xaml
    /// </summary>
    public partial class MstUserFormDetailView : Window
    {
        public MstUserFormDetailView(int id, int userId)
        {
            InitializeComponent();
            DataContext = new MstUserFormDetailViewModel(id, userId, this);
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            dgUserFunctionList.SelectedItem = null;
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            dgUserFunctionList.SelectedItem = null;
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Keyboard.Focus(cbForm);
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            dgUserFunctionList.SelectedItem = null;
        }
    }
}
