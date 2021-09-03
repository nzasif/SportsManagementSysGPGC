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
                    startdatemask.Text = evnt.StartDate.ToString("dd/MM/yyyy");
                    enddatemask.Text = evnt.EndDate.ToString("dd/MM/yyyy");
                    result.Text = evnt.Results;

                    eventTypes.SelectedValue = evnt.Type;

                    eventIdLabel.Text = id.ToString();

                }
                catch (Exception)
                {
                    showAlert(Constants.css_error, "Some problem occured.");
                }
            }
        }

        protected void EditEvent(object sender, EventArgs e)
        {
            alertBox.Visible = false;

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
                showAlert(Constants.css_error, "All fields are required");

                return;
            }

            DateTime startdate = Helper.parseDate(sDate);
            DateTime enddate = Helper.parseDate(eDate);

            // when date is not parsed well, then parseDate method return this
            DateTime tempDate = new DateTime(1, 1, 1);

            if (startdate == tempDate || enddate == tempDate)
            {
                showAlert(Constants.css_error, "Date is not in valid formate");

                return;
            }

            if (enddate < startdate)
            {
                showAlert(Constants.css_error, "Start date is less than End date.");
                return;
            }

            int id = int.Parse(eventIdLabel.Text);

            Event ev = db.Events.Where(evv => evv.EventId == id).FirstOrDefault();

            if (ev == null)
            {
                showAlert(Constants.css_error, "Event is not found.");

                return;
            }

            ev.Name = name;
            ev.Venue = venu;
            ev.Type = type;
            ev.EndDate = enddate;
            ev.StartDate = startdate;
            ev.Results = eResult;

            try
            {
                db.SaveChanges();
                Response.Redirect("~/Webforms/EventsManagement/ManageEvents.aspx");
            }
            catch (Exception er)
            {
                showAlert(Constants.css_error, er.Message + " check if event is not duplicated.");
                return;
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