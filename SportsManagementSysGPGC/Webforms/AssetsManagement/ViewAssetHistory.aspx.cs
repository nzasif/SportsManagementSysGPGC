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
    public partial class ViewAssetHistory : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack)
            {
                return;
            }

            var db = new SportsDb();

            assetDropdown.DataSource = (from a in db.SportAssets
                                        select new AssetsAssignmentModel
                                        {
                                            assetId = a.AssetId,
                                            TextViewField = a.Name + " [ brand: " + a.Brand + " ] [ code: " +
                                            a.Code + " ] "
                                        }).ToList();

            assetDropdown.DataValueField = "AssetId";
            assetDropdown.DataTextField = "TextViewField";

            assetDropdown.DataBind();

            try
            {
                // the id is of assetId...
                int id = int.Parse(Request.QueryString["id"]);

                populateHistoryRepeater(id);
            }
            catch
            {
                error_msg.Visible = true;
                error_msg.Text = "Some problem occured";
            }
        }

        protected void FindAsset(object s, EventArgs e)
        {
            string assid = assetDropdown.SelectedValue;

            int id = int.Parse(assid);

            populateHistoryRepeater(id);
        }

        // it gets the id of Asset not of AssetAssignment
        private void populateHistoryRepeater(int id)
        {
            var db = new SportsDb();

            var assetAssignments = db.AssetAssignments.Where(
                       ass => ass.AssetId == id).ToList();

            AssetHistoryRepeater.DataSource = assetAssignments;
            AssetHistoryRepeater.DataBind();


            // setting the label
            var spAsset = assetAssignments.FirstOrDefault().SportAsset;

            assetTitleLabel.Text = spAsset.Name + " [ brand: " + spAsset.Brand + " ] [ code: " +
                                       spAsset.Code + " ] ";

        }
    }
}