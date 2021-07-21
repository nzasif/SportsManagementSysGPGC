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
    public partial class AddEvent : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!Page.IsPostBack)
            {
                eventTypes.DataSource = ViewModels.GameTypes;
                eventTypes.DataBind();
            }

        }

        protected void InsertEvent(object sender, EventArgs e)
        {
            alertBox.Visible = false;

            var db = new SportsDb();

            string name = eventName.Text;
            string venu = venue.Text;
            string type = eventTypes.SelectedValue;
            string sDate = startdatemask.Text;
            string eDate = enddatemask.Text;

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

            if (startdate == tempDate || enddate == tempDate || startdate < DateTime.Now.Date)
            {
                showAlert(Constants.css_error, "Date is not valid.");
                return;
            }

            if (enddate < startdate)
            {
                showAlert(Constants.css_error, "Start date is less than End date.");
                return;
            }

            db.Events.Add(new Event
            {
                Name = name,
                Venue = venu,
                Type = type,
                StartDate = startdate,
                EndDate = enddate
            });

            try
            {
                db.SaveChanges();
                showAlert(Constants.css_success, "Added successfully.");
            }
            catch (Exception er)
            {
                showAlert(Constants.css_error, er.Message + " check if event is not duplicated.");

                return;
            }

            
            eventName.Text = "Enter Name...";
            venue.Text = "Enter Name...";
            eventTypes.SelectedValue = "";
            startdatemask.Text = "";
            enddatemask.Text = "";
        }

        private void showAlert(string css, string msg)
        {
            alertBox.Visible = true;

            alertBox.CssClass = css;

            status_msg.Text = msg;
        }
    }
}