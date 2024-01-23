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
    public class TrnCollectionLineModel : ViewModelBase
    {
		private int id;
		private int orId;
		private int payTypeId;
		private string payType;
		private string particulars;
		private string checkNumber;
		private string checkDate;
		private string checkBank;
		private string receivedAmount;
		private string amount;
		private string changeAmount;
		private TrnCollectionLineModel selectedCollectionLine;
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
		public int ORId
		{
			get
			{
				return orId;
			}
			set
			{
				orId = value;
				OnPropertyChanged("ORId");
			}
		}
		public int PayTypeId
		{
			get
			{
				return payTypeId;
			}
			set
			{
				payTypeId = value;
				OnPropertyChanged("PayTypeId");
			}
		}
		public string PayType
		{
			get
			{
				return payType;
			}
			set
			{
				payType = value;
				OnPropertyChanged("PayType");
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
		public string CheckNumber
		{
			get
			{
				return checkNumber;
			}
			set
			{
				checkNumber = value;
				OnPropertyChanged("CheckNumber");
			}
		}
		public string CheckDate
		{
			get
			{
				return checkDate;
			}
			set
			{
				checkDate = value;
				OnPropertyChanged("CheckDate");
			}
		}
		public string CheckBank
		{
			get
			{
				return checkBank;
			}
			set
			{
				checkBank = value;
				OnPropertyChanged("CheckBank");
			}
		}
		public string ReceivedAmount
		{
			get
			{
				return receivedAmount;
			}
			set
			{
				receivedAmount = value;
				OnPropertyChanged("ReceivedAmount");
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
		public string ChangeAmount
		{
			get
			{
				return changeAmount;
			}
			set
			{
				changeAmount = value;
				OnPropertyChanged("ChangeAmount");
			}
		}
		public TrnCollectionLineModel SelectedCollectionLine
		{
			get
			{
				return selectedCollectionLine;
			}
			set
			{
				selectedCollectionLine = value;
				OnPropertyChanged("SelectedCollectionLine");
			}
		}
		private ObservableCollection<TrnCollectionLineModel> collectionLines;
		public ObservableCollection<TrnCollectionLineModel> CollectionLines
		{
			get
			{
				return collectionLines;
			}
			set
			{
				collectionLines = value;
				OnPropertyChanged("CollectionLines");
			}
		}
		private ObservableCollection<MstPayTypeModel> payTypes;
		public ObservableCollection<MstPayTypeModel> PayTypes
		{
			get
			{
				return payTypes;
			}
			set
			{
				payTypes = value;
				OnPropertyChanged("PayTypes");
			}
		}
		private void CollectionLineModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("CollectionLines");
		}
	}
}
