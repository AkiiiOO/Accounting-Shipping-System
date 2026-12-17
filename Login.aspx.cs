using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.Services;


namespace new_project
{
    public partial class Login : System.Web.UI.Page
    {
        private static SqlConnection GetDatabase()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["newprojectConnection"].ConnectionString;
            return new SqlConnection(connectionString);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.HttpMethod == "POST")
            {
                string username = Request.Form["username"];
                string password = Request.Form["password"];
            }
        }
    }
}
