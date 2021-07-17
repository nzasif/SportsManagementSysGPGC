using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SportsManagementSysGPGC.Database;
using SportsManagementSysGPGC.utils;

namespace SportsManagementSysGPGC
{
    public partial class ManageSquad : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack)
            {
                return;
            }

            var db = new SportsDb();

            var sqList = db.Squads.ToList();

            squadList.DataSource = sqList;
            squadList.DataTextField = "Name";
            squadList.DataValueField = "SquadId";

            squadList.DataBind();

            playerList.DataSource = (from p in db.Players where p.IsRemoved == false select (new PlayersDropDownList
            {
                PlayerId = p.PlayerId,
                TextViewField = p.FullName + " s/o " + p.FatherName + " ( " + p.TeamName + " player)"  
            })).ToList();

            playerList.DataTextField = "TextViewField";
            playerList.DataValueField = "PlayerId";

            playerList.DataBind();

            int squadId = -1;

            // 
            // by default show members of first squad in the list
            if (sqList.Count != 0)
            {
                squadId = sqList[0].SquadId;
                populateMembersRepeater(squadId);
            }
        }

        // find squad members
        protected void FindSquad(Object sender, EventArgs e)
        {
            alertBox.Visible = false;

            // take the selected squad from dropdown
            string sqId = squadList.SelectedValue;

            if (string.IsNullOrEmpty(sqId))
            {
                showAlert(Constants.css_error, "Could not found, try again.");
                return;
            }

            int squadId = int.Parse(sqId);

            populateMembersRepeater(squadId);

        }

        // add player to squad...
        // or add SquadMember
        protected void AddPlayer(Object sender, EventArgs e)
        {
            alertBox.Visible = false;

            string pId = playerList.SelectedValue;
            string sqId = squadList.SelectedValue;

            if (string.IsNullOrEmpty(sqId) || string.IsNullOrEmpty(pId))
            {
                showAlert(Constants.css_error, "Data is not valid");
                return;
            }

            int squadId = int.Parse(sqId);
            int playerId = int.Parse(pId);

            var db = new SportsDb();

            db.SquadMembers.Add(new SquadMember
            {
                SquadId = squadId,
                PlayerId = playerId
            });

            try
            {
                db.SaveChanges();
            }
            catch (Exception er)
            {
                showAlert(Constants.css_error, "Failed to add to squad.. player may already exist.");
            }

            populateMembersRepeater(squadId);
        }

        protected void RemoveFromSquad(object sender, EventArgs e)
        {
            alertBox.Visible = false;

            string sId = (sender as Button).CommandArgument;
            int id = int.Parse(sId);

            var db = new SportsDb();
            var sm = db.SquadMembers.Where(smm => smm.SquadMemberId == id).FirstOrDefault();

            try
            {
                db.SquadMembers.Remove(sm);
                db.SaveChanges();
            }
            catch (Exception er)
            {
                showAlert(Constants.css_error, "Failed to delete");
            }

            populateMembersRepeater(sm.SquadId);
        }

        private void populateMembersRepeater(int sqdId)
        {
            var db = new SportsDb();

            var mlist = db.SquadMembers.Where(sm => sm.SquadId == sqdId).ToList();

            SquadMembersRepeater.DataSource = mlist;
            SquadMembersRepeater.DataBind();

            if (mlist.Count > 0)
            {
                int eId = mlist[0].Squad.EventId;
                var evnt = db.Events.Where(ev => ev.EventId == eId).FirstOrDefault();

                squadEventName.Text = evnt.Name;
                squadNameLabel.Text = mlist[0].Squad.Name;
            }

            // set squad update link
            squadUpdateLink.NavigateUrl = "~/Webforms/SquadsManagement/UpdateSquad.aspx?id=" + sqdId;
        }

        private void showAlert(string css, string msg)
        {
            alertBox.Visible = true;
            alertBox.CssClass = css;
            status_msg.Text = msg;
        }
    }
}