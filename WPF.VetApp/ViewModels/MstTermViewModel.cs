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
    public class MstTermViewModel: ViewModelBase
    {
		public int formId;
		public bool proceed;
		public UserRights userRights;
		private string currentUser;
		private string currentBranch;
		private string textfilter;
		private MstTermRepository termRepository;
		private SysCurrentRepository sysCurrentRepository;
		private ICommand selectionChangedCommand;
		private ICommand editCommand;
		private ICommand addCommand;
		private ICommand deleteCommand;
		AuditTrail auditTrail;
		public MstTermModel TermModel { get; set; }
		public MstTermViewModel()
		{
			userRights = new UserRights();
			formId = userRights.GetFormId("MstTermListView");
			termRepository = new MstTermRepository();
			sysCurrentRepository = new SysCurrentRepository();
			TermModel = new MstTermModel();
			YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
			GetTermList(TextFilter);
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
				GetTermList(TextFilter);
			}
		}
		public ICommand SelectionChangedCommand
		{
			get
			{
				if (selectionChangedCommand == null)
					selectionChangedCommand = new RelayCommand(param => GetSelectedTerm((int)param), null);

				return selectionChangedCommand;
			}
		}
		public ICommand EditCommand
		{
			get
			{
				if (editCommand == null)
					editCommand = new RelayCommand(param => ViewSelectedTerm((int)param), null);

				return editCommand;
			}
		}
		public ICommand DeleteCommand
		{
			get
			{
				if (deleteCommand == null)
					deleteCommand = new RelayCommand(param => DeleteSelectedTerm((int)param), null);

				return deleteCommand;
			}
		}
		public ICommand AddCommand
		{
			get
			{
				if (addCommand == null)
					addCommand = new RelayCommand(param => ViewAddTerm(), null);

				return addCommand;
			}
		}
		public void GetTermList(string filter)
		{
			TermModel.Terms = new ObservableCollection<MstTermModel>();
			if (filter != null)
			{
				termRepository.GetAllFilter(filter).ForEach(data => TermModel.Terms.Add(new MstTermModel()
				{
					Id = data.Id,
					Term = data.Term,
					NumberOfDays = data.NumberOfDays,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
					CreatedDateTime = data.CreatedDateTime,
					UpdatedById = data.UpdatedById,
					UpdatedDateTime = data.UpdatedDateTime
				}));
			}
			else
			{
				termRepository.GetAll().ForEach(data => TermModel.Terms.Add(new MstTermModel()
				{
					Id = data.Id,
					Term = data.Term,
					NumberOfDays = data.NumberOfDays,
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
		public void GetSelectedTerm(int id)
		{
			var selected = termRepository.Get(id);
			TermModel.SelectedTerm = new MstTermModel();
			TermModel.SelectedTerm.Id = selected.Id;
			TermModel.SelectedTerm.Term = selected.Term;
			TermModel.SelectedTerm.NumberOfDays = selected.NumberOfDays;
			TermModel.SelectedTerm.IsLocked = selected.IsLocked;
			TermModel.SelectedTerm.CreatedById = selected.CreatedById;
			TermModel.SelectedTerm.CreatedByUsername = selected.CreatedByUsername;
			TermModel.SelectedTerm.CreatedDateTime = selected.CreatedDateTime;
			TermModel.SelectedTerm.UpdatedById = selected.UpdatedById;
			TermModel.SelectedTerm.UpdatedByUsername = selected.UpdatedByUsername;
			TermModel.SelectedTerm.UpdatedDateTime = selected.UpdatedDateTime;
		}
		private void ViewSelectedTerm(int id)
		{
			proceed = userRights.CanEdit(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstTermDetailView mstTermDetailView = new MstTermDetailView(id);
				mstTermDetailView.Closed += (ss, ee) =>
				{
					GetTermList(TextFilter);
					TermModel.SelectedTerm = null;
				};
				mstTermDetailView.ShowDialog();
			}
			else
			{
				MessageBox.Show("Cannot proceed. No sufficient rights!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}
		private void DeleteSelectedTerm(int id)
		{
			proceed = userRights.CanDelete(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				if (YesNoDialog("Delete record?", "Delete"))
				{
					if (TermModel.SelectedTerm.IsLocked == false)
					{
						termRepository.DeleteRecord(id);
						GetTermList(TextFilter);

						string oldRecord = auditTrail.GetObjectString(TermModel.SelectedTerm);
						SysAuditTrailModel auditEntity = new SysAuditTrailModel
						{
							UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
							Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
							AuditDateTime = DateTime.Now,
							TableInformation = "MstTerm",
							FormInformation = "MstTermListView",
							ActionInformation = "Delete Term",
							PreviousRecordInformation = oldRecord,
							NewRecordInformation = "NA",
						};
						auditTrail.AddRecord(auditEntity);

						TermModel.SelectedTerm = null;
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
		private void ViewAddTerm()
		{
			proceed = userRights.CanAdd(sysCurrentRepository.GetCurrentSettings().CurrentUserId, formId);
			if (proceed)
			{
				MstTermDetailView mstTermDetailView = new MstTermDetailView(0);
				mstTermDetailView.Closed += (ss, ee) =>
				{
					GetTermList(TextFilter);
					TermModel.SelectedTerm = null;
				};
				mstTermDetailView.ShowDialog();

				string oldRecord = auditTrail.GetObjectString(TermModel.SelectedTerm);
				SysAuditTrailModel auditEntity = new SysAuditTrailModel
				{
					UserId = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					Username = sysCurrentRepository.GetCurrentSettings().CurrentUserName,
					AuditDateTime = DateTime.Now,
					TableInformation = "MstTerm",
					FormInformation = "MstTermListView",
					ActionInformation = "Add Term",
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
