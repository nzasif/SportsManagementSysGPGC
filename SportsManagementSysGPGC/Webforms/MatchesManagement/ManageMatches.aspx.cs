using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SportsManagementSysGPGC.Database;
using SportsManagementSysGPGC.Models;
using SportsManagementSysGPGC.utils;

namespace SportsManagementSysGPGC.Webforms.MatchesManagement
{
    public partial class ManageMatches : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack)
            {
                return;
            }

            //// prepare lists
            //typeFilterList.DataSource = ViewModels.GameTypes;
            //typeFilterList.DataBind();

            //// prepare lists2
            //typeFilterList2.DataSource = ViewModels.GameTypes;
            //typeFilterList2.DataBind();

            var db = new SportsDb();

            var valueCollection = Request.QueryString;

            try
            {
                int evId = int.Parse(valueCollection["evId"]);

                // for unplayed matches
                var matchesList = db.Matches.Where(m1 => m1.EventId == evId && m1.Status == null).OrderBy(m => m.Date).ToList();
                Repeater1.DataSource = matchesList;
                Repeater1.DataBind();

                // for played matches
                Repeater2.DataSource = db.Matches.Where(m2 => m2.EventId == evId && m2.Status != null).OrderBy(m => m.Date).ToList();
                Repeater2.DataBind();

                // use in filter methods
                eventId.Text = evId.ToString();

                if (matchesList.Count > 0)
                {
                    eventTitle.Text = matchesList[0].Event.Name + " Schedule.";
                }
                else
                {
                    eventTitle.Text = "No matches scheduled yet...";
                }
            }
            catch (Exception)
            {
                Response.Redirect("~/Webforms/EventsManagement/ManageEvents.aspx");
                return;
            }
        }

        // not played matches
        protected void FilterByDateType1(object sender, EventArgs e)
        {
            var db = new SportsDb();

            string date = matchDate.Text;
            //string gameType = typeFilterList.SelectedValue;

            // hidden label
            string evId = eventId.Text;

            int evIdInt = -1;

            if (!string.IsNullOrEmpty(evId))
            {
                evIdInt = int.Parse(evId);
            }

            if (string.IsNullOrEmpty(date))
            {
                Repeater1.DataSource = db.Matches.Where(m1 => m1.EventId == evIdInt && m1.Status == null).OrderBy(m => m.Date).ToList();
                Repeater1.DataBind();

                return;
            }

            // as date is not null
            DateTime d = Helper.parseDate(date);

            // if reach here then filter  by date
            Repeater1.DataSource = db.Matches.Where(
                m1 => m1.EventId == evIdInt && m1.Date == d && m1.Status == null).OrderBy(m => m.Date).ToList();
            Repeater1.DataBind();

        }

        // Played matches
        protected void FilterByDateType2(object sender, EventArgs e)
        {
            var db = new SportsDb();

            string date = matchDate2.Text;

            // hidden label
            string evId = eventId.Text;

            int evIdInt = -1;

            if (!string.IsNullOrEmpty(evId))
            {
                evIdInt = int.Parse(evId);
            }
            //string gameType = typeFilterList2.SelectedValue;

            if (string.IsNullOrEmpty(date))
            {
                Repeater2.DataSource = db.Matches.Where(m1 => m1.EventId == evIdInt && m1.Status != null).OrderBy(m => m.Date).ToList();
                Repeater2.DataBind();

                return;
            }

            DateTime d = Helper.parseDate(date);

            // if reach here then filter by both
            Repeater1.DataSource = db.Matches.Where(
                m1 => m1.EventId == evIdInt && m1.Date == d && m1.Status != null).OrderBy(m => m.Date).ToList();
            Repeater1.DataBind();
        }
    }
}