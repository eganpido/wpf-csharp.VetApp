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
    public class TrnStockInItemModel : ViewModelBase
    {
		private int id;
		private int inId;
		private int itemId;
		private string item;
		private string barcode;
		private int unitId;
		private string unit;
		private string quantity;
		private string cost;
		private string amount;
		private TrnStockInItemModel selectedStockInItem;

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
		public int INId
		{
			get
			{
				return inId;
			}
			set
			{
				inId = value;
				OnPropertyChanged("INId");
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
		public TrnStockInItemModel SelectedStockInItem
		{
			get
			{
				return selectedStockInItem;
			}
			set
			{
				selectedStockInItem = value;
				OnPropertyChanged("SelectedStockInItem");
			}
		}
		private ObservableCollection<TrnStockInItemModel> stockInItems;
		public ObservableCollection<TrnStockInItemModel> StockInItems
		{
			get
			{
				return stockInItems;
			}
			set
			{
				stockInItems = value;
				OnPropertyChanged("StockInItems");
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
		private void StockInItemModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("StockInItems");
		}
	}
}
