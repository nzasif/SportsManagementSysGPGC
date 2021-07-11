using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SportsManagementSysGPGC
{
    public partial class Contact : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!User.Identity.IsAuthenticated)
            {
                //Response.Redirect("~/Account/Login.aspx");
            }
        }

        [System.Web.Services.WebMethod]
        public static bool IsLeapYear(int year = 2021)
        {

            return DateTime.IsLeapYear(year);

        }
    }
}