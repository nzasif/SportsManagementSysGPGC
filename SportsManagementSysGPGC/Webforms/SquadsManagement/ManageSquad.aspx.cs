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

            error_msg.Visible = false;
            success_msg.Visible = false;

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
            }

            try
            {
                var valueCollection = Request.QueryString;

                if (valueCollection.Count > 0)
                {
                    int id = int.Parse(valueCollection["mId"]);

                    SquadMember squadMember = db.SquadMembers.Where(sm => sm.SquadMemberId == id).FirstOrDefault();

                    if (squadMember != null)
                    {
                        db.SquadMembers.Remove(squadMember);
                        db.SaveChanges();
                    }

                    // repopulate repeater
                    populateMembersRepeater(squadId);
                }
            }
            catch (Exception)
            {

            }
        }

        // find squad members
        protected void FindSquad(Object sender, EventArgs e)
        {
            // take the selected squad from dropdown
            string sqId = squadList.SelectedValue;

            if (string.IsNullOrEmpty(sqId))
            {
                // not found
                return;
            }

            int squadId = int.Parse(sqId);

            populateMembersRepeater(squadId);

        }

        // add player to squad...
        // or add SquadMember
        protected void AddPlayer(Object sender, EventArgs e)
        {
            string pId = playerList.SelectedValue;
            string sqId = squadList.SelectedValue;

            if (string.IsNullOrEmpty(sqId) || string.IsNullOrEmpty(pId))
            {
                error_msg.Visible = true;
                error_msg.Text = "Data is not valid";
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

            db.SaveChanges();

            populateMembersRepeater(squadId);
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
    }
}