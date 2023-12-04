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
		public MstUserFormFunctionModel Get(int id)
		{
			var record = from d in db.MstUserFormFunctions
						where d.Id == id
						select new MstUserFormFunctionModel
						{
							Id = d.Id,
							UserFormId = d.UserFormId,
							FunctionId = d.FunctionId,
							Function = d.MstFunction.UserFunction
						};

			return record.Single();
		}
		public List<MstUserFormFunctionModel> GetAll(int id)
		{
			var records = from d in db.MstUserFormFunctions
						  where d.UserFormId == id
						  select new MstUserFormFunctionModel
						   {
							   Id = d.Id,
							   UserFormId = d.UserFormId,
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
					UserFormId = record.UserFormId,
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
				record.UserFormId = data.UserFormId;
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
