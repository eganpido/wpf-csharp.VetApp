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
    public class SysFormModel : ViewModelBase
    {
		private int id;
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

        private void FormModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            OnPropertyChanged("Forms");
        }
	}
}
