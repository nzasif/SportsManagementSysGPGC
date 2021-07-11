using SportsManagementSysGPGC.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SportsManagementSysGPGC.utils;

namespace SportsManagementSysGPGC
{
    public partial class AddSquad : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            success_msg.Visible = false;
            error_msg.Visible = false;

            if(!Page.IsPostBack)
            {
                var db = new SportsDb();

                var regedEvents = db.Events.ToList();

                events.DataSource = regedEvents;
                events.DataValueField = "EventId";
                events.DataTextField = "Name";

                events.DataBind();
            }
        }

        protected void InsertSquad(object sender, EventArgs e)
        {
            var db = new SportsDb();

            string title = squadName.Text;
            string eventId = events.SelectedValue;

            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(eventId))
            {
                error_msg.Visible = true;
                error_msg.Text = "All fields are required";

                return;
            }

            int evId = int.Parse(eventId);

            db.Squads.Add(new Squad
            {
                Name = title,
                EventId = evId
            });

            db.SaveChanges();

            success_msg.Visible = true;
            success_msg.Text = "Inserted successfully";

            squadName.Text = "Enter Name...";
        }
    }
}