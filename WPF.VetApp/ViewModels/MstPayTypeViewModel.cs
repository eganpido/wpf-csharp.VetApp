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
    public class MstPayTypeViewModel: ViewModelBase
    {
		public int formId;
		public bool proceed;
		public UserRights userRights;
		private string currentUser;
		private string currentBranch;
		private string textfilter;
		private MstPayTypeRepository payTypeRepository;
		private SysCurrentRepository sysCurrentRepository;
		private ICommand selectionChangedCommand;
		private ICommand editCommand;
		private ICommand addCommand;
		private ICommand deleteCommand;
		public MstPayTypeModel PayTypeModel { get; set; }
		public MstPayTypeViewModel()
		{
			userRights = new UserRights();
			formId = userRights.GetFormId("MstPayTypeListView");
			payTypeRepository = new MstPayTypeRepository();
			sysCurrentRepository = new SysCurrentRepository();
			PayTypeModel = new MstPayTypeModel();
			YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
			GetPayTypeList(TextFilter);
			SetCurrent();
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
				GetPayTypeList(TextFilter);
			}
		}
		public ICommand SelectionChangedCommand
		{
			get
			{
				if (selectionChangedCommand == null)
					selectionChangedCommand = new RelayCommand(param => GetSelectedPayType((int)param), null);

				return selectionChangedCommand;
			}
		}
		public ICommand EditCommand
		{
			get
			{
				if (editCommand == null)
					editCommand = new RelayCommand(param => ViewSelectedPayType((int)param), null);

				return editCommand;
			}
		}
		public ICommand DeleteCommand
		{
			get
			{
				if (deleteCommand == null)
					deleteCommand = new RelayCommand(param => DeleteSelectedPayType((int)param), null);

				return deleteCommand;
			}
		}
		public ICommand AddCommand
		{
			get
			{
				if (addCommand == null)
					addCommand = new RelayCommand(param => ViewAddPayType(), null);

				return addCommand;
			}
		}
		public void GetPayTypeList(string filter)
		{
			PayTypeModel.PayTypes = new ObservableCollection<MstPayTypeModel>();
			if (filter != null)
			{
				payTypeRepository.GetAllFilter(filter).ForEach(data => PayTypeModel.PayTypes.Add(new MstPayTypeModel()
				{
					Id = data.Id,
					PayType = data.PayType,
					AccountId = data.AccountId,
					Account = data.Account,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
					CreatedDateTime = data.CreatedDateTime,
					UpdatedById = data.UpdatedById,
					UpdatedDateTime = data.UpdatedDateTime
				}));
			}
			else
			{
				payTypeRepository.GetAll().ForEach(data => PayTypeModel.PayTypes.Add(new MstPayTypeModel()
				{
					Id = data.Id,
					PayType = data.PayType,
					AccountId = data.AccountId,
					Account = data.Account,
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
		public void GetSelectedPayType(int id)
		{
			var selected = payTypeRepository.Get(id);
			PayTypeModel.SelectedPayType = new MstPayTypeModel();
			PayTypeModel.SelectedPayType.Id = selected.Id;
			PayTypeModel.SelectedPayType.PayType = selected.PayType;
			PayTypeModel.SelectedPayType.AccountId = selected.AccountId;
			PayTypeModel.SelectedPayType.Account = selected.Account;
			PayTypeModel.SelectedPayType.IsLocked = selected.IsLocked;
			PayTypeModel.SelectedPayType.CreatedById = selected.CreatedById;
			PayTypeModel.SelectedPayType.CreatedByUsername = selected.CreatedByUsername;
			PayTypeModel.SelectedPayType.CreatedDateTime = selected.CreatedDateTime;
			PayTypeModel.SelectedPayType.UpdatedById = selected.UpdatedById;
			PayTypeModel.SelectedPayType.UpdatedByUsername = selected.UpdatedByUsername;
			PayTypeModel.SelectedPayType.UpdatedDateTime = selected.UpdatedDateTime;
		}
		private void ViewSelectedPayType(int id)
		{
			proceed = userRights.CanEdit(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstPayTypeDetailView mstPayTypeDetailView = new MstPayTypeDetailView(id);
				mstPayTypeDetailView.Closed += (ss, ee) =>
				{
					GetPayTypeList(TextFilter);
					PayTypeModel.SelectedPayType = null;
				};
				mstPayTypeDetailView.ShowDialog();
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void DeleteSelectedPayType(int id)
		{
			proceed = userRights.CanDelete(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				if (YesNoDialog("Delete record?", "Delete"))
				{
					if (PayTypeModel.SelectedPayType.IsLocked == false)
					{
						payTypeRepository.DeleteRecord(id);
						GetPayTypeList(TextFilter);
						PayTypeModel.SelectedPayType = null;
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
		private void ViewAddPayType()
		{
			proceed = userRights.CanAdd(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstPayTypeDetailView mstPayTypeDetailView = new MstPayTypeDetailView(0);
				mstPayTypeDetailView.Closed += (ss, ee) =>
				{
					GetPayTypeList(TextFilter);
					PayTypeModel.SelectedPayType = null;
				};
				mstPayTypeDetailView.ShowDialog();
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
	}
}
