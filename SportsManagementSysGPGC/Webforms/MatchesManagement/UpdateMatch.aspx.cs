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
    public partial class UpdateMatch : System.Web.UI.Page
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

                matchTypes.DataSource = ViewModels.GameTypes;
                matchTypes.DataBind();

                matchStatus.DataSource = ViewModels.MatchStatus;
                matchStatus.DataBind();

                try
                {
                    int id = int.Parse(Request.QueryString["id"]);

                    Match match = db.Matches.Where(m => m.MatchId == id).FirstOrDefault();

                    int evIndex = regedEvents.FindIndex(ev => ev.EventId == match.EventId);

                    events.SelectedIndex = evIndex;

                    matchStatus.SelectedValue = match.Status;

                    matchVenue.Text = match.Venue;
                    matchDate.Text = match.Date.ToShortDateString();
                    matchTime.Text = match.Time;
                    matchTypes.SelectedValue = match.Type;
                    result.Text = match.Results;
                    opponentTeam.Text = match.Opponent;

                    // use in update and delete methods
                    matchIdLabel.Text = match.MatchId.ToString();
                }
                catch (Exception)
                {
                    error_msg.Visible = true;
                    error_msg.Text = "There is some problem.";
                }
            }
        }

        protected void EditMatch(object sender, EventArgs e)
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
                error_msg.Visible = true;
                error_msg.Text = "All fields are required";

                return;
            }

            DateTime matchDateParsed = Helper.parseDate(mDate);

            if (matchDateParsed == DateTime.Now.Date)
            {
                error_msg.Visible = true;
                error_msg.Text = "Date is not in valid formate";

                return;
            }

            int eId = int.Parse(eventId);
            int matchId = int.Parse(matchIdLabel.Text);

            Match match = db.Matches.Where(m => m.MatchId == matchId).FirstOrDefault();

            if (match == null)
            {
                error_msg.Visible = true;
                error_msg.Text = "Match not found.";

                return;
            }

            match.EventId = eId;
            match.Time = mTime;
            match.Type = matchType;
            match.Venue = venu;
            match.Opponent = op;
            match.Date = matchDateParsed;
            match.Results = result.Text;
            match.Status = (matchStatus.SelectedValue == "") ? null : matchStatus.SelectedValue;

            db.SaveChanges();

            Response.Redirect("~/Webforms/MatchesManagement/ManageMatches.aspx?evId=" + match.EventId.ToString());
        }

        protected void DeleteMatch(Object sender, EventArgs e)
        {
            var db = new SportsDb();

            if (matchIdLabel.Text == "")
            {
                error_msg.Visible = true;
                error_msg.Text = "Could not delete the match, Id is null";

                return;
            }

            int id = int.Parse(matchIdLabel.Text);

            var match = db.Matches.Where(mt => mt.MatchId == id).FirstOrDefault();

            if (match == null)
            {
                error_msg.Visible = true;
                error_msg.Text = "Match not found.";

                return;
            }

            db.Matches.Remove(match);
            db.SaveChanges();

            Response.Redirect("~/Webforms/MatchesManagement/ManageMatches.aspx?evId=" + match.EventId.ToString());
        }
    }
}
