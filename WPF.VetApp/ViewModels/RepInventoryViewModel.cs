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
    public class RepInventoryViewModel : ViewModelBase
    {
        private string currentUser;
        private string currentBranch;
        private string startDate;
        private string endDate;
        private int branchId;
        private int itemId;
        private int itemGroupId;
		private string reportName;
		private Visibility branchFilterVisible;
		private Visibility itemFilterVisible;
		private Visibility itemGroupFilterVisible;
		private MstBranchRepository branchRepository;
		private MstItemRepository itemRepository;
		private MstArticleGroupRepository itemGroupRepository;
		private SysCurrentRepository sysCurrentRepository;
		private RepInventoryView inventoryView;
		private ICommand previewCommand;

		public RepInventoryViewModel(RepInventoryView repInventoryView)
		{
			inventoryView = repInventoryView;
			branchRepository = new MstBranchRepository();
			itemRepository = new MstItemRepository();
			itemGroupRepository = new MstArticleGroupRepository();
			sysCurrentRepository = new SysCurrentRepository();
			YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
			GetBranchList();
			SetCurrent();
			SetFilterVisibility();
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
				SetFilterVisibility();
			}
		}
		public int BranchId
		{
			get
			{
				return branchId;
			}
			set
			{
				branchId = value;
				OnPropertyChanged("BranchId");
			}
		}
		public int ItemId
		{
			get
			{
				return itemId;
			}
			set
			{
				itemId = value;
				OnPropertyChanged("ItemId");
			}
		}
		public int ItemGroupId
		{
			get
			{
				return itemGroupId;
			}
			set
			{
				itemGroupId = value;
				OnPropertyChanged("ItemGroupId");
			}
		}
		public Visibility BranchFilterVisible
		{
			get
			{
				return branchFilterVisible;
			}
			set
			{
				branchFilterVisible = value;
				OnPropertyChanged("BranchFilterVisible");
			}
		}
		public Visibility ItemFilterVisible
		{
			get
			{
				return itemFilterVisible;
			}
			set
			{
				itemFilterVisible = value;
				OnPropertyChanged("ItemFilterVisible");
			}
		}
		public Visibility ItemGroupFilterVisible
		{
			get
			{
				return itemGroupFilterVisible;
			}
			set
			{
				itemGroupFilterVisible = value;
				OnPropertyChanged("ItemGroupFilterVisible");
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
		private ObservableCollection<MstBranchModel> branches;
		public ObservableCollection<MstBranchModel> Branches
		{
			get
			{
				return branches;
			}
			set
			{
				branches = value;
				OnPropertyChanged("Branches");
			}
		}
		private ObservableCollection<MstArticleModel> itemCodes;
		public ObservableCollection<MstArticleModel> ItemCodes
		{
			get
			{
				return itemCodes;
			}
			set
			{
				itemCodes = value;
				OnPropertyChanged("ItemCodes");
			}
		}
		private ObservableCollection<MstArticleModel> items;
		public ObservableCollection<MstArticleModel> Items
		{
			get
			{
				return items;
			}
			set
			{
				items = value;
				OnPropertyChanged("Items");
			}
		}
		private ObservableCollection<MstArticleGroupModel> itemGroups;
		public ObservableCollection<MstArticleGroupModel> ItemGroups
		{
			get
			{
				return itemGroups;
			}
			set
			{
				itemGroups = value;
				OnPropertyChanged("ItemGroups");
			}
		}
		public void Preview()
        {
			if (ReportName != null)
            {
				string reportValue = ReportName.Substring(36, ReportName.Length - 36).Trim();
				if (reportValue == "Inventory Report (Cost)")
				{
					if (string.IsNullOrEmpty(inventoryView.cbBranch.Text)
						|| string.IsNullOrEmpty(inventoryView.cbBarcode.Text)
						|| string.IsNullOrEmpty(inventoryView.cbItem.Text))
					{
						MessageBox.Show("Cannot accept null filter!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
					}
					else
					{
						new RepInventoryReportCost(Convert.ToDateTime(StartDate).ToShortDateString(), Convert.ToDateTime(EndDate).ToShortDateString(), BranchId, ItemId);
					}
				}
				else if (reportValue == "Inventory Report (Price)")
				{
					if (string.IsNullOrEmpty(inventoryView.cbBranch.Text)
						|| string.IsNullOrEmpty(inventoryView.cbBarcode.Text)
						|| string.IsNullOrEmpty(inventoryView.cbItem.Text))
					{
						MessageBox.Show("Cannot accept null filter!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
					}
					else
					{
						new RepInventoryReportPrice(Convert.ToDateTime(StartDate).ToShortDateString(), Convert.ToDateTime(EndDate).ToShortDateString(), BranchId, ItemId);
					}
				}
				else if (reportValue == "Stock Card")
				{
					if (string.IsNullOrEmpty(inventoryView.cbBranch.Text)
						|| string.IsNullOrEmpty(inventoryView.cbBarcode.Text)
						|| string.IsNullOrEmpty(inventoryView.cbItem.Text))
					{
						MessageBox.Show("Cannot accept null filter!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
					}
					else
					{
						if(inventoryView.cbBarcode.Text == "All" || inventoryView.cbItem.Text == "All")
                        {
							MessageBox.Show("Please select item!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
						}
                        else
                        {
							new RepInventoryReportStockCard(Convert.ToDateTime(StartDate).ToShortDateString(), Convert.ToDateTime(EndDate).ToShortDateString(), BranchId, ItemId);
						}
					}
				}
				else if (reportValue == "Stock - In Detail Report")
				{
					if (string.IsNullOrEmpty(inventoryView.cbBranch.Text))
					{
						MessageBox.Show("Cannot accept null filter!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
					}
					else
					{
						new RepInventoryReportStockInDetailReport(StartDate, EndDate, branchId);
					}
				}
				else if (reportValue == "Stock - Out Detail Report")
				{
					if (string.IsNullOrEmpty(inventoryView.cbBranch.Text))
					{
						MessageBox.Show("Cannot accept null filter!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
					}
					else
					{
						new RepInventoryReportStockOutDetailReport(StartDate, EndDate, branchId);
					}
				}
				else if (reportValue == "Item List")
				{
					if (string.IsNullOrEmpty(inventoryView.cbItemGroup.Text))
					{
						MessageBox.Show("Cannot accept null filter!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
					}
					else
					{
						new RepInventoryReportItemList(ItemGroupId);
					}
				}
				else if (reportValue == "Inventory Physical Count")
				{;
					if (string.IsNullOrEmpty(inventoryView.cbBranch.Text)
						|| string.IsNullOrEmpty(inventoryView.cbBarcode.Text)
						|| string.IsNullOrEmpty(inventoryView.cbItem.Text))
					{
						MessageBox.Show("Cannot accept null filter!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
					}
					else
					{
						new RepInventoryReportPhysicalCount(Convert.ToDateTime(StartDate).ToShortDateString(), Convert.ToDateTime(EndDate).ToShortDateString(), BranchId, ItemId);
					}
				}
				else
				{
					MessageBox.Show("Please select report!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
				}
			}
            else
            {
				MessageBox.Show("Please select report!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		public void GetBranchList()
		{
			int companyId = sysCurrentRepository.GetCurrentSettings().CurrentCompanyId;
			Branches = new ObservableCollection<MstBranchModel>();
			Branches.Add(new MstBranchModel()
			{
				Id = 0,
				Branch = "All"
            });
			branchRepository.GetAllLocked(companyId).ForEach(data => Branches.Add(new MstBranchModel()
			{
				Id = data.Id,
				Branch = data.Branch
			}));

			GetItemCodeList();
		}
		public void GetItemCodeList()
		{
			ItemCodes = new ObservableCollection<MstArticleModel>();
			ItemCodes.Add(new MstArticleModel()
			{
				Id = 0,
				ManualArticleCode = "All"
			});
			itemRepository.GetAllLocked().ForEach(data => ItemCodes.Add(new MstArticleModel()
			{
				Id = data.Id,
				ManualArticleCode = data.ManualArticleCode
			}));

			GetItemList();
		}
		public void GetItemList()
		{
			Items = new ObservableCollection<MstArticleModel>();
			Items.Add(new MstArticleModel()
			{
				Id = 0,
				Article = "All"
			});
			itemRepository.GetAllLocked().ForEach(data => Items.Add(new MstArticleModel()
			{
				Id = data.Id,
				Article = data.Article
			}));

			GetItemGroupList();
		}
		public void GetItemGroupList()
		{
			ItemGroups = new ObservableCollection<MstArticleGroupModel>();
			ItemGroups.Add(new MstArticleGroupModel()
			{
				Id = 0,
				ArticleGroup = "All"
			});
			itemGroupRepository.GetAllItemGroupLocked().ForEach(data => ItemGroups.Add(new MstArticleGroupModel()
			{
				Id = data.Id,
				ArticleGroup = data.ArticleGroup
			}));
		}
		public void SetCurrent()
		{
			StartDate = DateTime.Now.ToShortDateString();
			EndDate = DateTime.Now.ToShortDateString();
			CurrentUser = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
			CurrentBranch = sysCurrentRepository.GetCurrentSettings().CurrentBranchName;
		}
		public void SetFilterVisibility()
		{
			if(ReportName != null)
            {
				string reportValue = ReportName.Substring(36, ReportName.Length - 36).Trim();
				if (reportValue == "Inventory Report (Cost)")
				{
					BranchFilterVisible = Visibility.Visible;
					ItemFilterVisible = Visibility.Visible;
					ItemGroupFilterVisible = Visibility.Hidden;
				}
				else if (reportValue == "Inventory Report (Price)")
				{
					BranchFilterVisible = Visibility.Visible;
					ItemFilterVisible = Visibility.Visible;
					ItemGroupFilterVisible = Visibility.Hidden;
				}
				else if (reportValue == "Stock Card")
				{
					BranchFilterVisible = Visibility.Visible;
					ItemFilterVisible = Visibility.Visible;
					ItemGroupFilterVisible = Visibility.Hidden;
				}
				else if (reportValue == "Stock - In Detail Report")
				{
					BranchFilterVisible = Visibility.Visible;
					ItemFilterVisible = Visibility.Hidden;
					ItemGroupFilterVisible = Visibility.Hidden;
				}
				else if (reportValue == "Stock - Out Detail Report")
				{
					BranchFilterVisible = Visibility.Visible;
					ItemFilterVisible = Visibility.Hidden;
					ItemGroupFilterVisible = Visibility.Hidden;
				}
				else if (reportValue == "Item List")
				{
					BranchFilterVisible = Visibility.Hidden;
					ItemFilterVisible = Visibility.Hidden;
					ItemGroupFilterVisible = Visibility.Visible;
				}
				else if (reportValue == "Inventory Physical Count")
				{
					BranchFilterVisible = Visibility.Visible;
					ItemFilterVisible = Visibility.Visible;
					ItemGroupFilterVisible = Visibility.Hidden;
				}
                else
				{
					BranchFilterVisible = Visibility.Hidden;
					ItemFilterVisible = Visibility.Hidden;
					ItemGroupFilterVisible = Visibility.Hidden;
				}
			}
			else
			{
				BranchFilterVisible = Visibility.Hidden;
				ItemFilterVisible = Visibility.Hidden;
				ItemGroupFilterVisible = Visibility.Hidden;
			}
		}
	}
}
