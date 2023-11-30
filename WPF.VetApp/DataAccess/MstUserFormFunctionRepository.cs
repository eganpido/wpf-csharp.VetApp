using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class MstUserFormFunctionRepository
    {
        private vetappdbDataContext db = null;
        public MstUserFormFunctionRepository()
        {
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public MstUserFormFunctionModel Get(int id, int userId, int formId)
		{
			var record = from d in db.MstUserFormFunctions
						where d.Id == id
						&& d.UserId == userId
						&& d.FormId == formId
						select new MstUserFormFunctionModel
						{
							Id = d.Id,
							UserId = d.UserId,
							FormId = d.FormId,
							FunctionId = d.FunctionId,
							Function = d.MstFunction.UserFunction
						};

			return record.Single();
		}
		public List<MstUserFormFunctionModel> GetAll(int userId, int formId)
		{
			var records = from d in db.MstUserFormFunctions
						  where d.UserId == userId
						  && d.FormId == formId
						   select new MstUserFormFunctionModel
						   {
							   Id = d.Id,
							   UserId = d.UserId,
							   FormId = d.FormId,
							   FunctionId = d.FunctionId,
							   Function = d.MstFunction.UserFunction
						   };

			return records.ToList();
		}
		public int AddRecord(MstUserFormFunctionModel record)
		{
			if (record != null)
			{
				MstUserFormFunction newRecord = new MstUserFormFunction()
				{
					UserId = record.UserId,
					FormId = record.FormId,
					FunctionId = record.FunctionId
				};
				db.MstUserFormFunctions.InsertOnSubmit(newRecord);
				db.SubmitChanges();
				return newRecord.Id;
			}
			else
			{
				return 0;
			}
		}
		public void UpdateRecord(MstUserFormFunctionModel data)
		{
			var record = (from d in db.MstUserFormFunctions where d.Id == data.Id select d).Single();
			if (record != null)
			{
				record.UserId = data.UserId;
				record.FormId = data.FormId;
				record.FunctionId = data.FunctionId;
				db.SubmitChanges();
			}
		}
		public void DeleteRecord(int id)
		{
			var record = (from d in db.MstUserFormFunctions where d.Id == id select d).Single();
			if (record != null)
			{
				db.MstUserFormFunctions.DeleteOnSubmit(record);
				db.SubmitChanges();
			}
		}
	}
}
