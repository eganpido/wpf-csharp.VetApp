using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class MstFunctionRepository
    {
        private vetappdbDataContext db = null;
		public MstFunctionRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public MstFunctionModel Get(int id)
		{
			var record = from d in db.MstFunctions
						 where d.Id == id
						 select new MstFunctionModel
						 {
							 Id = d.Id,
							 UserFunction = d.UserFunction,
						 };
			return record.Single();
		}
		public List<MstFunctionModel> GetAll()
		{
			var records = from d in db.MstFunctions
						  select new MstFunctionModel
						  {
							  Id = d.Id,
							  UserFunction = d.UserFunction,
						  };
			return records.ToList();
		}
	}
}
