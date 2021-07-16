using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using SportsManagementSysGPGC.Database;
using SportsManagementSysGPGC.utils;

namespace SportsManagementSysGPGC.Webforms.AssetsManagement
{
    public partial class ManageAssets : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack)
            {
                return;
            }

            typesList1.DataSource = ViewModels.GameTypes;
            typesList1.DataBind();

            typesList2.DataSource = ViewModels.GameTypes;
            typesList2.DataBind();

            var db = new SportsDb();

            AssetsRepeater.DataSource = db.SportAssets.ToList();
            AssetsRepeater.DataBind();
        }

        // find squad members
        protected void FindAssets(Object sender, EventArgs e)
        {
            populateRepeater();
        }

        // this work for both add and update
        protected void AddOrUpdateAsset(Object sender, EventArgs e)
        {
            if(!string.IsNullOrEmpty(assetIdTextBox.Text))
            {
                EditAsset();

                return;
            }
            
            string type = typesList1.SelectedValue;
            string name = assetName.Text;
            string brand = assetBrand.Text;
            string price = unitPri.Text;
            string code = assetCode.Text;
            string stats = status.Text;
            string pdate = purchaseDate.Text;

            if (string.IsNullOrEmpty(type) || string.IsNullOrEmpty(name) || string.IsNullOrEmpty(brand)
                 || string.IsNullOrEmpty(price) || string.IsNullOrEmpty(code) || string.IsNullOrEmpty(stats)
                  || string.IsNullOrEmpty(pdate))
            {
                showAlert(Constants.css_error, "All fields are required");
                return;
            }

            var db = new SportsDb();

            int assetPr = int.Parse(price);
            DateTime d = Helper.parseDate(pdate);

            db.SportAssets.Add(new SportAsset
            {
                Name = name,
                Category = type,
                Brand = brand,
                UnitPrice = assetPr,
                Code = code,
                Status = stats,
                PurchaseDate = d,
                IsAvailable = true
            });

            try
            {
                db.SaveChanges();

                clearInputs();

                showAlert(Constants.css_success, "Successfully added");
            }
            catch (Exception er)
            {
                showAlert(Constants.css_error, er.Message);
            }

            populateRepeater();
        }

        // called by edit button in the table rows
        protected void PrepareForEdit(Object sender, EventArgs e)
        {
            clearInputs();

            var db = new SportsDb();

            string assetId = (sender as Button).CommandArgument;

            int id = int.Parse(assetId);

            var asset = db.SportAssets.Where(ast => ast.AssetId == id).FirstOrDefault();

            if (asset == null)
            {
                showAlert(Constants.css_error, "Not found");

                return;
            }

            assetIdTextBox.Text = assetId;

            typesList1.SelectedValue = asset.Category;
            assetName.Text = asset.Name;
            assetBrand.Text = asset.Brand;
            unitPri.Text = asset.UnitPrice.ToString();
            assetCode.Text = asset.Code;
            status.Text = asset.Status;
            purchaseDate.Text = asset.PurchaseDate.ToShortDateString();

            formTitle.Text = "Update Asset";
            addBtn.Text = "Update";
        }

        // do update
        private void EditAsset()
        {
            string assetId = assetIdTextBox.Text;

            string type = typesList1.SelectedValue;
            string name = assetName.Text;
            string brand = assetBrand.Text;
            string price = unitPri.Text;
            string code = assetCode.Text;
            string stats = status.Text;
            string pdate = purchaseDate.Text;

            if (string.IsNullOrEmpty(type) || string.IsNullOrEmpty(name) || string.IsNullOrEmpty(brand)
                 || string.IsNullOrEmpty(price) || string.IsNullOrEmpty(code) || string.IsNullOrEmpty(stats)
                  || string.IsNullOrEmpty(pdate))
            {
                showAlert(Constants.css_error, "All fields are required");

                return;
            }

            var db = new SportsDb();

            int assetPr = int.Parse(price);
            int id = int.Parse(assetId);

            DateTime d = Helper.parseDate(pdate);

            var asset = db.SportAssets.Where(ast => ast.AssetId == id).FirstOrDefault();

            asset.Name = name;
            asset.Category = type;
            asset.Brand = brand;
            asset.UnitPrice = assetPr;
            asset.Code = code;
            asset.Status = stats;    
            asset.PurchaseDate = d;

            try
            {
                db.SaveChanges();

                clearInputs();
                showAlert(Constants.css_success, "Successfully Updated");

                // when edit completes
                formTitle.Text = "Add New Asset";
                addBtn.Text = "Add";

                // clear this, cause this will decide whether to update or add new
                // if this is empty then new asset will be added otherwise its will be update
                assetIdTextBox.Text = "";
            }
            catch (Exception er)
            {
                showAlert(Constants.css_error, er.Message + " check if code is unique?");
            }

            populateRepeater();
        }

        protected void DeleteAsset(object sender, EventArgs e)
        {
            var db = new SportsDb();

            string assetId = (sender as Button).CommandArgument;

            int id = int.Parse(assetId);

            var asset = db.SportAssets.Where(ast => ast.AssetId == id).FirstOrDefault();

            if (asset == null)
            {
                showAlert(Constants.css_error, "Not found");
                return;
            }

            db.SportAssets.Remove(asset);

            try
            {
               db.SaveChanges();
            } catch (Exception er)
            {
                showAlert(Constants.css_error, er.Message);
            }

            populateRepeater();
        }

        private void populateRepeater()
        {
            var db = new SportsDb();
            string t = typesList2.SelectedValue;

            if (string.IsNullOrEmpty(t))
            {
                AssetsRepeater.DataSource = db.SportAssets.ToList();
                AssetsRepeater.DataBind();

                return;
            }

            AssetsRepeater.DataSource = db.SportAssets.Where(ast => ast.Category == t).ToList();
            AssetsRepeater.DataBind();

        }

        private void clearInputs()
        {
            typesList1.SelectedValue = "";
            assetName.Text = "";
            assetBrand.Text = "";
            unitPri.Text = "";
            assetCode.Text = "";
            status.Text = "";
            purchaseDate.Text = "";

            alertBox.Visible = false;
        }

        private void showAlert(string css, string msg)
        {
            alertBox.Visible = true;

            alertBox.CssClass = css;

            status_msg.Text = msg;
        }
    }
}