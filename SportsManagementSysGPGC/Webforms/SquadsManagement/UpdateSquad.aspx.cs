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
    public partial class UpdateSquad : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                var db = new SportsDb();

                var regedEvents = db.Events.ToList();

                events.DataSource = regedEvents;
                events.DataValueField = "EventId";
                events.DataTextField = "Name";

                events.DataBind();

                try
                {
                    int id = int.Parse(Request.QueryString["id"]);

                    Squad sqd = db.Squads.Where(sq => sq.SquadId == id).FirstOrDefault();
                    squadName.Text = sqd.Name;

                    sqdIdLabel.Text = sqd.SquadId.ToString();

                    events.SelectedIndex = regedEvents.FindIndex(ev => ev.EventId == sqd.EventId);
                }
                catch (Exception)
                {
                    showAlert(Constants.css_error, "There is some problem.");
                }

            }
        }

        protected void EditSquad(object sender, EventArgs e)
        {
            var db = new SportsDb();

            string title = squadName.Text;
            string sqdId = sqdIdLabel.Text;
            string eventId = events.SelectedValue;

            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(eventId) || string.IsNullOrEmpty(sqdId))
            {
                showAlert(Constants.css_error, "All fields are required");

                return;
            }

            int evId = int.Parse(eventId);
            int sqdIdInt = int.Parse(sqdId);

            Squad sqd = db.Squads.Where(sq => sq.SquadId == sqdIdInt).FirstOrDefault();
            
            if (sqd == null)
            {
                showAlert(Constants.css_error, "Not found.");
                return;
            }

            sqd.Name = title;
            sqd.EventId = evId;

            try
            {
                db.SaveChanges();
                Response.Redirect("~/Webforms/SquadsManagement/ManageSquad.aspx");
            }
            catch (Exception er)
            {
                showAlert(Constants.css_error, "Failed to add squad try again with a different name " + er.Message);
            }

        }

        protected void RemoveSquad(Object sender, EventArgs e)
        {
            string sqdId = sqdIdLabel.Text;

            int sId = int.Parse(sqdId);

            var db = new SportsDb();
            var sq = db.Squads.Where(s => s.SquadId == sId).FirstOrDefault();

            db.Squads.Remove(sq);

            try
            {
                db.SaveChanges();
                Response.Redirect("~/Webforms/SquadsManagement/ManageSquad.aspx");
            }
            catch (Exception er)
            {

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