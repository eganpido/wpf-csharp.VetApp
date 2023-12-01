using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class MstUserRepository
    {
        private vetappdbDataContext db = null;
        public MstUserRepository()
        {
			db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
		}
		public MstUserModel GetUser(string username, string password)
		{
			var user = from d in db.MstUsers
						  where d.UserName == username
						  && d.Password == password
						  select new MstUserModel
						  {
							  Id = d.Id,
							  Username = d.UserName,
							  Password = d.Password,
							  FullName = d.FullName,
							  IsLocked = d.IsLocked,
							  CreatedById = d.CreatedById,
							  CreatedDateTime = d.CreatedDateTime,
							  UpdatedById = d.UpdatedById,
							  UpdatedDateTime = d.UpdatedDateTime
						  };
            if (user.Any())
            {
				return user.Single();

			}
            else
            {
				return null;
            }
		}
		public MstUserModel Get(int id)
		{
			var users = from d in db.MstUsers
						where d.Id == id
						select new MstUserModel
						{
							Id = d.Id,
							Username = d.UserName,
							Password = d.Password,
							FullName = d.FullName,
							IsLocked = d.IsLocked,
							CreatedById = d.CreatedById,
							CreatedByUsername = d.MstUser1.UserName,
							CreatedDateTime = d.CreatedDateTime,
							UpdatedById = d.UpdatedById,
							UpdatedByUsername = d.MstUser2.UserName,
							UpdatedDateTime = d.UpdatedDateTime
						};

			return users.Single();
		}
		public List<MstUserModel> GetAll()
		{
			var users = from d in db.MstUsers
						   select new MstUserModel
						   {
							   Id = d.Id,
							   Username = d.UserName,
							   Password = d.Password,
							   FullName = d.FullName,
							   IsLocked = d.IsLocked,
							   CreatedById = d.CreatedById,
							   CreatedByUsername = d.MstUser1.UserName,
							   CreatedDateTime = d.CreatedDateTime,
							   UpdatedById = d.UpdatedById,
							   UpdatedByUsername = d.MstUser2.UserName,
							   UpdatedDateTime = d.UpdatedDateTime
						   };

			return users.ToList();
		}
		public List<MstUserModel> GetAllFilter(string filter)
		{
			var records = from d in db.MstUsers
						  select new MstUserModel
						  {
							  Id = d.Id,
							  Username = d.UserName,
							  Password = d.Password,
							  FullName = d.FullName,
							  IsLocked = d.IsLocked,
							  CreatedById = d.CreatedById,
							  CreatedByUsername = d.MstUser1.UserName,
							  CreatedDateTime = d.CreatedDateTime,
							  UpdatedById = d.UpdatedById,
							  UpdatedByUsername = d.MstUser2.UserName,
							  UpdatedDateTime = d.UpdatedDateTime
						  };
			return records.Where(d => d.Username.ToUpper().Contains(filter.ToUpper()) || d.FullName.ToUpper().Contains(filter.ToUpper())).ToList();
		}
		public List<MstBranchModel> GetBranches()
		{
			var branches = from d in db.MstBranches
						select new MstBranchModel
						{
							Id = d.Id,
							CompanyId = d.CompanyId,
							BranchCode = d.BranchCode,
							Branch = d.Branch,
							Address = d.Address,
							ContactNumber = d.ContactNumber,
							IsLocked = d.IsLocked,
							CreatedById = d.CreatedById,
							CreatedDateTime = d.CreatedDateTime,
							UpdatedById = d.UpdatedById,
							UpdatedDateTime = d.UpdatedDateTime
						};

			return branches.ToList();
		}
		public int AddRecord(MstUserModel record)
		{
			SysCurrentRepository sysCurrentRepository = new SysCurrentRepository();
			if (record != null)
			{
				MstUser newRecord = new MstUser()
				{
					UserName = record.Username,
					Password = record.Password,
					FullName = record.FullName,
					IsLocked = record.IsLocked,
					CreatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					CreatedDateTime = DateTime.Now,
					UpdatedById = sysCurrentRepository.GetCurrentSettings().CurrentUserId,
					UpdatedDateTime = DateTime.Now,
				};
				db.MstUsers.InsertOnSubmit(newRecord);
				db.SubmitChanges();
				return newRecord.Id;
			}
			else
			{
				return 0;
			}
		}
		public void UpdateRecord(MstUserModel data)
		{
			var record = (from d in db.MstUsers where d.Id == data.Id select d).Single();
			if (record != null)
			{
				record.UserName = data.Username;
				record.Password = data.Password;
				record.FullName = data.FullName;
				record.IsLocked = true;
				record.UpdatedById = data.UpdatedById;
				record.UpdatedDateTime = DateTime.Now;
				db.SubmitChanges();
			}
		}
		public void UpdateIsLocked(int id)
		{
			var record = (from d in db.MstUsers where d.Id == id select d).Single();
			if (record != null)
			{
				if (record.IsLocked == true)
				{
					record.IsLocked = false;
				}
				else
				{
					record.IsLocked = true;
				}
				db.SubmitChanges();
			}
		}
		public void DeleteRecord(int id)
		{
			var record = (from d in db.MstUsers where d.Id == id select d).Single();
			if (record != null)
			{
				db.MstUsers.DeleteOnSubmit(record);
				db.SubmitChanges();
			}
		}
	}
}
