using SportsManagementSysGPGC.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SportsManagementSysGPGC.utils;

namespace SportsManagementSysGPGC.SquadsManagement
{
    public partial class AddSquad : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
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
                showAlert(Constants.css_error, "All fields are required");
                return;
            }

            int evId = int.Parse(eventId);

            db.Squads.Add(new Squad
            {
                Name = title,
                EventId = evId
            });

            try
            {
                db.SaveChanges();
                showAlert(Constants.css_success, "Squad added successfully.");
                squadName.Text = "Enter Name...";
            }
            catch (Exception er)
            {
                showAlert(Constants.css_error, "Failed to add squad try again with a different name " + er.Message);
            }
        }

        private void showAlert(string css, string msg)
        {
            alertBox.Visible = true;
            alertBox.CssClass = css;
            status_msg.Text = msg;
        }
    }
}