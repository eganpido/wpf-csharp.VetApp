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
    public class TrnDisbursementModel : ViewModelBase
    {
		private int id;
		private string disbursementNumber;
		private string disbursementDate;
		private int branchId;
		private string branchName;
		private int articleId;
		private string article;
		private int payTypeId;
		private string payType;
		private string disbursementType;
		private string remarks;
		private string amount;
		private string amount1000;
		private string amount500;
		private string amount200;
		private string amount100;
		private string amount50;
		private string amount20;
		private string amount10;
		private string amount5;
		private string amount1;
		private string amount025;
		private string amount010;
		private string amount005;
		private string amount001;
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
		public string DisbursementNumber
		{
			get
			{
				return disbursementNumber;
			}
			set
			{
				disbursementNumber = value;
				OnPropertyChanged("DisbursementNumber");
			}
		}
		public string DisbursementDate
		{
			get
			{
				return disbursementDate;
			}
			set
			{
				disbursementDate = value;
				OnPropertyChanged("DisbursementDate");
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
		public string BranchName
		{
			get
			{
				return branchName;
			}
			set
			{
				branchName = value;
				OnPropertyChanged("BranchName");
			}
		}
		public int ArticleId
		{
			get
			{
				return articleId;
			}
			set
			{
				articleId = value;
				OnPropertyChanged("ArticleId");
			}
		}
		public string Article
		{
			get
			{
				return article;
			}
			set
			{
				article = value;
				OnPropertyChanged("Article");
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
		public string DisbursementType
		{
			get
			{
				return disbursementType;
			}
			set
			{
				disbursementType = value;
				OnPropertyChanged("DisbursementType");
			}
		}
		public string Remarks
		{
			get
			{
				return remarks;
			}
			set
			{
				remarks = value;
				OnPropertyChanged("Remarks");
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
		public string Amount1000
		{
			get
			{
				return amount1000;
			}
			set
			{
				amount1000 = value;
				OnPropertyChanged("Amount1000");
			}
		}
		public string Amount500
		{
			get
			{
				return amount500;
			}
			set
			{
				amount500 = value;
				OnPropertyChanged("Amount500");
			}
		}
		public string Amount200
		{
			get
			{
				return amount200;
			}
			set
			{
				amount200 = value;
				OnPropertyChanged("Amount200");
			}
		}
		public string Amount100
		{
			get
			{
				return amount100;
			}
			set
			{
				amount100 = value;
				OnPropertyChanged("Amount100");
			}
		}
		public string Amount50
		{
			get
			{
				return amount50;
			}
			set
			{
				amount50 = value;
				OnPropertyChanged("Amount50");
			}
		}
		public string Amount20
		{
			get
			{
				return amount20;
			}
			set
			{
				amount20 = value;
				OnPropertyChanged("Amount20");
			}
		}
		public string Amount10
		{
			get
			{
				return amount10;
			}
			set
			{
				amount10 = value;
				OnPropertyChanged("Amount10");
			}
		}
		public string Amount5
		{
			get
			{
				return amount5;
			}
			set
			{
				amount5 = value;
				OnPropertyChanged("Amount5");
			}
		}
		public string Amount1
		{
			get
			{
				return amount1;
			}
			set
			{
				amount1 = value;
				OnPropertyChanged("Amount1");
			}
		}
		public string Amount025
		{
			get
			{
				return amount025;
			}
			set
			{
				amount025 = value;
				OnPropertyChanged("Amount025");
			}
		}
		public string Amount010
		{
			get
			{
				return amount010;
			}
			set
			{
				amount010 = value;
				OnPropertyChanged("Amount010");
			}
		}
		public string Amount005
		{
			get
			{
				return amount005;
			}
			set
			{
				amount005 = value;
				OnPropertyChanged("Amount005");
			}
		}
		public string Amount001
		{
			get
			{
				return amount001;
			}
			set
			{
				amount001 = value;
				OnPropertyChanged("Amount001");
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

		private TrnDisbursementModel selectedDisbursement;
		public TrnDisbursementModel SelectedDisbursement
		{
			get
			{
				return selectedDisbursement;
			}
			set
			{
				selectedDisbursement = value;
				OnPropertyChanged("SelectedDisbursement");
			}
		}
		private ObservableCollection<TrnDisbursementModel> disbursements;
		public ObservableCollection<TrnDisbursementModel> Disbursements
		{
			get
			{
				return disbursements;
			}
			set
			{
				disbursements = value;
				OnPropertyChanged("Disbursements");
			}
		}
		private ObservableCollection<MstArticleModel> articles;
		public ObservableCollection<MstArticleModel> Articles
		{
			get
			{
				return articles;
			}
			set
			{
				articles = value;
				OnPropertyChanged("Articles");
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
		private ObservableCollection<MstDisbursementTypeModel> disbursementTypes;
		public ObservableCollection<MstDisbursementTypeModel> DisbursementTypes
		{
			get
			{
				return disbursementTypes;
			}
			set
			{
				disbursementTypes = value;
				OnPropertyChanged("DisbursementTypes");
			}
		}
		private void DisbursementModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("Disbursements");
		}
	}
}
