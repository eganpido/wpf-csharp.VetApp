using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.ViewModels;

namespace WPF.VetApp.Models
{
    public class TrnStockOutItemModel : ViewModelBase
    {
		private int id;
		private int otId;
		private int itemId;
		private string item;
		private string barcode;
		private int unitId;
		private string unit;
		private string quantity;
		private string cost;
		private string amount;
		private TrnStockOutItemModel selectedStockOutItem;

		public int Id
		{
			get
			{
				return id;
			}
			set
			{
				id = value;
				OnPropertyChanged("Id");
			}
		}
		public int OTId
		{
			get
			{
				return otId;
			}
			set
			{
				otId = value;
				OnPropertyChanged("OTId");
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
		public string Item
		{
			get
			{
				return item;
			}
			set
			{
				item = value;
				OnPropertyChanged("Item");
			}
		}
		public string Barcode
		{
			get
			{
				return barcode;
			}
			set
			{
				barcode = value;
				OnPropertyChanged("Barcode");
			}
		}
		public int UnitId
		{
			get
			{
				return unitId;
			}
			set
			{
				unitId = value;
				OnPropertyChanged("UnitId");
			}
		}
		public string Unit
		{
			get
			{
				return unit;
			}
			set
			{
				unit = value;
				OnPropertyChanged("Unit");
			}
		}
		public string Quantity
		{
			get
			{
				return quantity;
			}
			set
			{
				quantity = value;
				OnPropertyChanged("Quantity");
			}
		}
		public string Cost
		{
			get
			{
				return cost;
			}
			set
			{
				cost = value;
				OnPropertyChanged("Cost");
			}
		}
		public string Amount
		{
			get
			{
				return amount;
			}
			set
			{
				amount = value;
				OnPropertyChanged("Amount");
			}
		}
		public TrnStockOutItemModel SelectedStockOutItem
		{
			get
			{
				return selectedStockOutItem;
			}
			set
			{
				selectedStockOutItem = value;
				OnPropertyChanged("SelectedStockOutItem");
			}
		}
		private ObservableCollection<TrnStockOutItemModel> stockOutItems;
		public ObservableCollection<TrnStockOutItemModel> StockOutItems
		{
			get
			{
				return stockOutItems;
			}
			set
			{
				stockOutItems = value;
				OnPropertyChanged("StockOutItems");
			}
		}
		private ObservableCollection<MstArticleModel> itemBarcodes;
		public ObservableCollection<MstArticleModel> ItemBarcodes
		{
			get
			{
				return itemBarcodes;
			}
			set
			{
				itemBarcodes = value;
				OnPropertyChanged("ItemBarcodes");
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
		private ObservableCollection<MstUnitModel> units;
		public ObservableCollection<MstUnitModel> Units
		{
			get
			{
				return units;
			}
			set
			{
				units = value;
				OnPropertyChanged("Units");
			}
		}
		private void StockOutItemModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("StockOutItems");
		}
	}
}
