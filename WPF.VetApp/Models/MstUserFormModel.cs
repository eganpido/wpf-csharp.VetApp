using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.ViewModels;

namespace WPF.VetApp.Models
{
    public class MstUserFormModel : ViewModelBase
    {
		private int id;
		private int userId;
		private int formId;
		private string formName;
		private string formDescription;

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
		public int UserId
		{
			get
			{
				return userId;
			}
			set
			{
				userId = value;
				OnPropertyChanged("UserId");
			}
		}
		public int FormId
		{
			get
			{
				return formId;
			}
			set
			{
				formId = value;
				OnPropertyChanged("FormId");
			}
		}
		public string FormName
		{
			get
			{
				return formName;
			}
			set
			{
				formName = value;
				OnPropertyChanged("FormName");
			}
		}
		public string FormDescription
		{
			get
			{
				return formDescription;
			}
			set
			{
				formDescription = value;
				OnPropertyChanged("FormDescription");
			}
		}
		private MstUserFormModel selectedForm;
		public MstUserFormModel SelectedForm
		{
			get
			{
				return selectedForm;
			}
			set
			{
				selectedForm = value;
				OnPropertyChanged("SelectedForm");
			}
		}
		private ObservableCollection<MstUserFormModel> userForms;
		public ObservableCollection<MstUserFormModel> UserForms
		{
			get
			{
				return userForms;
			}
			set
			{
				userForms = value;
				OnPropertyChanged("UserForms");
            }
        }
		private ObservableCollection<SysFormModel> forms;
		public ObservableCollection<SysFormModel> Forms
		{
			get
			{
				return forms;
			}
			set
			{
				forms = value;
				OnPropertyChanged("Forms");
			}
		}

		private void UserFormModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            OnPropertyChanged("UserForms");
        }
	}
}
