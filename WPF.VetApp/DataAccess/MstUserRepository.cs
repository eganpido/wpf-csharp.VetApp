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
							  UserName = d.UserName,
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
							UserName = d.UserName,
							Password = d.Password,
							FullName = d.FullName,
							IsLocked = d.IsLocked,
							CreatedById = d.CreatedById,
							CreatedDateTime = d.CreatedDateTime,
							UpdatedById = d.UpdatedById,
							UpdatedDateTime = d.UpdatedDateTime
						};

			return users.Single();
		}
		public List<MstUserModel> GetAllUsers()
		{
			var users = from d in db.MstUsers
						   select new MstUserModel
						   {
							   Id = d.Id,
							   UserName = d.UserName,
							   Password = d.Password,
							   FullName = d.FullName,
							   IsLocked = d.IsLocked,
							   CreatedById = d.CreatedById,
							   CreatedDateTime = d.CreatedDateTime,
							   UpdatedById = d.UpdatedById,
							   UpdatedDateTime = d.UpdatedDateTime
						   };

			return users.ToList();
		}
		public List<MstBranchModel> GetAllBranch()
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
	}
}
