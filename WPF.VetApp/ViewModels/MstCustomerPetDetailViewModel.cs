using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using WPF.VetApp.DataAccess;
using WPF.VetApp.Models;

namespace WPF.VetApp.ViewModels
{
    public class MstCustomerPetDetailViewModel : ViewModelBase
    {
        private ICommand editCommand;
        private ICommand saveCommand;
        private MstCustomerPetRepository petrepository;
        private SysCurrentRepository syscurrentrepository;
		public MstArticlePetModel ArticlePetModel { get; set; }
		private bool canSave;
		private bool canEdit;
		private bool enableInputs;
		private string createdBy;
		private string updatedBy;
		private string companyName;
		private string programVersion;
		public int _id;
		public int _customerId;
		public DateTime DefaulDate = DateTime.Now;
		public bool CanSave
		{
			get
			{
				return canSave;
			}
			set
			{
				canSave = value;
				OnPropertyChanged("CanSave");
			}
		}
		public bool CanEdit
		{
			get
			{
				return canEdit;
			}
			set
			{
				canEdit = value;
				OnPropertyChanged("CanEdit");
			}
		}
		public bool EnableInputs
		{
			get
			{
				return enableInputs;
			}
			set
			{
				enableInputs = value;
				OnPropertyChanged("EnableInputs");
			}
		}
		public string CreatedBy
		{
			get
			{
				return createdBy;
			}
			set
			{
				createdBy = value;
				OnPropertyChanged("CreatedBy");
			}
		}
		public string UpdatedBy
		{
			get
			{
				return updatedBy;
			}
			set
			{
				updatedBy = value;
				OnPropertyChanged("UpdatedBy");
			}
		}
		public string CompanyName
		{
			get
			{
				return companyName;
			}
			set
			{
				companyName = value;
				OnPropertyChanged("CompanyName");
			}
		}
		public string ProgramVersion
		{
			get
			{
				return programVersion;
			}
			set
			{
				programVersion = value;
				OnPropertyChanged("ProgramVersion");
			}
		}
		public ICommand EditCommand
		{
			get
			{
				if (editCommand == null)
					editCommand = new RelayCommand(param => Unlock(), null);

				return editCommand;
			}
		}
		public ICommand SaveCommand
		{
			get
			{
				if (saveCommand == null)
					saveCommand = new RelayCommand(param => Lock(), null);

				return saveCommand;
			}
		}

