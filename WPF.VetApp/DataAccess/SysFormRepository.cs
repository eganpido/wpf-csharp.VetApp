using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class SysFormRepository
    {
        private vetappdbDataContext db = null;
		public SysFormRepository()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public List<SysFormModel> GetAll()
		{
			var records = from d in db.SysForms
						  select new SysFormModel
						  {
							  Id = d.Id,
							  FormName = d.FormName,
							  FormDescription = d.FormDescription
						  };
			return records.ToList();
		}
	}
}
