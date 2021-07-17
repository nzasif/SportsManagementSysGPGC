using SportsManagementSysGPGC.Database;
using SportsManagementSysGPGC.utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SportsManagementSysGPGC.Webforms.MatchesManagement
{
    public partial class ScheduleMatches : System.Web.UI.Page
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

                matchTypes.DataSource = ViewModels.GameTypes;
                matchTypes.DataBind();
            }
        }

        protected void InsertMatch(object sender, EventArgs e)
        {
            alertBox.Visible = false;

            var db = new SportsDb();

            string matchType = matchTypes.SelectedValue;
            string venu = matchVenue.Text;
            string eventId = events.SelectedValue;
            string mDate = matchDate.Text;
            string mTime = matchTime.Text;
            string op = opponentTeam.Text;

            if (string.IsNullOrEmpty(matchType) || string.IsNullOrEmpty(venu) 
                || string.IsNullOrEmpty(mDate) || string.IsNullOrEmpty(eventId) ||
                string.IsNullOrEmpty(mTime) || string.IsNullOrEmpty(op))
            {
                showAlert(Constants.css_error, "All fields are required");
                return;
            }

            DateTime matchDateParsed = Helper.parseDate(mDate);

            if (matchDateParsed == new DateTime(1,1,1) || matchDateParsed < DateTime.Now.Date)
            {
                showAlert(Constants.css_error, "Date is not valid.");
                return;
            }

            int eId = int.Parse(eventId);

            db.Matches.Add(new Match
            {
                EventId = eId,
                Type = matchType,
                Time = mTime,
                Venue = venu,
                Opponent = op,
                Date = matchDateParsed.Date
            });

            try
            {
                db.SaveChanges();

                showAlert(Constants.css_success, "Successfully scheduled.");
            }
            catch (Exception er)
            {
                showAlert(Constants.css_error, er.Message);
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