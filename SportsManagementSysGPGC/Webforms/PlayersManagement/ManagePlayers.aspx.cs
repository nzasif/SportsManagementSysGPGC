using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SportsManagementSysGPGC.Database;
using SportsManagementSysGPGC.utils;

namespace SportsManagementSysGPGC.Webforms.PlayersManagement
{
    public partial class ManagePlayers : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack)
            {
                return;
            }

            teamList1.DataSource = ViewModels.GameTypes;
            teamList1.DataBind();

            teamList2.DataSource = ViewModels.GameTypes;
            teamList2.DataBind();

            
        }

        // find squad members
        protected void FindTeam(Object sender, EventArgs e)
        {
            alertBox.Visible = false;

            // take the selected squad from dropdown
            string teamName = teamList2.SelectedValue;
            
            if (string.IsNullOrEmpty(teamName))
            {
                showAlert(Constants.css_error, "Not found.");
                return;
            }

            populateRepeater(teamName);
        }

        // add player to squad...
        // or add SquadMember
        protected void AddPlayer(Object sender, EventArgs e)
        {
            alertBox.Visible = false;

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
                showAlert(Constants.css_error, "All fields are required.");
                return;
            }

            string fileName = null;

            if (playerImg.HasFile)
            {
                //fileName = Path.GetFileName(playerImg.PostedFile.FileName);

                string ext = Path.GetExtension(playerImg.FileName);

                if (!Constants.extentions.Contains(ext))
                {
                    showAlert(Constants.css_error, "Only png and jpg/jpeg image types are allowed.");
                    return;
                }

                fileName = "~/Content/imgs/" + Guid.NewGuid().ToString() + playerImg.FileName;
                playerImg.SaveAs(Server.MapPath( fileName ));
            }

            var db = new SportsDb();
            DateTime d = Helper.parseDate(dob);

            int totalDays = (DateTime.Now.Date - d.Date).Days;
            int ageYears = (int)totalDays / 365;

            if (d == new DateTime(1, 1, 1) || ageYears < 15)
            {
                showAlert(Constants.css_error, "Date is not valid or age is less than 15 years.");
                return;
            }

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
                showAlert(Constants.css_success, "Player Added successfully.");
                clearInputs();

            } catch(Exception er)
            {
                showAlert(Constants.css_error, er.Message);
            }

            populateRepeater();
        }

        private void populateRepeater(string teamName = null)
        {
            var db = new SportsDb();

            if (teamName != null)
            {
                PlayersRepeater.DataSource = db.Players.Where(p => p.TeamName == teamName && p.IsRemoved == false).ToList();
            }
            else
            {
                PlayersRepeater.DataSource = db.Players.Where(p => p.IsRemoved == false).ToList();
            }

            PlayersRepeater.DataBind();
        }

        private void clearInputs()
        {
            playerName.Text = "";
            fatherName.Text = "";
            dobTextBox.Text = "";
            pclass.Text = "";
            teamList1.ClearSelection();
            contact.Text = "";
            pPosition.Text = "";
        }

        private void showAlert(string css, string msg)
        {
            alertBox.Visible = true;

            alertBox.CssClass = css;

            status_msg.Text = msg;
        }
    }
}