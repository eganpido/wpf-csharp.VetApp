using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using WPF.VetApp.Data;

namespace WPF.VetApp.DataAccess
{
    public class SysCurrentRepository
    {
        private vetappdbDataContext db = null;
        public SysCurrentRepository()
        {
            db = new vetappdbDataContext(SysConnectionStringRepository.GetConnectionString());
        }
        public string path = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), @"Settings/SysCurrent.json");

        public Models.SysCurrentModel GetCurrentSettings()
        {
            string json;
            using (StreamReader trmRead = new StreamReader(path)) { json = trmRead.ReadToEnd(); }

            JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
            Models.SysCurrentModel sysCurrentModel = javaScriptSerializer.Deserialize<Models.SysCurrentModel>(json);

            return sysCurrentModel;
        }
        // ===============================
        // Update Current Settings - Login
        // ===============================
        public void UpdateCurrentSettingsLogin(int currentUserId, string userName, int branchId)
        {
            var currentSettings = GetCurrentSettings();

            var branch = (from d in db.MstBranches.Where(a => a.Id == branchId) select d).Single();
            var company = (from d in db.MstCompanies.Where(a => a.Id == branch.CompanyId) select d).Single();

            Models.SysCurrentModel newCurrentModel = new Models.SysCurrentModel()
            {
                CompanyName = currentSettings.CompanyName,
                SupportContactNumber = currentSettings.SupportContactNumber,
                ProgramVersion = currentSettings.ProgramVersion,
                CurrentUserId = currentUserId,
                CurrentUserName = userName,
                CurrentBranchId = branchId,
                CurrentBranchName = branch.Branch,
                CurrentCompanyId = company.Id,
                CurrentCompanyName = company.Company
            };

            String newJson = new JavaScriptSerializer().Serialize(newCurrentModel);
            File.WriteAllText(path, newJson);
        }
    }
}
