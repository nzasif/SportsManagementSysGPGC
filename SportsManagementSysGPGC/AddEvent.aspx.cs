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
            success_msg.Visible = false;
            error_msg.Visible = false;

            if(!Page.IsPostBack)
            {
                eventTypes.DataSource = ViewModels.GameTypes;
                eventTypes.DataBind();
            }

        }

        protected void InsertEvent(object sender, EventArgs e)
        {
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
                error_msg.Visible = true;
                error_msg.Text = "All fields are required";

                return;
            }

            DateTime startdate = Helper.parseDate(sDate);
            DateTime enddate = Helper.parseDate(eDate);

            if (startdate == DateTime.Now.Date || enddate == DateTime.Now)
            {
                error_msg.Visible = true;
                error_msg.Text = "Date is not in valid formate";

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

            db.SaveChanges();

            success_msg.Visible = true;
            success_msg.Text = "Inserted successfully";

            eventName.Text = "Enter Name...";
            venue.Text = "Enter Name...";
            eventTypes.SelectedValue = "";
            startdatemask.Text = "";
            enddatemask.Text = "";
        }
    }
}