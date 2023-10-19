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
    public class TrnSalesInvoiceItemModel : ViewModelBase
    {
		private int id;
		private int siId;
		private int itemId;
		private string item;
		private string barcode;
		private string particulars;
		private int unitId;
		private string unit;
		private string quantity;
		private string cost;
		private string price;
		private string amount;
		private TrnSalesInvoiceItemModel selectedInvoiceItemRecord;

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
		public int SIId
		{
			get
			{
				return siId;
			}
			set
			{
				siId = value;
				OnPropertyChanged("SIId");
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
		public string Particulars
		{
			get
			{
				return particulars;
			}
			set
			{
				particulars = value;
				OnPropertyChanged("Particulars");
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
		public string Price
		{
			get
			{
				return price;
			}
			set
			{
				price = value;
				OnPropertyChanged("Price");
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
		public TrnSalesInvoiceItemModel SelectedInvoiceItemRecord
		{
			get
			{
				return selectedInvoiceItemRecord;
			}
			set
			{
				selectedInvoiceItemRecord = value;
				OnPropertyChanged("SelectedInvoiceItem");
			}
		}
		private ObservableCollection<TrnSalesInvoiceItemModel> invoiceItems;
		public ObservableCollection<TrnSalesInvoiceItemModel> InvoiceItems
		{
			get
			{
				return invoiceItems;
			}
			set
			{
				invoiceItems = value;
				OnPropertyChanged("InvoiceItems");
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
		private void SalesInvoiceItemModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("InvoiceItems");
		}
	}
}
