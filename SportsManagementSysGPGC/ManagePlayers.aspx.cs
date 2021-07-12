using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SportsManagementSysGPGC.Database;
using SportsManagementSysGPGC.utils;

namespace SportsManagementSysGPGC
{
    public partial class ManagePlayers : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            error_msg.Visible = false;
            success_msg.Visible = false;

            if (Page.IsPostBack)
            {
                return;
            }

            teamList1.DataSource = ViewModels.GameTypes;
            teamList1.DataBind();

            teamList2.DataSource = ViewModels.GameTypes;
            teamList2.DataBind();

            try
            {
                var valueCollection = Request.QueryString;

                if (valueCollection.Count > 0)
                {
                    var db = new SportsDb();

                    int id = int.Parse(valueCollection["id"]);

                    Player player = db.Players.Where(p => p.PlayerId == id).FirstOrDefault();

                    player.IsRemoved = true;
                    player.LeavingDate = DateTime.Now.Date;

                    db.SaveChanges();
                }
            }
            catch (Exception)
            {

            }
        }

        // find squad members
        protected void FindTeam(Object sender, EventArgs e)
        {
            // take the selected squad from dropdown
            string teamName = teamList2.SelectedValue;
            
            if (string.IsNullOrEmpty(teamName))
            {
                // not found
                return;
            }

            populateRepeater(teamName);
        }

        // add player to squad...
        // or add SquadMember
        protected void AddPlayer(Object sender, EventArgs e)
        {
            string teamName = teamList1.SelectedValue;
            string pname = playerName.Text;
            string fname = fatherName.Text;
            string cont = contact.Text;
            string dob = dobTextBox.Text;
            string position = pPosition.Text;
            string pClass = pclass.Text;

            if (string.IsNullOrEmpty(teamName) || string.IsNullOrEmpty(pname) || string.IsNullOrEmpty(fname)
                 || string.IsNullOrEmpty(cont) || string.IsNullOrEmpty(dob) || string.IsNullOrEmpty(position)
                  || string.IsNullOrEmpty(pClass) || string.IsNullOrEmpty(pClass))
            {
                error_msg.Text = "All fields are required.";
                error_msg.Visible = true;
                return;
            }

            string fileName = null;

            if (playerImg.HasFile)
            {
                //fileName = Path.GetFileName(playerImg.PostedFile.FileName);

                fileName = "Content/imgs/" + Guid.NewGuid().ToString() + playerImg.FileName;

                playerImg.SaveAs(Server.MapPath( "~/" + fileName ));

                FileUpLoadValidator.Visible = false;
            }

            var db = new SportsDb();
            DateTime d = Helper.parseDate(dob);

            db.Players.Add(new Player
            {
                FullName = pname,
                FatherName = fname,
                Contact = cont,
                Class = pClass,
                Position = position,
                DOB = d,
                JoiningDate = DateTime.Now.Date,
                TeamName = teamName,
                ImgUrl = fileName,
                IsRemoved = false,
                LeavingDate = DateTime.Now.Date
            });

            try
            {
                db.SaveChanges();

            } catch(Exception er)
            {
                error_msg.Visible = true;
                error_msg.Text = er.Message;
            }

            populateRepeater();
        }

        private void populateRepeater(string teamName = null)
        {
            var db = new SportsDb();

            if (teamName != null)
            {
                PlayersRepeater.DataSource = db.Players.Where(p => p.TeamName == teamName).ToList();
            }
            else
            {
                PlayersRepeater.DataSource = db.Players.ToList();
            }

            PlayersRepeater.DataBind();

        }
    }
}