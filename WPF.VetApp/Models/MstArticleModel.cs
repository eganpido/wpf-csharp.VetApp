using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.ViewModels;

namespace WPF.VetApp.Models
{
    public class MstArticleModel: ViewModelBase
    {
        private int _id;
		private string _articlecode;
		private string _manualarticlecode;
		private string _article;
		private string _category;
		private int _articleytypeid;
		private int _articlegroupid;
		public string articleGroup;
		private int _accountid;
		public string account;
		private int _salesaccountid;
		public string salesaccount;
		private int _costaccountid;
		public string costaccount;
		private int _assetaccountid;
		public string assetaccount;
		private int _expenseaccountid;
		public string expenseaccount;
		private int _unitid;
		public string unit;
		private int _outputtaxid;
		public string outputtax;
		private int _inputtaxid;
		public string inputtax;
		private int _wtaxtypeid;
		public string wtaxtype;
		private string _price;
		private string _cost;
		private bool _isinventory;
		private string _particulars;
		private string _address;
		private int _termid;
		public string term;
		private string _contactnumber;
		private string _contactperson;
		private string _taxnumber;
		private decimal _creditlimit;
		private DateTime _dateacquired;
		private decimal _usefullife;
		private decimal _salvagevalue;
		private string _manualarticleoldcode;
		private string _articleimage;
		private string _oldarticleimage;
		private bool _islocked;
		private int _createdbyid;
		private string createdbyusername;
		private DateTime _createddatetime;
		private int _updatedbyid;
		private string updatedbyusername;
		private DateTime _updateddatetime;
		private decimal onhandQty;
		private MstArticleModel _selectedarticle;
		public int Id
		{
			get
			{
				return _id;
			}
			set
			{
				_id = value;
				OnPropertyChanged("Id");
			}
		}
		public string ArticleCode
		{
			get
			{
				return _articlecode;
			}
			set
			{
				_articlecode = value;
				OnPropertyChanged("ArticleCode");
			}
		}
		public string ManualArticleCode
		{
			get
			{
				return _manualarticlecode;
			}
			set
			{
				_manualarticlecode = value;
				OnPropertyChanged("ManualArticleCode");
			}
		}
		public string Article
		{
			get
			{
				return _article;
			}
			set
			{
				_article = value;
				OnPropertyChanged("Article");
			}
		}
		public string Category
		{
			get
			{
				return _category;
			}
			set
			{
				_category = value;
				OnPropertyChanged("Category");
			}
		}
		public int ArticleTypeId
		{
			get
			{
				return _articleytypeid;
			}
			set
			{
				_articleytypeid = value;
				OnPropertyChanged("ArticleTypeId");
			}
		}
		public int ArticleGroupId
		{
			get
			{
				return _articlegroupid;
			}
			set
			{
				_articlegroupid = value;
				OnPropertyChanged("ArticleGroupId");
			}
		}
		public string ArticleGroup
		{
			get
			{
				return articleGroup;
			}
			set
			{
				articleGroup = value;
				OnPropertyChanged("ArticleGroup");
			}
		}
		public int AccountId
		{
			get
			{
				return _accountid;
			}
			set
			{
				_accountid = value;
				OnPropertyChanged("AccountId");
			}
		}
		public string Account
		{
			get
			{
				return account;
			}
			set
			{
				account = value;
				OnPropertyChanged("Account");
			}
		}
		public int SalesAccountId
		{
			get
			{
				return _salesaccountid;
			}
			set
			{
				_salesaccountid = value;
				OnPropertyChanged("SalesAccountId");
			}
		}
		public string SalesAccount
		{
			get
			{
				return salesaccount;
			}
			set
			{
				salesaccount = value;
				OnPropertyChanged("SalesAccount");
			}
		}
		public int CostAccountId
		{
			get
			{
				return _costaccountid;
			}
			set
			{
				_costaccountid = value;
				OnPropertyChanged("CostAccountId");
			}
		}
		public string CostAccount
		{
			get
			{
				return costaccount;
			}
			set
			{
				costaccount = value;
				OnPropertyChanged("CostAccount");
			}
		}
		public int AssetAccountId
		{
			get
			{
				return _assetaccountid;
			}
			set
			{
				_assetaccountid = value;
				OnPropertyChanged("AssetAccountId");
			}
		}
		public string AssetAccount
		{
			get
			{
				return assetaccount;
			}
			set
			{
				assetaccount = value;
				OnPropertyChanged("AssetAccount");
			}
		}
		public int ExpenseAccountId
		{
			get
			{
				return _expenseaccountid;
			}
			set
			{
				_expenseaccountid = value;
				OnPropertyChanged("ExpenseAccountId");
			}
		}
		public string ExpenseAccount
		{
			get
			{
				return expenseaccount;
			}
			set
			{
				expenseaccount = value;
				OnPropertyChanged("ExpenseAccount");
			}
		}
		public int UnitId
		{
			get
			{
				return _unitid;
			}
			set
			{
				_unitid = value;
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
		public int OutputTaxId
		{
			get
			{
				return _outputtaxid;
			}
			set
			{
				_outputtaxid = value;
				OnPropertyChanged("OutputTaxId");
			}
		}
		public string OutputTax
		{
			get
			{
				return outputtax;
			}
			set
			{
				outputtax = value;
				OnPropertyChanged("OutputTax");
			}
		}
		public int InputTaxId
		{
			get
			{
				return _inputtaxid;
			}
			set
			{
				_inputtaxid = value;
				OnPropertyChanged("InputTaxId");
			}
		}
		public string InputTax
		{
			get
			{
				return inputtax;
			}
			set
			{
				inputtax = value;
				OnPropertyChanged("InputTax");
			}
		}
		public int WTaxTypeId
		{
			get
			{
				return _wtaxtypeid;
			}
			set
			{
				_wtaxtypeid = value;
				OnPropertyChanged("WTaxTypeId");
			}
		}
		public string WTaxType
		{
			get
			{
				return wtaxtype ;
			}
			set
			{
				wtaxtype = value;
				OnPropertyChanged("WTaxType");
			}
		}
		public string Price
		{
			get
			{
				return _price;
			}
			set
			{
				_price = value;
				OnPropertyChanged("Price");
			}
		}
		public string Cost
		{
			get
			{
				return  _cost;
			}
			set
			{
				_cost = value;
				OnPropertyChanged("Cost");
			}
		}
		public bool IsInventory
		{
			get
			{
				return _isinventory;
			}
			set
			{
				_isinventory = value;
				OnPropertyChanged("IsInventory");
			}
		}
		public string Particulars
		{
			get
			{
				return _particulars;
			}
			set
			{
				_particulars = value;
				OnPropertyChanged("Particulars");
			}
		}
		public string Address
		{
			get
			{
				return _address;
			}
			set
			{
				_address = value;
				OnPropertyChanged("Address");
			}
		}
		public int TermId
		{
			get
			{
				return _termid;
			}
			set
			{
				_termid = value;
				OnPropertyChanged("TermId");
			}
		}
		public string Term
		{
			get
			{
				return term;
			}
			set
			{
				term = value;
				OnPropertyChanged("Term");
			}
		}
		public string ContactNumber
		{
			get
			{
				return _contactnumber;
			}
			set
			{
				_contactnumber = value;
				OnPropertyChanged("ContactNumber");
			}
		}
		public string ContactPerson
		{
			get
			{
				return _contactperson;
			}
			set
			{
				_contactperson = value;
				OnPropertyChanged("ContactPerson");
			}
		}
		public string TaxNumber
		{
			get
			{
				return _taxnumber;
			}
			set
			{
				_taxnumber = value;
				OnPropertyChanged("TaxNumber");
			}
		}
		public decimal CreditLimit
		{
			get
			{
				return _creditlimit;
			}
			set
			{
				_creditlimit = value;
				OnPropertyChanged("CreditLimit");
			}
		}
		public DateTime DateAcquired
		{
			get
			{
				return _dateacquired;
			}
			set
			{
				_dateacquired = value;
				OnPropertyChanged("DateAcquired");
			}
		}
		public decimal UsefulLife
		{
			get
			{
				return _usefullife;
			}
			set
			{
				_usefullife = value;
				OnPropertyChanged("UsefulLife");
			}
		}
		public decimal SalvageValue
		{
			get
			{
				return _salvagevalue;
			}
			set
			{
				_salvagevalue = value;
				OnPropertyChanged("SalvageValue");
			}
		}
		public string ManualArticleOldCode
		{
			get
			{
				return _manualarticleoldcode;
			}
			set
			{
				_manualarticleoldcode = value;
				OnPropertyChanged("ManualArticleOldCode");
			}
		}
		public string ArticleImage
		{
			get
			{
				return _articleimage;
			}
			set
			{
				_articleimage = value;
				OnPropertyChanged("ArticleImage");
			}
		}
		public string OldArticleImage
		{
			get
			{
				return _oldarticleimage;
			}
			set
			{
				_oldarticleimage = value;
				OnPropertyChanged("OldArticleImage");
			}
		}
		public bool IsLocked
		{
			get
			{
				return _islocked;
			}
			set
			{
				_islocked = value;
				OnPropertyChanged("IsLocked");
			}
		}
		public int CreatedById
		{
			get
			{
				return _createdbyid;
			}
			set
			{
				_createdbyid = value;
				OnPropertyChanged("CreatedById");
			}
		}
		public string CreatedByUsername
		{
			get
			{
				return createdbyusername;
			}
			set
			{
				createdbyusername = value;
				OnPropertyChanged("CreatedByUsername");
			}
		}
		public DateTime CreatedDateTime
		{
			get
			{
				return _createddatetime;
			}
			set
			{
				_createddatetime = value;
				OnPropertyChanged("CreatedDateTime");
			}
		}
		public int UpdatedById
		{
			get
			{
				return _updatedbyid;
			}
			set
			{
				_updatedbyid = value;
				OnPropertyChanged("UpdatedById");
			}
		}
		public string UpdatedByUsername
		{
			get
			{
				return updatedbyusername;
			}
			set
			{
				updatedbyusername = value;
				OnPropertyChanged("UpdatedByUsername");
			}
		}
		public DateTime UpdatedDateTime
		{
			get
			{
				return _updateddatetime;
			}
			set
			{
				_updateddatetime = value;
				OnPropertyChanged("UpdatedDateTime");
			}
		}
		public decimal OnhandQty
		{
			get
			{
				return onhandQty;
			}
			set
			{
				onhandQty = value;
				OnPropertyChanged("OnhandQty");
			}
		}
		public MstArticleModel SelectedArticle
        {
            get
            {
                return _selectedarticle;
            }
            set
            {
                _selectedarticle = value;
                OnPropertyChanged("SelectedArticle");
            }
        }
		private ObservableCollection<MstArticleModel> _articleRecords;
		public ObservableCollection<MstArticleModel> ArticleRecords
		{
			get
			{
				return _articleRecords;
			}
			set
			{
				_articleRecords = value;
				OnPropertyChanged("ArticleRecords");
			}
		}
		private ObservableCollection<MstArticleGroupModel> articleGroups;
		public ObservableCollection<MstArticleGroupModel> ArticleGroups
		{
			get
			{
				return articleGroups;
			}
			set
			{
				articleGroups = value;
				OnPropertyChanged("ArticleGroups");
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
		private ObservableCollection<MstTaxTypeModel> taxTypes;
		public ObservableCollection<MstTaxTypeModel> TaxTypes
		{
			get
			{
				return taxTypes;
			}
			set
			{
				taxTypes = value;
				OnPropertyChanged("TaxTypes");
			}
		}
		private ObservableCollection<MstTermModel> terms;
		public ObservableCollection<MstTermModel> Terms
		{
			get
			{
				return terms;
			}
			set
			{
				terms = value;
				OnPropertyChanged("Terms");
			}
		}
		private ObservableCollection<MstArticleCategoryModel> categories;
		public ObservableCollection<MstArticleCategoryModel> Categories
		{
			get
			{
				return categories;
			}
			set
			{
				categories = value;
				OnPropertyChanged("Categories");
			}
		}
		private void ArticleModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("ArticleRecords");
		}
	}
}
