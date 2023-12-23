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
    public class MstUnitViewModel: ViewModelBase
    {
		public int formId;
		public bool proceed;
		public UserRights userRights;
		private string currentUser;
		private string currentBranch;
		private string textfilter;
		private MstUnitRepository unitRepository;
		private SysCurrentRepository sysCurrentRepository;
		private ICommand selectionChangedCommand;
		private ICommand editCommand;
		private ICommand addCommand;
		private ICommand deleteCommand;
		AuditTrail auditTrail;
		public MstUnitModel UnitModel { get; set; }
		public MstUnitViewModel()
		{
			userRights = new UserRights();
			formId = userRights.GetFormId("MstUnitListView");
			unitRepository = new MstUnitRepository();
			sysCurrentRepository = new SysCurrentRepository();
			UnitModel = new MstUnitModel();
			YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
			GetUnitList(TextFilter);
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
				GetUnitList(TextFilter);
			}
		}
		public ICommand SelectionChangedCommand
		{
			get
			{
				if (selectionChangedCommand == null)
					selectionChangedCommand = new RelayCommand(param => GetSelectedUnit((int)param), null);

				return selectionChangedCommand;
			}
		}
		public ICommand EditCommand
		{
			get
			{
				if (editCommand == null)
					editCommand = new RelayCommand(param => ViewSelectedUnit((int)param), null);

				return editCommand;
			}
		}
		public ICommand DeleteCommand
		{
			get
			{
				if (deleteCommand == null)
					deleteCommand = new RelayCommand(param => DeleteSelectedUnit((int)param), null);

				return deleteCommand;
			}
		}
		public ICommand AddCommand
		{
			get
			{
				if (addCommand == null)
					addCommand = new RelayCommand(param => ViewAddUnit(), null);

				return addCommand;
			}
		}
		public void GetUnitList(string filter)
		{
			UnitModel.Units = new ObservableCollection<MstUnitModel>();
			if (filter != null)
			{
				unitRepository.GetAllFilter(filter).ForEach(data => UnitModel.Units.Add(new MstUnitModel()
				{
					Id = data.Id,
					Unit = data.Unit,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
					CreatedDateTime = data.CreatedDateTime,
					UpdatedById = data.UpdatedById,
					UpdatedDateTime = data.UpdatedDateTime
				}));
			}
			else
			{
				unitRepository.GetAll().ForEach(data => UnitModel.Units.Add(new MstUnitModel()
				{
					Id = data.Id,
					Unit = data.Unit,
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
		public void GetSelectedUnit(int id)
		{
			var selected = unitRepository.Get(id);
			UnitModel.SelectedUnit = new MstUnitModel();
			UnitModel.SelectedUnit.Id = selected.Id;
			UnitModel.SelectedUnit.Unit = selected.Unit;
			UnitModel.SelectedUnit.IsLocked = selected.IsLocked;
			UnitModel.SelectedUnit.CreatedById = selected.CreatedById;
			UnitModel.SelectedUnit.CreatedByUsername = selected.CreatedByUsername;
			UnitModel.SelectedUnit.CreatedDateTime = selected.CreatedDateTime;
			UnitModel.SelectedUnit.UpdatedById = selected.UpdatedById;
			UnitModel.SelectedUnit.UpdatedByUsername = selected.UpdatedByUsername;
			UnitModel.SelectedUnit.UpdatedDateTime = selected.UpdatedDateTime;
		}
		private void ViewSelectedUnit(int id)
		{
			proceed = userRights.CanEdit(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstUnitDetailView mstUnitDetailView = new MstUnitDetailView(id);
				mstUnitDetailView.Closed += (ss, ee) =>
				{
					GetUnitList(TextFilter);
					UnitModel.SelectedUnit = null;
				};
				mstUnitDetailView.ShowDialog();
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void DeleteSelectedUnit(int id)
		{
			proceed = userRights.CanDelete(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				if (YesNoDialog("Delete record?", "Delete"))
				{
					if (UnitModel.SelectedUnit.IsLocked == false)
					{
						unitRepository.DeleteRecord(id);
						GetUnitList(TextFilter);

						string oldRecord = auditTrail.GetObjectString(UnitModel.SelectedUnit);
						SysAuditTrailModel auditEntity = new SysAuditTrailModel
						{
							UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
							Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
							AuditDateTime = DateTime.Now,
							TableInformation = "MstUnit",
							FormInformation = "MstUnitListView",
							ActionInformation = "Delete Unit",
							PreviousRecordInformation = oldRecord,
							NewRecordInformation = "NA",
						};
						auditTrail.AddRecord(auditEntity);

						UnitModel.SelectedUnit = null;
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
		private void ViewAddUnit()
		{
			proceed = userRights.CanAdd(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstUnitDetailView mstUnitDetailView = new MstUnitDetailView(0);
				mstUnitDetailView.Closed += (ss, ee) =>
				{
					GetUnitList(TextFilter);
					UnitModel.SelectedUnit = null;
				};
				mstUnitDetailView.ShowDialog();

				SysAuditTrailModel auditEntity = new SysAuditTrailModel
				{
					UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
					AuditDateTime = DateTime.Now,
					TableInformation = "MstUnit",
					FormInformation = "MstUnitListView",
					ActionInformation = "Add Unit",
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
