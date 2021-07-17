using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SportsManagementSysGPGC.Database;

namespace SportsManagementSysGPGC
{
    public partial class ManageEvents : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var db = new SportsDb();

            try
            {
                var valueCollection = Request.QueryString;

                if (valueCollection.Count > 0)
                {
                    int id = int.Parse(valueCollection["id"]);

                    Event evt = db.Events.Where(ev => ev.EventId == id).FirstOrDefault();

                    if (evt != null)
                    {
                        db.Events.Remove(evt);
                        db.SaveChanges();
                    }
                    
                }
            }
            catch (Exception)
            {

            }

            Repeater1.DataSource = db.Events.OrderBy(ev => ev.StartDate).ToList();

            Repeater1.DataBind();

        }
    }
}