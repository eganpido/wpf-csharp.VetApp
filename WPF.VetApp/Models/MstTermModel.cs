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
    public class MstTermModel : ViewModelBase
    {
		private int id;
		private string term;
		private int numberOfDays;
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
		public int NumberOfDays
		{
			get
			{
				return numberOfDays;
			}
			set
			{
				numberOfDays = value;
				OnPropertyChanged("NumberOfDays");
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
		private MstTermModel selectedTerm;
		public MstTermModel SelectedTerm
		{
			get
			{
				return selectedTerm;
			}
			set
			{
				selectedTerm = value;
				OnPropertyChanged("SelectedTerm");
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

		private void TermModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("Terms");
		}
	}
}
