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
    public class MstAccountCashFlowModel : ViewModelBase
    {
		private int id;
		private string accountCashFlowCode;
		private string accountCashFlow;
		private bool isLocked;
		private int createdById;
		private string createdByUsername;
		private DateTime createdDateTime;
		private int updatedById;
		private string updatedByUsername;
		private DateTime updateDateTime;
		private MstAccountCashFlowModel selectedAccountCashFlow;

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
		public string AccountCashFlowCode
		{
			get
			{
				return accountCashFlowCode;
			}
			set
			{
				accountCashFlowCode = value;
				OnPropertyChanged("AccountCashFlowCode");
			}
		}
		public string AccountCashFlow
		{
			get
			{
				return accountCashFlow;
			}
			set
			{
				accountCashFlow = value;
				OnPropertyChanged("AccountCashFlow");
			}
		}
		public bool IsLocked
		{
			get
			{
				return isLocked;
			}
			set
			{
				isLocked = value;
				OnPropertyChanged("IsLocked");
			}
		}
		public int CreatedById
		{
			get
			{
				return createdById;
			}
			set
			{
				createdById = value;
				OnPropertyChanged("CreatedById");
			}
		}
		public string CreatedByUsername
		{
			get
			{
				return createdByUsername;
			}
			set
			{
				createdByUsername = value;
				OnPropertyChanged("CreatedByUsername");
			}
		}
		public DateTime CreatedDateTime
		{
			get
			{
				return createdDateTime;
			}
			set
			{
				createdDateTime = value;
				OnPropertyChanged("CreatedDateTime");
			}
		}
		public int UpdatedById
		{
			get
			{
				return updatedById;
			}
			set
			{
				updatedById = value;
				OnPropertyChanged("UpdatedById");
			}
		}
		public string UpdatedByUsername
		{
			get
			{
				return updatedByUsername;
			}
			set
			{
				updatedByUsername = value;
				OnPropertyChanged("UpdatedByUsername");
			}
		}
		public DateTime UpdatedDateTime
		{
			get
			{
				return updateDateTime;
			}
			set
			{
				updateDateTime = value;
				OnPropertyChanged("UpdatedDateTime");
			}
		}
		public MstAccountCashFlowModel SelectedAccountCashFlow
		{
			get
			{
				return selectedAccountCashFlow;
			}
			set
			{
				selectedAccountCashFlow = value;
				OnPropertyChanged("SelectedAccountCashFlow");
			}
		}
		private ObservableCollection<MstAccountCashFlowModel> accountCashFlows;
		public ObservableCollection<MstAccountCashFlowModel> AccountCashFlows
		{
			get
			{
				return accountCashFlows;
			}
			set
			{
				accountCashFlows = value;
				OnPropertyChanged("AccountCashFlows");
			}
		}
		private void AccountCashFlowModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("AccountCashFlows");
		}
	}
}
