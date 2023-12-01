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
    public class MstUserFormFunctionModel : ViewModelBase
    {
		private int id;
		private int userId;
		private int formId;
		private int functionId;
		private string function;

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
		public int FunctionId
		{
			get
			{
				return functionId;
			}
			set
			{
				functionId = value;
				OnPropertyChanged("FunctionId");
			}
		}
		public string Function
		{
			get
			{
				return function;
			}
			set
			{
				function = value;
				OnPropertyChanged("Function");
			}
		}
		private MstUserFormFunctionModel selectedFunction;
		public MstUserFormFunctionModel SelectedFunction
		{
			get
			{
				return selectedFunction;
			}
			set
			{
				selectedFunction = value;
				OnPropertyChanged("SelectedFunction");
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
		private ObservableCollection<MstUserFormFunctionModel> userFormFunctions;
		public ObservableCollection<MstUserFormFunctionModel> UserFormFunctions
		{
			get
			{
				return userFormFunctions;
			}
			set
			{
				userFormFunctions = value;
				OnPropertyChanged("UserFormFunctions");
            }
        }

        private void UserFormFunctionModels_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            OnPropertyChanged("UserFormFunctions");
        }
	}
}
