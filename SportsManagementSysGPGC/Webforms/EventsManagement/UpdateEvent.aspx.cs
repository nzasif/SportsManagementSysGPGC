using SportsManagementSysGPGC.Database;
using SportsManagementSysGPGC.utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SportsManagementSysGPGC
{
    public partial class UpdateEvent : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            success_msg.Visible = false;
            error_msg.Visible = false;

            if(!Page.IsPostBack)
            {
                eventTypes.DataSource = ViewModels.GameTypes;
                eventTypes.DataBind();

                var db = new SportsDb();

                try
                {
                    int id = int.Parse(Request.QueryString["id"]);

                    Event evnt = db.Events.Where(ev => ev.EventId == id).FirstOrDefault();

                    eventName.Text = evnt.Name;
                    venue.Text = evnt.Venue;
                    startdatemask.Text = evnt.StartDate.ToShortDateString();
                    enddatemask.Text = evnt.EndDate.ToShortDateString();
                    result.Text = evnt.Results;

                    eventTypes.SelectedValue = evnt.Type;

                    eventIdLabel.Text = id.ToString();

                }
                catch (Exception)
                {
                    error_msg.Visible = true;
                    error_msg.Text = "There is some problem.";
                }
            }
        }

        protected void EditEvent(object sender, EventArgs e)
        {
            var db = new SportsDb();

            string name = eventName.Text;
            string venu = venue.Text;
            string type = eventTypes.SelectedValue;
            string sDate = startdatemask.Text;
            string eDate = enddatemask.Text;
            string eResult = result.Text;

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(venu) 
                || string.IsNullOrEmpty(sDate) || string.IsNullOrEmpty(eDate) ||
                string.IsNullOrEmpty(type))
            {
                error_msg.Visible = true;
                error_msg.Text = "All fields are required";

                return;
            }

            DateTime startdate = Helper.parseDate(sDate);
            DateTime enddate = Helper.parseDate(eDate);

            if (startdate == DateTime.Now.Date || enddate == DateTime.Now.Date)
            {
                error_msg.Visible = true;
                error_msg.Text = "Date is not in valid formate";

                return;
            }

            int id = int.Parse(eventIdLabel.Text);

            Event ev = db.Events.Where(evv => evv.EventId == id).FirstOrDefault();

            if (ev == null)
            {
                error_msg.Visible = true;
                error_msg.Text = "Event is not found.";

                return;
            }
            ev.Name = name;
            ev.Venue = venu;
            ev.Type = type;
            ev.EndDate = enddate;
            ev.StartDate = startdate;
            ev.Results = eResult;

            db.SaveChanges();

            Response.Redirect("~/Webforms/EventsManagement/ManageEvents.aspx");
        }
    }
}