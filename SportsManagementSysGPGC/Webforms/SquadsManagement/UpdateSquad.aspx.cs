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
            success_msg.Visible = false;
            error_msg.Visible = false;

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
                    error_msg.Visible = true;
                    error_msg.Text = "There is some problem.";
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
                error_msg.Visible = true;
                error_msg.Text = "All fields are required";

                return;
            }

            int evId = int.Parse(eventId);
            int sqdIdInt = int.Parse(sqdId);

            Squad sqd = db.Squads.Where(sq => sq.SquadId == sqdIdInt).FirstOrDefault();
            
            if (sqd == null)
            {
                error_msg.Visible = true;
                error_msg.Text = "Squad is not found.";

                return;
            }

            sqd.Name = title;
            sqd.EventId = evId;
            
            db.SaveChanges();

            Response.Redirect("~/Webforms/SquadsManagement/ManageSquad.aspx");
        }

        protected void RemoveSquad(Object sender, EventArgs e)
        {
            string sqdId = sqdIdLabel.Text;

            int sId = int.Parse(sqdId);

            var db = new SportsDb();
            var sq = db.Squads.Where(s => s.SquadId == sId).FirstOrDefault();

            db.Squads.Remove(sq);
            db.SaveChanges();

            Response.Redirect("~/Webforms/SquadsManagement/ManageSquad.aspx");
        }
    }
}