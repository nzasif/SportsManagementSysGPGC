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
    public partial class ScheduleMatches : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            success_msg2.Visible = false;
            error_msg2.Visible = false;
            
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
                error_msg2.Visible = true;
                error_msg2.Text = "All fields are required";

                return;
            }

            DateTime matchDateParsed = Helper.parseDate(mDate);

            if (matchDateParsed == DateTime.Now.Date)
            {
                error_msg2.Visible = true;
                error_msg2.Text = "Date is not in valid formate";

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

            db.SaveChanges();

            success_msg2.Visible = true;
            success_msg2.Text = "Successfully scheduled.";
        }

    }
}