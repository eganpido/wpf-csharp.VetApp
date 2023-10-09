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
    public class TrnVetRecordPrescriptionItemModel : ViewModelBase
    {
		private int id;
		private int vrpId;
		private int itemId;
		private decimal quantity;
		private decimal price;
		private TrnVetRecordPrescriptionItemModel selectedVetRecordPrescriptionItem;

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
		public int VRPId
		{
			get
			{
				return vrpId;
			}
			set
			{
				vrpId = value;
				OnPropertyChanged("VRPId");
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
		public decimal Quantity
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
		public decimal Price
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
		public TrnVetRecordPrescriptionItemModel SelectedVetRecordPrescriptionItem
		{
			get
			{
				return selectedVetRecordPrescriptionItem;
			}
			set
			{
				selectedVetRecordPrescriptionItem = value;
				OnPropertyChanged("SelectedVetRecordPrescriptionItem");
			}
		}
		private ObservableCollection<TrnVetRecordPrescriptionItemModel> vetRecordPrescriptionItems;
		public ObservableCollection<TrnVetRecordPrescriptionItemModel> VetRecordPrescriptionItems
		{
			get
			{
				return vetRecordPrescriptionItems;
			}
			set
			{
				vetRecordPrescriptionItems = value;
				OnPropertyChanged("VetRecordPrescriptionItems");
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
		private void VetRecordPrescriptionItemModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("VetRecordPrescriptionItems");
		}
	}
}
