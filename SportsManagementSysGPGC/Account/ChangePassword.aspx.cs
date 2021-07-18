using System;
using System.Web;
using System.Web.UI;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Owin;
using SportsManagementSysGPGC.Models;

namespace SportsManagementSysGPGC.Account
{
    public partial class ChangePassword : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void UpdatePassword(object sender, EventArgs e)
        {
            if (IsValid)
            {
                // Validate the user password
                var manager = Context.GetOwinContext().GetUserManager<ApplicationUserManager>();
                var signinManager = Context.GetOwinContext().GetUserManager<ApplicationSignInManager>();

                var result = signinManager.PasswordSignIn(Email.Text, Password.Text, false, false);

                switch (result)
                {
                    case SignInStatus.Success:
                        var r = manager.ChangePassword(User.Identity.GetUserId(), Password.Text, NewPassword.Text);

                        if (r == IdentityResult.Success)
                        {
                            Response.Redirect("~/Account/Login.aspx");
                        }
                        break;
                    case SignInStatus.Failure:
                    default:
                        FailureText.Text = "Invalid attempt";
                        ErrorMessage.Visible = true;
                        break;
                }
            }
        }
    }
}