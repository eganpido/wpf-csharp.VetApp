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
    public class MstCompanyModel : ViewModelBase
    {
		private int id;
		private string company;
		private string address;
		private string contactNumber;
		private string taxNumber;
		private bool isLocked;
		private int createdById;
		private string createdByUsername;
		private DateTime createdDateTime;
		private int updatedById;
		private string updatedByUsername;
		private DateTime updateDateTime;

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
		public string Company
		{
			get
			{
				return company;
			}
			set
			{
				company = value;
				OnPropertyChanged("Company");
			}
		}
		public string Address
		{
			get
			{
				return address;
			}
			set
			{
				address = value;
				OnPropertyChanged("Address");
			}
		}
		public string ContactNumber
		{
			get
			{
				return contactNumber;
			}
			set
			{
				contactNumber = value;
				OnPropertyChanged("ContactNumber");
			}
		}
		public string TaxNumber
		{
			get
			{
				return taxNumber;
			}
			set
			{
				taxNumber = value;
				OnPropertyChanged("TaxNumber");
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
		private MstCompanyModel selectedCompany;
		public MstCompanyModel SelectedCompany
		{
			get
			{
				return selectedCompany;
			}
			set
			{
				selectedCompany = value;
				OnPropertyChanged("SelectedCompany");
			}
		}
		private ObservableCollection<MstCompanyModel> companies;
		public ObservableCollection<MstCompanyModel> Companies
		{
			get
			{
				return companies;
			}
			set
			{
				companies = value;
				OnPropertyChanged("Companies");
			}
		}
		private void CompanyModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("Companies");
		}
	}
}
