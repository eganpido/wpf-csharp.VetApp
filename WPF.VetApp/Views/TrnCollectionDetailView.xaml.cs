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
    /// Interaction logic for TrnCollectionDetailView.xaml
    /// </summary>
    public partial class TrnCollectionDetailView : Window
    {
        public TrnCollectionDetailView(int orId, int customerId, int vrId)
        {
            InitializeComponent();
            DataContext = new TrnCollectionDetailViewModel(orId, customerId, vrId);
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Keyboard.Focus(txtORDate);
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

        private void txtParticulars_GotFocus(object sender, RoutedEventArgs e)
        {
            txtParticulars.SelectAll();
        }

        private void btnEditLine_Click(object sender, RoutedEventArgs e)
        {
            dgCollectionLineList.SelectedItem = null;
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            dgCollectionLineList.SelectedItem = null;
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            dgCollectionLineList.SelectedItem = null;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            dgCollectionLineList.SelectedItem = null;
        }

        private void btnAddLine_Click(object sender, RoutedEventArgs e)
        {
            dgCollectionLineList.SelectedItem = null;
        }
    }
}
