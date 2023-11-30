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
    public class MstFunctionModel : ViewModelBase
    {
		private int id;
		private string userFunction;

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
		public string UserFunction
		{
			get
			{
				return userFunction;
			}
			set
			{
				userFunction = value;
				OnPropertyChanged("UserFunction");
			}
		}
		private ObservableCollection<MstFunctionModel> functions;
		public ObservableCollection<MstFunctionModel> Functions
		{
			get
			{
				return functions;
			}
			set
			{
				functions = value;
				OnPropertyChanged("Functions");
            }
        }

        private void FunctionModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            OnPropertyChanged("Functions");
        }
	}
}
