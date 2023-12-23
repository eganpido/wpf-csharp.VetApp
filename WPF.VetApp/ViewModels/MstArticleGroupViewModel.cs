using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WPF.VetApp.Business;
using WPF.VetApp.DataAccess;
using WPF.VetApp.Models;
using WPF.VetApp.Views;

namespace WPF.VetApp.ViewModels
{
    public class MstArticleGroupViewModel: ViewModelBase
    {
		public int formId;
		public bool proceed;
		public UserRights userRights;
		private string currentUser;
		private string currentBranch;
		private string textfilter;
		private MstArticleGroupRepository articleGroupRepository;
		private SysCurrentRepository sysCurrentRepository;
		private ICommand selectionChangedCommand;
		private ICommand editCommand;
		private ICommand addCommand;
		private ICommand deleteCommand;
		AuditTrail auditTrail;
		public MstArticleGroupModel ArticleGroupModel { get; set; }
		public MstArticleGroupViewModel()
		{
			userRights = new UserRights();
			formId = userRights.GetFormId("MstArticleGroupListView");
			articleGroupRepository = new MstArticleGroupRepository();
			sysCurrentRepository = new SysCurrentRepository();
			ArticleGroupModel = new MstArticleGroupModel();
			YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
			GetArticleGroupList(TextFilter);
			SetCurrent();
			auditTrail = new AuditTrail();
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
		public string TextFilter
		{
			get
			{
				return textfilter;
			}
			set
			{
				textfilter = value;
				OnPropertyChanged("TextFilter");
				GetArticleGroupList(TextFilter);
			}
		}
		public ICommand SelectionChangedCommand
		{
			get
			{
				if (selectionChangedCommand == null)
					selectionChangedCommand = new RelayCommand(param => GetSelectedArticleGroup((int)param), null);

				return selectionChangedCommand;
			}
		}
		public ICommand EditCommand
		{
			get
			{
				if (editCommand == null)
					editCommand = new RelayCommand(param => ViewSelectedArticleGroup((int)param), null);

				return editCommand;
			}
		}
		public ICommand DeleteCommand
		{
			get
			{
				if (deleteCommand == null)
					deleteCommand = new RelayCommand(param => DeleteSelectedArticleGroup((int)param), null);

				return deleteCommand;
			}
		}
		public ICommand AddCommand
		{
			get
			{
				if (addCommand == null)
					addCommand = new RelayCommand(param => ViewAddArticleGroup(), null);

				return addCommand;
			}
		}
		public void GetArticleGroupList(string filter)
		{
			ArticleGroupModel.ArticleGroups = new ObservableCollection<MstArticleGroupModel>();
			if (filter != null)
			{
				articleGroupRepository.GetAllFilter(filter).ForEach(data => ArticleGroupModel.ArticleGroups.Add(new MstArticleGroupModel()
				{
					Id = data.Id,
					ArticleGroup = data.ArticleGroup,
					ArticleType = data.ArticleType,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
					CreatedDateTime = data.CreatedDateTime,
					UpdatedById = data.UpdatedById,
					UpdatedDateTime = data.UpdatedDateTime
				}));
			}
			else
			{
				articleGroupRepository.GetAll().ForEach(data => ArticleGroupModel.ArticleGroups.Add(new MstArticleGroupModel()
				{
					Id = data.Id,
					ArticleGroup = data.ArticleGroup,
					ArticleType = data.ArticleType,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
					CreatedDateTime = data.CreatedDateTime,
					UpdatedById = data.UpdatedById,
					UpdatedDateTime = data.UpdatedDateTime
				}));
			}
		}
		public void SetCurrent()
		{
			CurrentUser = sysCurrentRepository.GetCurrentSettings().CurrentUserName;
			CurrentBranch = sysCurrentRepository.GetCurrentSettings().CurrentBranchName;
		}
		public void GetSelectedArticleGroup(int id)
		{
			var selected = articleGroupRepository.Get(id);
			ArticleGroupModel.SelectedArticleGroup = new MstArticleGroupModel();
			ArticleGroupModel.SelectedArticleGroup.Id = selected.Id;
			ArticleGroupModel.SelectedArticleGroup.ArticleGroup = selected.ArticleGroup;
			ArticleGroupModel.SelectedArticleGroup.ArticleTypeId = selected.ArticleTypeId;
			ArticleGroupModel.SelectedArticleGroup.ArticleType = selected.ArticleType;
			ArticleGroupModel.SelectedArticleGroup.AccountId = selected.AccountId;
			ArticleGroupModel.SelectedArticleGroup.Account = selected.Account;
			ArticleGroupModel.SelectedArticleGroup.SalesAccountId = selected.SalesAccountId;
			ArticleGroupModel.SelectedArticleGroup.SalesAccount = selected.SalesAccount;
			ArticleGroupModel.SelectedArticleGroup.CostAccountId = selected.CostAccountId;
			ArticleGroupModel.SelectedArticleGroup.CostAccount = selected.CostAccount;
			ArticleGroupModel.SelectedArticleGroup.AssetAccountId = selected.AssetAccountId;
			ArticleGroupModel.SelectedArticleGroup.AssetAccount = selected.AssetAccount;
			ArticleGroupModel.SelectedArticleGroup.ExpenseAccountId = selected.ExpenseAccountId;
			ArticleGroupModel.SelectedArticleGroup.ExpenseAccount = selected.ExpenseAccount;
			ArticleGroupModel.SelectedArticleGroup.IsLocked = selected.IsLocked;
			ArticleGroupModel.SelectedArticleGroup.CreatedById = selected.CreatedById;
			ArticleGroupModel.SelectedArticleGroup.CreatedByUsername = selected.CreatedByUsername;
			ArticleGroupModel.SelectedArticleGroup.CreatedDateTime = selected.CreatedDateTime;
			ArticleGroupModel.SelectedArticleGroup.UpdatedById = selected.UpdatedById;
			ArticleGroupModel.SelectedArticleGroup.UpdatedByUsername = selected.UpdatedByUsername;
			ArticleGroupModel.SelectedArticleGroup.UpdatedDateTime = selected.UpdatedDateTime;
		}
		private void ViewSelectedArticleGroup(int id)
		{
			proceed = userRights.CanEdit(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstArticleGroupDetailView mstArticleGroupDetailView = new MstArticleGroupDetailView(id);
				mstArticleGroupDetailView.Closed += (ss, ee) =>
				{
					GetArticleGroupList(TextFilter);
					ArticleGroupModel.SelectedArticleGroup = null;
				};
				mstArticleGroupDetailView.ShowDialog();
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void DeleteSelectedArticleGroup(int id)
		{
			proceed = userRights.CanDelete(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				if (YesNoDialog("Delete record?", "Delete"))
				{
					if (ArticleGroupModel.SelectedArticleGroup.IsLocked == false)
					{
						articleGroupRepository.DeleteRecord(id);
						GetArticleGroupList(TextFilter);

						string oldRecord = auditTrail.GetObjectString(ArticleGroupModel.SelectedArticleGroup);
						SysAuditTrailModel auditEntity = new SysAuditTrailModel
						{
							UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
							Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
							AuditDateTime = DateTime.Now,
							TableInformation = "MstArticleGroup",
							FormInformation = "MstArticleGroupListView",
							ActionInformation = "Delete Article Group",
							PreviousRecordInformation = oldRecord,
							NewRecordInformation = "NA",
						};
						auditTrail.AddRecord(auditEntity);

						ArticleGroupModel.SelectedArticleGroup = null;
					}
					else
					{
						MessageBox.Show("Cannot proceed! Please unlock first before deleting.", "Delete", MessageBoxButton.OK, MessageBoxImage.Error);
					}
				}
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void ViewAddArticleGroup()
		{
			proceed = userRights.CanAdd(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstArticleGroupDetailView mstArticleGroupDetailView = new MstArticleGroupDetailView(0);
				mstArticleGroupDetailView.Closed += (ss, ee) =>
				{
					GetArticleGroupList(TextFilter);
					ArticleGroupModel.SelectedArticleGroup = null;
				};
				mstArticleGroupDetailView.ShowDialog();

				SysAuditTrailModel auditEntity = new SysAuditTrailModel
				{
					UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
					AuditDateTime = DateTime.Now,
					TableInformation = "MstArticleGroup",
					FormInformation = "MstArticleGroupListView",
					ActionInformation = "Add Article Group",
					PreviousRecordInformation = "NA",
					NewRecordInformation = "NA",
				};
				auditTrail.AddRecord(auditEntity);
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
	}
}
