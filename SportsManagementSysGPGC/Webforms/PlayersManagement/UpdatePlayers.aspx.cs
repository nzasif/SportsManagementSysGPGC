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
    public partial class UpdatePlayers : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           if (Page.IsPostBack)
            {
                return;
            }

            teamList1.DataSource = ViewModels.GameTypes;
            teamList1.DataBind();

            try
            {
                var valueCollection = Request.QueryString;

                if (valueCollection.Count > 0)
                {
                    var db = new SportsDb();

                    int id = int.Parse(valueCollection["id"]);

                    Player player = db.Players.Where(p => p.PlayerId == id).FirstOrDefault();

                    playerName.Text = player.FullName;
                    pclass.Text = player.Class;
                    fatherName.Text = player.FatherName;
                    dobTextBox.Text = player.DOB.ToString("dd/MM/yyyy");
                    pPosition.Text = player.Position;
                    teamList1.SelectedValue = player.TeamName;
                    contact.Text = player.Contact;

                    playerIdLabel.Text = player.PlayerId.ToString();                   
                }
            }
            catch (Exception)
            {
                Response.Redirect("~/Webforms/PlayersManagement/ManagePlayers.aspx");
            }
        }

        protected void EditPlayer(Object sender, EventArgs e)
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

            var db = new SportsDb();
            DateTime d = Helper.parseDate(dob);

            int totalDays = (DateTime.Now.Date - d.Date).Days;
            int ageYears = (int) totalDays / 365;

            if (d == new DateTime(1,1,1) || ageYears < 15)
            {
                showAlert(Constants.css_error, "Date is not valid or age is less than 15 years.");
                return;
            }

            int id = int.Parse(playerIdLabel.Text);

            Player player = db.Players.Where(p => p.PlayerId == id).FirstOrDefault();

            player.FullName = pname;
            player.FatherName = fname;
            player.Contact = cont;
            player.Class = pClass;
            player.Position = position;
            player.DOB = d;
            player.TeamName = teamName;

            string fileName = null;

            if (playerImg.HasFile)
            {
                //fileName = Path.GetFileName(playerImg.PostedFile.FileName);

                string ext = Path.GetExtension(playerImg.FileName);

                if (!Constants.extentions.Contains(ext))
                {
                    showAlert(Constants.css_error, "Only png and jpg/jpeg image types are allowed." + ext + playerImg.FileName);
                    return;
                }

                fileName = "~/Content/imgs/" + Guid.NewGuid().ToString() + playerImg.FileName;

                playerImg.SaveAs(Server.MapPath(fileName ));

                player.ImgUrl = fileName;
            }

            try
            {
                db.SaveChanges();
                Response.Redirect("~/Webforms/PlayersManagement/ManagePlayers.aspx");

            } catch(Exception er)
            {
                showAlert(Constants.css_error, er.Message);
            }

        }

        protected void RemovePlayer(Object sender, EventArgs e)
        {
            var db = new SportsDb();

            int id = int.Parse(playerIdLabel.Text);

            Player player = db.Players.Where(p => p.PlayerId == id).FirstOrDefault();

            player.IsRemoved = true;
            player.LeavingDate = DateTime.Now.Date;

            try
            {
                db.SaveChanges();
                Response.Redirect("~/Webforms/PlayersManagement/ManagePlayers.aspx");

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