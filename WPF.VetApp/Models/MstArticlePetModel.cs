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
    public class MstArticlePetModel: ViewModelBase
	{
		private int id;
		private int customerId;
		private string petName;
		private string species;
		private string breed;
		private DateTime? dateOfBirth;
		private string gender;
		private bool isLocked;
		private int createdById;
		private string createdByUsername;
		private DateTime createdDateTime;
		private int updatedById;
		private string updatedByUsername;
		private DateTime updatedDateTime;
		private MstArticlePetModel selectedArticlePet;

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
		public int CustomerId
		{
			get
			{
				return customerId;
			}
			set
			{
				customerId = value;
				OnPropertyChanged("CustomerId");
			}
		}
		public string PetName
		{
			get
			{
				return petName;
			}
			set
			{
				petName = value;
				OnPropertyChanged("PetName");
			}
		}
		public string Species
		{
			get
			{
				return species;
			}
			set
			{
				species = value;
				OnPropertyChanged("Species");
			}
		}
		public string Breed
		{
			get
			{
				return breed;
			}
			set
			{
				breed = value;
				OnPropertyChanged("Breed");
			}
		}
		public DateTime? DateOfBirth
		{
			get
			{
				return dateOfBirth;
			}
			set
			{
				dateOfBirth = value;
				OnPropertyChanged("DateOfBirth");
			}
		}
		public string Gender
		{
			get
			{
				return gender;
			}
			set
			{
				gender = value;
				OnPropertyChanged("Gender");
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
				return updatedDateTime;
			}
			set
			{
				updatedDateTime = value;
				OnPropertyChanged("UpdatedDateTime");
			}
		}
		public MstArticlePetModel SelectedArticlePet
		{
			get
			{
				return selectedArticlePet;
			}
			set
			{
				selectedArticlePet = value;
				OnPropertyChanged("SelectedArticlePet");
			}
		}

		private ObservableCollection<MstArticlePetModel> articlePetRecords;
		public ObservableCollection<MstArticlePetModel> ArticlePetRecords
		{
			get
			{
				return articlePetRecords;
			}
			set
			{
				articlePetRecords = value;
				OnPropertyChanged("ArticlePetRecords");
			}
		}
		private ObservableCollection<MstGenderModel> genders;
		public ObservableCollection<MstGenderModel> Genders
		{
			get
			{
				return genders;
			}
			set
			{
				genders = value;
				OnPropertyChanged("Genders");
			}
		}
		private void ArticlePetModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			OnPropertyChanged("ArticlePetRecords");
		}
	}
}
