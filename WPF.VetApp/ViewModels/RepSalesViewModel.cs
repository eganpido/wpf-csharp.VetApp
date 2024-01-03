using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WPF.VetApp.DataAccess;
using WPF.VetApp.Models;
using WPF.VetApp.Reports;
using WPF.VetApp.Views;

namespace WPF.VetApp.ViewModels
{
    public class RepSalesViewModel : ViewModelBase
    {
        private string currentUser;
        private string currentBranch;
        private string startDate;
        private string endDate;
        private int customerId;
		private string reportName;
		private MstCustomerRepository customerRepository;
		private SysCurrentRepository sysCurrentRepository;
		private RepSalesView salesView;
		private ICommand previewCommand;

		public RepSalesViewModel(RepSalesView repSalesView)
		{
			salesView = repSalesView;
			customerRepository = new MstCustomerRepository();
			sysCurrentRepository = new SysCurrentRepository();
			YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
			GetCustomerList();
			SetCurrent();
		}
		public string CurrentUser
		{
			get
			{
				return currentUser;
			}
			set
			{
				currentUser = value;
				OnPropertyChanged("CurrentUser");
			}
		}
		public string CurrentBranch
		{
			get
			{
				return currentBranch;
			}
			set
			{
				currentBranch = value;
				OnPropertyChanged("CurrentBranch");
			}
		}
		public string StartDate
		{
			get
			{
				return startDate;
			}
			set
			{
				startDate = value;
				OnPropertyChanged("StartDate");
			}
		}
		public string EndDate
		{
			get
			{
				return endDate;
			}
			set
			{
				endDate = value;
				OnPropertyChanged("EndDate");
			}
		}
		public string ReportName
		{
			get
			{
				return reportName;
			}
			set
			{
				reportName = value;
				OnPropertyChanged("ReportName");
			}
		}
		public int CustomerId
		{
			get
			{
				return customerId;
			}
			set
			{
				customerId = value;
				OnPropertyChanged("CustomerId");
			}
		}
		public ICommand PreviewCommand
		{
			get
			{
				if (previewCommand == null)
					previewCommand = new RelayCommand(param => Preview(), null);

				return previewCommand;
			}
		}
		private ObservableCollection<MstArticleModel> customers;
		public ObservableCollection<MstArticleModel> Customers
		{
			get
			{
				return customers;
			}
			set
			{
				customers = value;
				OnPropertyChanged("Customers");
			}
		}
		public void Preview()
        {
			if (ReportName != null)
            {
				string reportValue = ReportName.Substring(36, ReportName.Length - 36).Trim();
				if (reportValue == "Bill per Customer Summary")
				{
					if (string.IsNullOrEmpty(salesView.cbArticle.Text))
					{
						MessageBox.Show("Please select customer!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
					}
					else
					{
						new RepBillingPerCustomerSummary(CustomerId, StartDate, EndDate);
					}
				}
				else if (reportValue == "Bill per Customer Details")
				{
					if (string.IsNullOrEmpty(salesView.cbArticle.Text))
					{
						MessageBox.Show("Please select customer!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
					}
					else
					{
						new RepBillingPerCustomerDetails(CustomerId, StartDate, EndDate);
					}
				}
				else if (reportValue == "Customer Information with Pet Details")
				{
					if (string.IsNullOrEmpty(salesView.cbArticle.Text))
					{
						MessageBox.Show("Please select customer!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
					}
					else
					{
						new RepSalesCustomerWithPetDetails(CustomerId);
					}
				}
				else if (reportValue == "Billing Items per Category")
				{
					if (string.IsNullOrEmpty(salesView.cbArticle.Text))
					{
						MessageBox.Show("Please select customer!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
					}
					else
					{
						new RepBillingItemsPerCategory(StartDate, EndDate);
					}
				}
                else
                {
					MessageBox.Show("Please select a report!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
				}
			}
            else
            {
				MessageBox.Show("Please select a report!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		public void GetCustomerList()
		{
			Customers = new ObservableCollection<MstArticleModel>();
            Customers.Add(new MstArticleModel()
			{
				Id = 0,
				Article = "All"
            });
			customerRepository.GetAllLocked().ForEach(data => Customers.Add(new MstArticleModel()
			{
				Id = data.Id,
				Article = data.Article
			}));
		}
		public void SetCurrent()
		{
			StartDate = DateTime.Now.ToShortDateString();
			EndDate = DateTime.Now.ToShortDateString();
			CurrentUser = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
			CurrentBranch = sysCurrentRepository.GetCurrentSettings().CurrentBranchName;
		}
	}
}
