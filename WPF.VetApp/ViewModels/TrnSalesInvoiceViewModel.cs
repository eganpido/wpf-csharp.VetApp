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
using WPF.VetApp.Reports;
using WPF.VetApp.Views;

namespace WPF.VetApp.ViewModels
{
    public class TrnSalesInvoiceViewModel : ViewModelBase
    {
		private string textfilter;
		private int _vrId;
		private int _customerId;
		private string companyName;
		private string programVersion;
		private TrnSalesInvoiceListView trnSalesInvoiceListView;
		private TrnSalesInvoiceRepository salesInvoiceRepository;
		private SysCurrentRepository sysCurrentRepository;
		private ICommand selectionChangedCommand;
		private ICommand editCommand;
		private ICommand addCommand;
		private ICommand deleteCommand;
		private ICommand printCommand;
		public TrnSalesInvoiceModel InvoiceModel { get; set; }
		public TrnSalesInvoiceViewModel(int vrId, int customerId, TrnSalesInvoiceListView salesInvoiceListView)
		{
			_vrId = vrId;
			_customerId = customerId;
			trnSalesInvoiceListView = salesInvoiceListView;
			salesInvoiceRepository = new TrnSalesInvoiceRepository();
			sysCurrentRepository = new SysCurrentRepository();
			InvoiceModel = new TrnSalesInvoiceModel();
			YesNoDialog = (msg, caption) => MessageBox.Show(msg, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
			GetSalesInvoiceList(TextFilter);
			SetCurrent();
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
				GetSalesInvoiceList(TextFilter);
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
		public ICommand SelectionChangedCommand
		{
			get
			{
				if (selectionChangedCommand == null)
					selectionChangedCommand = new RelayCommand(param => GetSelectedInvoice((int)param), null);

				return selectionChangedCommand;
			}
		}
		public ICommand EditCommand
		{
			get
			{
				if (editCommand == null)
					editCommand = new RelayCommand(param => ViewSelectedInvoice((int)param), null);

				return editCommand;
			}
		}
		public ICommand DeleteCommand
		{
			get
			{
				if (deleteCommand == null)
					deleteCommand = new RelayCommand(param => DeleteSelectedInvoice((int)param), null);

				return deleteCommand;
			}
		}
		public ICommand AddCommand
		{
			get
			{
				if (addCommand == null)
					addCommand = new RelayCommand(param => ViewAddInvoice(), null);

				return addCommand;
			}
		}
		public ICommand PrintCommand
		{
			get
			{
				if (printCommand == null)
					printCommand = new RelayCommand(param => Print(), null);

				return printCommand;
			}
		}
		public void GetSalesInvoiceList(string filter)
		{
			InvoiceModel.Invoices = new ObservableCollection<TrnSalesInvoiceModel>();
			if (filter != null)
			{
				salesInvoiceRepository.GetAllFilter(filter, _vrId).ForEach(data => InvoiceModel.Invoices.Add(new TrnSalesInvoiceModel()
				{
					Id = data.Id,
					VRId = data.VRId,
					BranchId = data.BranchId,
					BranchName = data.BranchName,
					SINumber = data.SINumber,
					SIDate = data.SIDate,
					VetRecordNumber = data.VetRecordNumber,
					CustomerId = data.CustomerId,
					Customer = data.Customer,
					TermId = data.TermId,
					DocumentReference = data.DocumentReference,
					ManualSINumber = data.ManualSINumber,
					Remarks = data.Remarks,
					Amount = data.Amount,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
					CreatedDateTime = data.CreatedDateTime,
					UpdatedById = data.UpdatedById,
					UpdatedDateTime = data.UpdatedDateTime
				}));
			}
			else
			{
				salesInvoiceRepository.GetAll(_vrId).ForEach(data => InvoiceModel.Invoices.Add(new TrnSalesInvoiceModel()
				{
					Id = data.Id,
					VRId = data.VRId,
					BranchId = data.BranchId,
					BranchName = data.BranchName,
					SINumber = data.SINumber,
					SIDate = data.SIDate,
					VetRecordNumber = data.VetRecordNumber,
					CustomerId = data.CustomerId,
					Customer = data.Customer,
					TermId = data.TermId,
					DocumentReference = data.DocumentReference,
					ManualSINumber = data.ManualSINumber,
					Remarks = data.Remarks,
					Amount = data.Amount,
					IsLocked = data.IsLocked,
					CreatedById = data.CreatedById,
					CreatedDateTime = data.CreatedDateTime,
					UpdatedById = data.UpdatedById,
					UpdatedDateTime = data.UpdatedDateTime
				}));
			}
		}
		public void GetSelectedInvoice(int id)
		{
			var selected = salesInvoiceRepository.Get(id);
			InvoiceModel.SelectedInvoiceRecord = new TrnSalesInvoiceModel();
			InvoiceModel.SelectedInvoiceRecord.Id = selected.Id;
			InvoiceModel.SelectedInvoiceRecord.VRId = selected.VRId;
			InvoiceModel.SelectedInvoiceRecord.BranchId = selected.BranchId;
			InvoiceModel.SelectedInvoiceRecord.BranchName = selected.BranchName;
			InvoiceModel.SelectedInvoiceRecord.SINumber = selected.SINumber;
			InvoiceModel.SelectedInvoiceRecord.SIDate = selected.SIDate;
			InvoiceModel.SelectedInvoiceRecord.VetRecordNumber = selected.VetRecordNumber;
			InvoiceModel.SelectedInvoiceRecord.CustomerId = selected.CustomerId;
			InvoiceModel.SelectedInvoiceRecord.Customer = selected.Customer;
			InvoiceModel.SelectedInvoiceRecord.TermId = selected.TermId;
			InvoiceModel.SelectedInvoiceRecord.DocumentReference = selected.DocumentReference;
			InvoiceModel.SelectedInvoiceRecord.ManualSINumber = selected.ManualSINumber;
			InvoiceModel.SelectedInvoiceRecord.Remarks = selected.Remarks;
			InvoiceModel.SelectedInvoiceRecord.Amount = selected.Amount;
			InvoiceModel.SelectedInvoiceRecord.IsLocked = selected.IsLocked;
			InvoiceModel.SelectedInvoiceRecord.CreatedById = selected.CreatedById;
			InvoiceModel.SelectedInvoiceRecord.CreatedByUsername = selected.CreatedByUsername;
			InvoiceModel.SelectedInvoiceRecord.CreatedDateTime = selected.CreatedDateTime;
			InvoiceModel.SelectedInvoiceRecord.UpdatedById = selected.UpdatedById;
			InvoiceModel.SelectedInvoiceRecord.UpdatedByUsername = selected.UpdatedByUsername;
			InvoiceModel.SelectedInvoiceRecord.UpdatedDateTime = selected.UpdatedDateTime;
		}
		private void ViewSelectedInvoice(int id)
		{
			TrnSalesInvoiceDetailView trnSalesInvoiceDetailView = new TrnSalesInvoiceDetailView(id, InvoiceModel.SelectedInvoiceRecord.CustomerId, InvoiceModel.SelectedInvoiceRecord.VRId);
			trnSalesInvoiceDetailView.Closed += (ss, ee) =>
			{
				GetSalesInvoiceList(TextFilter);
				InvoiceModel.SelectedInvoiceRecord = null;
			};
			trnSalesInvoiceDetailView.Show();
		}
		private void DeleteSelectedInvoice(int id)
		{
			if (YesNoDialog("Delete record?", "Delete"))
			{
				if (InvoiceModel.SelectedInvoiceRecord.IsLocked == false)
				{
					salesInvoiceRepository.DeleteRecord(id);
					GetSalesInvoiceList(TextFilter);
					InvoiceModel.SelectedInvoiceRecord = null;
				}
				else
				{
					MessageBox.Show("Cannot proceed! Please unlock first before deleting.", "Delete", MessageBoxButton.OK, MessageBoxImage.Error);
				}
			}
		}
		private void ViewAddInvoice()
		{
			TrnSalesInvoiceDetailView trnSalesInvoiceDetailView = new TrnSalesInvoiceDetailView(0, _customerId, _vrId);
			trnSalesInvoiceDetailView.Closed += (ss, ee) =>
			{
				GetSalesInvoiceList(TextFilter);
				InvoiceModel.SelectedInvoiceRecord = null;
			};
			trnSalesInvoiceDetailView.Show();
		}
		public void SetCurrent()
		{
			CompanyName = sysCurrentRepository.GetCurrentSettings().CompanyName;
			ProgramVersion = sysCurrentRepository.GetCurrentSettings().ProgramVersion;
		}
		private void Print()
		{
			TrnSalesDetailReport trnSalesDetailReport = new TrnSalesDetailReport();
			trnSalesDetailReport.Owner = trnSalesInvoiceListView;
			trnSalesDetailReport.ShowDialog();
		}
	}
}
