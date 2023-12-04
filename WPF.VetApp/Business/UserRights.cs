using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.VetApp.Data;
using WPF.VetApp.DataAccess;

namespace WPF.VetApp.Business
{
    public class UserRights
    {
        private vetappdbDataContext db = null;
        public UserRights()
        {
            db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
        }
        public bool CanView(int userId, int formId)
        {
            var function = from d in db.MstUserFormFunctions
                           where d.MstUserForm.UserId == userId
                           && d.MstUserForm.FormId == formId
                           && d.FunctionId == 1
                           select d;
            if (function.Any())
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool CanAdd(int userId, int formId)
        {
            var function = from d in db.MstUserFormFunctions
                           where d.MstUserForm.UserId == userId
                           && d.MstUserForm.FormId == formId
                           && d.FunctionId == 2
                           select d;
            if (function.Any())
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool CanEdit(int userId, int formId)
        {
            var function = from d in db.MstUserFormFunctions
                           where d.MstUserForm.UserId == userId
                           && d.MstUserForm.FormId == formId
                           && d.FunctionId == 3
                           select d;
            if (function.Any())
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool CanDelete(int userId, int formId)
        {
            var function = from d in db.MstUserFormFunctions
                           where d.MstUserForm.UserId == userId
                           && d.MstUserForm.FormId == formId
                           && d.FunctionId == 4
                           select d;
            if (function.Any())
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool CanSave(int userId, int formId)
        {
            var function = from d in db.MstUserFormFunctions
                           where d.MstUserForm.UserId == userId
                           && d.MstUserForm.FormId == formId
                           && d.FunctionId == 5
                           select d;
            if (function.Any())
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool CanLock(int userId, int formId)
        {
            var function = from d in db.MstUserFormFunctions
                           where d.MstUserForm.UserId == userId
                           && d.MstUserForm.FormId == formId
                           && d.FunctionId == 6
                           select d;
            if (function.Any())
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool CanUnlock(int userId, int formId)
        {
            var function = from d in db.MstUserFormFunctions
                           where d.MstUserForm.UserId == userId
                           && d.MstUserForm.FormId == formId
                           && d.FunctionId == 7
                           select d;
            if (function.Any())
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool CanPrint(int userId, int formId)
        {
            var function = from d in db.MstUserFormFunctions
                           where d.MstUserForm.UserId == userId
                           && d.MstUserForm.FormId == formId
                           && d.FunctionId ==8
                           select d;
            if (function.Any())
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool CanEditLine(int userId, int formId)
        {
            var function = from d in db.MstUserFormFunctions
                           where d.MstUserForm.UserId == userId
                           && d.MstUserForm.FormId == formId
                           && d.FunctionId == 9
                           select d;
            if (function.Any())
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool CanAddLine(int userId, int formId)
        {
            var function = from d in db.MstUserFormFunctions
                           where d.MstUserForm.UserId == userId
                           && d.MstUserForm.FormId == formId
                           && d.FunctionId == 10
                           select d;
            if (function.Any())
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool CanDeleteLine(int userId, int formId)
        {
            var function = from d in db.MstUserFormFunctions
                           where d.MstUserForm.UserId == userId
                           && d.MstUserForm.FormId == formId
                           && d.FunctionId == 11
                           select d;
            if (function.Any())
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public int GetFormId(string formName)
        {
            var form = (from d in db.SysForms
                        where d.FormName == formName
                        select d).Single();

            if (form != null)
            {
                return form.Id;
            }
            else
            {
                return 0;
            }
        }
    }
}
