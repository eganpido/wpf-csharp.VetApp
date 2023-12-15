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
    /// Interaction logic for MstCustomerPetVetRecordDetailView.xaml
    /// </summary>
    public partial class MstCustomerPetVetRecordDetailView : Window
    {
        public int _id;
        public int _customerId;
        public int _petId;
        public MstCustomerPetVetRecordDetailView(int id, int customerId, int petId)
        {
            _id = id;
            _customerId = customerId;
            _petId = petId;
            InitializeComponent();
            SetActiveUserControl(detailView);
            SetBackGroundColor(detailView);
            DataContext = new MstCustomerPetVetRecordDetailMainViewModel();
            detailView.DataContext = new MstCustomerPetVetRecordDetailViewModel(id, customerId, petId, this, detailView);
        }
        public void SetActiveUserControl(UserControl control)
        {
            detailView.Visibility = Visibility.Collapsed;
            prescriptionView.Visibility = Visibility.Collapsed;
            attachmentView.Visibility = Visibility.Collapsed;
            serviceView.Visibility = Visibility.Collapsed;
            chargeView.Visibility = Visibility.Collapsed;
            paymentView.Visibility = Visibility.Collapsed;
            returnView.Visibility = Visibility.Collapsed;

            control.Visibility = Visibility.Visible;
        }
        public void SetBackGroundColor(UserControl control)
        {
            if (control.Name == "detailView")
            {
                if (control.Visibility == Visibility.Visible)
                {
                    BrushConverter bc = new BrushConverter();
                    btnDetail.Background = (Brush)bc.ConvertFrom("#049CE4");
                    btnDetail.Height = 36;
                }
            }
            else
            {
                BrushConverter bc = new BrushConverter();
                btnDetail.Background = (Brush)bc.ConvertFrom("#17709a");
                btnDetail.Height = 40;
            }

            if (control.Name == "prescriptionView")
            {
                if (control.Visibility == Visibility.Visible)
                {
                    BrushConverter bc = new BrushConverter();
                    btnPrescription.Background = (Brush)bc.ConvertFrom("#049CE4");
                    btnPrescription.Height = 36;
                }
            }
            else
            {
                BrushConverter bc = new BrushConverter();
                btnPrescription.Background = (Brush)bc.ConvertFrom("#17709a");
                btnPrescription.Height = 40;
            }

            if (control.Name == "attachmentView")
            {
                if (control.Visibility == Visibility.Visible)
                {
                    BrushConverter bc = new BrushConverter();
                    btnAttachments.Background = (Brush)bc.ConvertFrom("#049CE4");
                    btnAttachments.Height = 36;
                }
            }
            else
            {
                BrushConverter bc = new BrushConverter();
                btnAttachments.Background = (Brush)bc.ConvertFrom("#17709a");
                btnAttachments.Height = 40;
            }

            if (control.Name == "serviceView")
            {
                if (control.Visibility == Visibility.Visible)
                {
                    BrushConverter bc = new BrushConverter();
                    btnServices.Background = (Brush)bc.ConvertFrom("#049CE4");
                    btnServices.Height = 36;
                }
            }
            else
            {
                BrushConverter bc = new BrushConverter();
                btnServices.Background = (Brush)bc.ConvertFrom("#17709a");
                btnServices.Height = 40;
            }

            if (control.Name == "chargeView")
            {
                if (control.Visibility == Visibility.Visible)
                {
                    BrushConverter bc = new BrushConverter();
                    btnCharges.Background = (Brush)bc.ConvertFrom("#049CE4");
                    btnCharges.Height = 36;
                }
            }
            else
            {
                BrushConverter bc = new BrushConverter();
                btnCharges.Background = (Brush)bc.ConvertFrom("#17709a");
                btnCharges.Height = 40;
            }

            if (control.Name == "paymentView")
            {
                if (control.Visibility == Visibility.Visible)
                {
                    BrushConverter bc = new BrushConverter();
                    btnPayments.Background = (Brush)bc.ConvertFrom("#049CE4");
                    btnPayments.Height = 36;
                }
            }
            else
            {
                BrushConverter bc = new BrushConverter();
                btnPayments.Background = (Brush)bc.ConvertFrom("#17709a");
                btnPayments.Height = 40;
            }

            if (control.Name == "returnView")
            {
                if (control.Visibility == Visibility.Visible)
                {
                    BrushConverter bc = new BrushConverter();
                    btnReturns.Background = (Brush)bc.ConvertFrom("#049CE4");
                    btnReturns.Height = 36;
                }
            }
            else
            {
                BrushConverter bc = new BrushConverter();
                btnReturns.Background = (Brush)bc.ConvertFrom("#17709a");
                btnReturns.Height = 40;
            }
        }
        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }
        private void btnDetail_Click(object sender, RoutedEventArgs e)
        {
            SetActiveUserControl(detailView);
            SetBackGroundColor(detailView);
        }

        private void btnPrescription_Click(object sender, RoutedEventArgs e)
        {
            if (_id != 0)
            {
                SetActiveUserControl(prescriptionView);
                SetBackGroundColor(prescriptionView);
                prescriptionView.dgPrescriptionList.SelectedItem = null;
                prescriptionView.DataContext = new TrnVetRecordPrescriptionViewModel(_id);
            }
            else
            {
                MessageBox.Show("Please save the detail first!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnAttachment_Click(object sender, RoutedEventArgs e)
        {
            if (_id != 0)
            {
                SetActiveUserControl(attachmentView);
                SetBackGroundColor(attachmentView);
                attachmentView.DataContext = new TrnVetRecordAttachmentViewModel(_id);
            }
            else
            {
                MessageBox.Show("Please save the detail first!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCharges_Click(object sender, RoutedEventArgs e)
        {
            if (_id != 0)
            {
                SetActiveUserControl(chargeView);
                SetBackGroundColor(chargeView);
                chargeView.dgSalesInvoiceList.SelectedItem = null;
                chargeView.DataContext = new TrnSalesInvoiceViewModel(_id, _customerId);
            }
            else
            {
                MessageBox.Show("Please save the detail first!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnPayments_Click(object sender, RoutedEventArgs e)
        {
            if (_id != 0)
            {
                SetActiveUserControl(paymentView);
                SetBackGroundColor(paymentView);
                paymentView.dgCollectionList.SelectedItem = null;
                paymentView.DataContext = new TrnCollectionViewModel(_id, _customerId);
            }
            else
            {
                MessageBox.Show("Please save the detail first!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnServices_Click(object sender, RoutedEventArgs e)
        {
            if (_id != 0)
            {
                SetActiveUserControl(serviceView);
                SetBackGroundColor(serviceView);
                serviceView.dgServiceList.SelectedItem = null;
                serviceView.DataContext = new TrnVetRecordServiceViewModel(_id);
            }
            else
            {
                MessageBox.Show("Please save the detail first!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnReturns_Click(object sender, RoutedEventArgs e)
        {
            if(_id != 0)
            {
                SetActiveUserControl(returnView);
                SetBackGroundColor(returnView);
                returnView.dgReturnList.SelectedItem = null;
                returnView.DataContext = new TrnReturnViewModel(_id, _customerId);
            }
            else
            {
                MessageBox.Show("Please save the detail first!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
