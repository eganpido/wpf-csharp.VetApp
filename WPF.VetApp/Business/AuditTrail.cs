using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class AuditTrail
    {
        private vetappdbDataContext db = null;
		public AuditTrail()
		{
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public List<SysAuditTrailModel> GetAll()
		{
			var records = from d in db.SysAuditTrails
						  select new SysAuditTrailModel
						  {
							  Id = d.Id,
							  UserId = d.UserId,
							  Username = d.MstUser.UserName,
							  AuditDateTime = d.AuditDate,
							  TableInformation = d.TableInformation,
							  FormInformation = d.FormInformation,
							  ActionInformation = d.ActionInformation,
							  PreviousRecordInformation = d.PreviousRecordInformation,
							  NewRecordInformation = d.NewRecordInformation
						  };
			return records.ToList();
		}
		public List<SysAuditTrailModel> GetAllFilter(string filter)
		{
			var records = from d in db.SysAuditTrails
						  select new SysAuditTrailModel
						  {
							  Id = d.Id,
							  UserId = d.UserId,
							  Username = d.MstUser.UserName,
							  AuditDateTime = d.AuditDate,
							  TableInformation = d.TableInformation,
							  FormInformation = d.FormInformation,
							  ActionInformation = d.ActionInformation,
							  PreviousRecordInformation = d.PreviousRecordInformation,
							  NewRecordInformation = d.NewRecordInformation
						  };
			return records.Where(d => d.Username.ToUpper().Contains(filter.ToUpper()) || d.FormInformation.ToUpper().Contains(filter.ToUpper()) || d.ActionInformation.ToUpper().Contains(filter.ToUpper())).ToList();
		}
		public void AddRecord(SysAuditTrailModel record)
		{
			if (record != null)
			{
				SysAuditTrail newRecord = new SysAuditTrail()
				{
					UserId = record.UserId,
					AuditDate = record.AuditDateTime,
					TableInformation = record.TableInformation,
					FormInformation = record.FormInformation,
					ActionInformation = record.ActionInformation,
					PreviousRecordInformation = record.PreviousRecordInformation,
					NewRecordInformation = record.NewRecordInformation
				};
				db.SysAuditTrails.InsertOnSubmit(newRecord);
				db.SubmitChanges();
			}
		}
		// =================
		// Get Object String
		// =================
		public string GetObjectString<T>(T obj)
		{
			String json = "";

			var properties = obj.GetType().GetProperties().Where(p => p.PropertyType.IsSerializable == true);
			if (properties.Any())
			{
				dynamic flexible = new ExpandoObject();
				var dictionary = (IDictionary<string, object>)flexible;

				foreach (PropertyInfo property in properties)
				{
					dictionary.Add(property.Name, property.GetValue(obj));
				}

				var serialized = JsonConvert.SerializeObject(dictionary);

				json = serialized;
			}

			return json;
		}
	}
}
