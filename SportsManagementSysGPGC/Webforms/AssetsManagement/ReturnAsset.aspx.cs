using SportsManagementSysGPGC.Database;
using SportsManagementSysGPGC.utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace SportsManagementSysGPGC.Webforms.AssetsManagement
{
    public partial class ReturnAsset : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack)
            {
                return;
            }

            try
            {
                int id = int.Parse(Request.QueryString["id"]);

                var db = new SportsDb();

                var assetAssignment = db.AssetAssignments.Where(
                    ass => ass.AssetId == id && ass.IsReturned == false).FirstOrDefault();

                var spAsset = assetAssignment.SportAsset;
                var p = assetAssignment.Player;


                assetTitleLabel.Text = spAsset.Name + " [ brand: " + spAsset.Brand + " ] [ code: " +
                                           spAsset.Code + " ] ";
                playerDiscLabel.Text = p.FullName + " s/o " + p.FatherName + " (" + p.TeamName + " player)";

                assignmentId.Text = assetAssignment.AssignmentId.ToString();

            }
            catch
            {
                showAlert(Constants.css_error, "Some problem occured. Goto Manage Assets and Click on Return.");
            }

        }

        protected void UpdateAssignment(object sender, EventArgs e)
        {
            int id = int.Parse(assignmentId.Text);

            var db = new SportsDb();

            var assetAssignment = db.AssetAssignments.Where(ass => ass.AssignmentId == id).FirstOrDefault();
            
            assetAssignment.ReturnStatus = returnStatus.Text;
            assetAssignment.ReturnDate = DateTime.Now.Date;
            assetAssignment.IsReturned = true;

            assetAssignment.SportAsset.IsAvailable = true;

            try
            {
                db.SaveChanges();
                Response.Redirect("~/Webforms/AssetsManagement/ManageAssets.aspx");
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