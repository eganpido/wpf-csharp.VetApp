using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using WPF.VetApp.Models;

namespace WPF.VetApp.DataAccess
{
    public class SysConnectionStringRepository
    {
        public static string GetConnectionString()
        {
            string path = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), @"Settings/SysConnectionString.json");

            string json;
            using (StreamReader trmRead = new StreamReader(path)) { json = trmRead.ReadToEnd(); }

            JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
            SysConnectionStringModel sysConnectionStringModel = javaScriptSerializer.Deserialize<SysConnectionStringModel>(json);

            string connectionString = "Data Source=" + sysConnectionStringModel.DataSource
                + ";Initial Catalog=" + sysConnectionStringModel.InitialCatalog
                + ";Persist Security Info=True;User ID=" + sysConnectionStringModel.UserId
                + ";Password=" + sysConnectionStringModel.Password;

            return connectionString;
        }
    }
}
