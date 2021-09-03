using SportsManagementSysGPGC.Database;
using SportsManagementSysGPGC.utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SportsManagementSysGPGC.MatchesManagement
{
    public partial class UpdateMatch : System.Web.UI.Page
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
                    matchDate.Text = match.Date.ToString("dd/MM/yyyy");
                    matchTime.Text = match.Time;
                    matchTypes.SelectedValue = match.Type;
                    result.Text = match.Results;
                    opponentTeam.Text = match.Opponent;

                    // use in update and delete methods
                    matchIdLabel.Text = match.MatchId.ToString();
                }
                catch (Exception)
                {
                    showAlert(Constants.css_error, "There is some problem.");
                }
            }
        }

        protected void EditMatch(object sender, EventArgs e)
        {
            status_msg.Visible = false;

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

            if (matchDateParsed == new DateTime(1, 1, 1) || matchDateParsed < DateTime.Now.Date)
            {
                showAlert(Constants.css_error, "Date is not valid.");
                return;
            }

            int eId = int.Parse(eventId);
            int matchId = int.Parse(matchIdLabel.Text);

            Match match = db.Matches.Where(m => m.MatchId == matchId).FirstOrDefault();

            if (match == null)
            {
                showAlert(Constants.css_error, "Match not found.");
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
            status_msg.Visible = false;

            var db = new SportsDb();

            if (matchIdLabel.Text == "")
            {
                showAlert(Constants.css_error, "Could not delete the match, Id is null");
                return;
            }

            int id = int.Parse(matchIdLabel.Text);

            var match = db.Matches.Where(mt => mt.MatchId == id).FirstOrDefault();

            if (match == null)
            {
                showAlert(Constants.css_error, "Match not found.");
                return;
            }

            db.Matches.Remove(match);
            db.SaveChanges();

            Response.Redirect("~/Webforms/MatchesManagement/ManageMatches.aspx?evId=" + match.EventId.ToString());
        }

        private void showAlert(string css, string msg)
        {
            alertBox.Visible = true;

            alertBox.CssClass = css;

            status_msg.Text = msg;
        }
    }
}
