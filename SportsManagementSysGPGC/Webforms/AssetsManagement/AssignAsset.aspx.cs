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
    public partial class AssignAsset : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack)
            {
                return;
            }
            
            var db = new SportsDb();

            populateAssetDropdown(db);

            playerListDropdown.DataSource = (from p in db.Players
                                     where p.IsRemoved == false
                                     select (new PlayersDropDownList
                                     {
                                         PlayerId = p.PlayerId,
                                         TextViewField = p.FullName + " s/o " + p.FatherName + " (" + p.TeamName + " player)"
                                     })).ToList();

            playerListDropdown.DataValueField = "PlayerId";
            playerListDropdown.DataTextField = "TextViewField";

            playerListDropdown.DataBind();


            var currentDate = DateTime.Now.Date;

            matchesDropdown.DataSource = (from m in db.Matches
                                          where m.Date >= currentDate
                                          select (new MatchesDropDownList
                                          {
                                              MatchId = m.MatchId,
                                              TextViewField = m.Type + " Match vs " + m.Opponent + " [ " +
                                              m.Date + ", " + m.Time + " ] ( Event: " + m.Event.Name + " )"
                                             })).ToList();

            matchesDropdown.DataValueField = "MatchId";
            matchesDropdown.DataTextField = "TextViewField";

            matchesDropdown.DataBind();
        }



        protected void DoAssign(object s, EventArgs e)
        {
            string assetId = assetDropdown.SelectedValue;
            string playerId = playerListDropdown.SelectedValue;
            string matchId = matchesDropdown.SelectedValue;

            if (string.IsNullOrEmpty(assetId) || string.IsNullOrEmpty(playerId) || string.IsNullOrEmpty(matchId) )
            {
                showAlert(Constants.css_error, "All fields required..");
                return;
            }

            int aId = int.Parse(assetId);
            int pId = int.Parse(playerId);
            int mId = int.Parse(matchId);

            var db = new SportsDb();

            var asst = db.SportAssets.Where(asset => asset.AssetId == aId).FirstOrDefault();

            if (asst == null)
            {
                showAlert(Constants.css_error, "Asset Not found!");

                return;
            }

            var assetAssignment = db.AssetAssignments.Add(new AssetAssignment
            {
                PlayerId = pId,
                AssetId = aId,
                MatchId = mId,
                AssignmentDate = DateTime.Now.Date,
                ReturnDate = new DateTime(1,1,1),
                ReturnStatus = null
            });

            asst.IsAvailable = false;

            try
            {
                db.SaveChanges();

                showAlert(Constants.css_success,
                    "Asset assigned successfully. Assignment Id = " + assetAssignment.AssignmentId.ToString());
            }
            catch (Exception er)
            {
                showAlert(Constants.css_error, er.Message);
            }

            populateAssetDropdown(db);
        }

        private void populateAssetDropdown(SportsDb db)
        {
            assetDropdown.DataSource = (from a in db.SportAssets
                                        where a.IsAvailable == true
                                        select new AssetsAssignmentModel
                                        {
                                            assetId = a.AssetId,
                                            TextViewField = a.Name + " [ brand: " + a.Brand + " ] [ code: " +
                                            a.Code + " ] "
                                        }).ToList();

            assetDropdown.DataValueField = "AssetId";
            assetDropdown.DataTextField = "TextViewField";

            assetDropdown.DataBind();
        }

        private void showAlert(string css, string msg)
        {
            alertBox.Visible = true;

            alertBox.CssClass = css;
            
            status_msg.Text = msg;
        }
    }
}