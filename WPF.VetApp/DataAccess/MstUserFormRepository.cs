using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class MstUserFormRepository
    {
        private vetappdbDataContext db = null;
        public MstUserFormRepository()
        {
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public MstUserFormModel Get(int id)
		{
			var users = from d in db.MstUserForms
						where d.Id == id
						select new MstUserFormModel
						{
							Id = d.Id,
							UserId = d.UserId,
							FormId = d.FormId,
							FormName = d.SysForm.FormName,
							FormDescription = d.SysForm.FormDescription
						};

			return users.Single();
		}
		public List<MstUserFormModel> GetAll(int id)
		{
			var users = from d in db.MstUserForms
						where d.UserId == id
						select new MstUserFormModel
						{
							Id = d.Id,
							UserId = d.UserId,
							FormId = d.FormId,
							FormName = d.SysForm.FormName,
							FormDescription = d.SysForm.FormDescription
						};

			return users.ToList();
		}
		public List<MstUserFormModel> GetAllFilter(string filter, int id)
		{
			var records = from d in db.MstUserForms
						  where d.UserId == id
						  select new MstUserFormModel
						  {
							  Id = d.Id,
							  UserId = d.UserId,
							  FormId = d.FormId,
							  FormName = d.SysForm.FormName,
							  FormDescription = d.SysForm.FormDescription
						  };
			return records.Where(d => d.FormDescription.ToUpper().Contains(filter.ToUpper())).ToList();
		}
		public int AddRecord(MstUserFormModel record)
		{
			if (record != null)
			{
				MstUserForm newRecord = new MstUserForm()
				{
					UserId = record.UserId,
					FormId = record.FormId
				};
				db.MstUserForms.InsertOnSubmit(newRecord);
				db.SubmitChanges();
				return newRecord.Id;
			}
			else
			{
				return 0;
			}
		}
		public void UpdateRecord(MstUserFormModel data)
		{
			var record = (from d in db.MstUserForms where d.Id == data.Id select d).Single();
			if (record != null)
			{
				record.UserId = data.UserId;
				record.FormId = data.FormId;
				db.SubmitChanges();
			}
		}
		public void DeleteRecord(int id)
		{
			var record = (from d in db.MstUserForms where d.Id == id select d).Single();
			if (record != null)
			{
				db.MstUserForms.DeleteOnSubmit(record);
				db.SubmitChanges();
			}
		}
	}
}