		public MstCustomerPetDetailViewModel(int id, int customerId)
		{
			_id = id;
			_customerId = customerId;
			petrepository = new MstCustomerPetRepository();
			syscurrentrepository = new SysCurrentRepository();
			ArticlePetModel = new MstArticlePetModel();
			if (_id != 0)
			{
				GetArticlePet(_id);
			}
			GetGenderList();
			LockControls();
			SetCurrent();
		}
		public void GetArticlePet(int id)
		{
			var edit = petrepository.Get(id);
			ArticlePetModel = new MstArticlePetModel();
			ArticlePetModel.Id = edit.Id;
			ArticlePetModel.CustomerId = edit.CustomerId;
			ArticlePetModel.PetName = edit.PetName;
			ArticlePetModel.Species = edit.Species;
			ArticlePetModel.Breed = edit.Breed;
			ArticlePetModel.DateOfBirth = edit.DateOfBirth;
			ArticlePetModel.Gender = edit.Gender;
			ArticlePetModel.IsLocked = edit.IsLocked;
			ArticlePetModel.CreatedById = edit.CreatedById;
			ArticlePetModel.CreatedByUsername = edit.CreatedByUsername;
			ArticlePetModel.CreatedDateTime = edit.CreatedDateTime;
			ArticlePetModel.UpdatedById = edit.UpdatedById;
			ArticlePetModel.UpdatedByUsername = edit.UpdatedByUsername;
			ArticlePetModel.UpdatedDateTime = edit.UpdatedDateTime;
			CreatedBy = SetCreatedBy();
			UpdatedBy = SetUpdatedBy();
		}
		public void GetGenderList()
        {
			ArticlePetModel.Genders = new ObservableCollection<MstGenderModel>();
			ArticlePetModel.Genders.Add(new MstGenderModel() { Gender = "Male"});
			ArticlePetModel.Genders.Add(new MstGenderModel() { Gender = "Female"});
        }
		public void LockControls()
		{
			if (ArticlePetModel.IsLocked == true)
			{
				CanSave = false;
				CanEdit = true;
				EnableInputs = false;
			}
			else
			{
				CanSave = true;
				CanEdit = false;
				EnableInputs = true;
			}
		}
		private void Unlock()
		{
			ArticlePetModel.IsLocked = false;
			ArticlePetModel.UpdatedById = syscurrentrepository.GetCurrentSettings().CurrentUserId;
			ArticlePetModel.UpdatedByUsername = syscurrentrepository.GetCurrentSettings().CurrentUserName;
			ArticlePetModel.UpdatedDateTime = DateTime.Now;
			CreatedBy = SetCreatedBy();
			UpdatedBy = SetUpdatedBy();
			petrepository.UpdateIsLocked(ArticlePetModel.Id);
			LockControls();
		}
		private void Lock()
		{
			if (_id != 0)
			{
				if (ArticlePetModel.PetName != null
				  && ArticlePetModel.Species != null
				  && ArticlePetModel.Breed != null
				  && ArticlePetModel.DateOfBirth != null
				  && ArticlePetModel.Gender != null)
                {
					ArticlePetModel.IsLocked = true;
					ArticlePetModel.UpdatedById = syscurrentrepository.GetCurrentSettings().CurrentUserId;
					ArticlePetModel.UpdatedByUsername = syscurrentrepository.GetCurrentSettings().CurrentUserName;
					ArticlePetModel.UpdatedDateTime = DateTime.Now;
					CreatedBy = SetCreatedBy();
					UpdatedBy = SetUpdatedBy();
					petrepository.UpdateRecord(ArticlePetModel);
					LockControls();
				}
                else
                {
					MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
				}
			}
			else
			{
				if (ArticlePetModel.PetName != null
				  && ArticlePetModel.Species != null
				  && ArticlePetModel.Breed != null
				  && ArticlePetModel.DateOfBirth != null
				  && ArticlePetModel.Gender != null)
                {
					ArticlePetModel.CustomerId = _customerId;
					ArticlePetModel.IsLocked = true;
					ArticlePetModel.CreatedById = syscurrentrepository.GetCurrentSettings().CurrentUserId;
					ArticlePetModel.CreatedByUsername = syscurrentrepository.GetCurrentSettings().CurrentUserName;
					ArticlePetModel.CreatedDateTime = DateTime.Now;
					ArticlePetModel.UpdatedById = syscurrentrepository.GetCurrentSettings().CurrentUserId;
					ArticlePetModel.UpdatedByUsername = syscurrentrepository.GetCurrentSettings().CurrentUserName;
					ArticlePetModel.UpdatedDateTime = DateTime.Now;
					CreatedBy = SetCreatedBy();
					UpdatedBy = SetUpdatedBy();
					petrepository.AddRecord(ArticlePetModel);
					LockControls();
				}
                else
                {
					MessageBox.Show("Please fill in all fields!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
				}
			}
		}
		public string SetCreatedBy()
		{
			return "Created by :  " + ArticlePetModel.CreatedByUsername + "  " + ArticlePetModel.CreatedDateTime;
		}
		public string SetUpdatedBy()
		{
			return "Updated by :  " + ArticlePetModel.UpdatedByUsername + "  " + ArticlePetModel.UpdatedDateTime;
		}
		public void SetCurrent()
		{
			CompanyName = syscurrentrepository.GetCurrentSettings().CompanyName;
			ProgramVersion = syscurrentrepository.GetCurrentSettings().ProgramVersion;
		}
	}
}
