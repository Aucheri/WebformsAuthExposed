using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebformsAuthExposed
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString.AllKeys.Contains("logout"))
            {
                Console.WriteLine("Loggin out");
                Logout();
            }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tbUserName.Text) || string.IsNullOrEmpty(tbPassword.Text))
            {
                lblMessage.Text = "Please enter both username and password.";
                return;
            }

            if (Membership.ValidateUser(tbUserName.Text, tbPassword.Text))
            {
                Logon();
            }
            else
            {
                lblMessage.Text = "Invalid username or password.";
            }
        }

        private void Logon()
        {
            var lh = new LoginHelper();
            var persistCookie = true;

            FormsAuthentication.SetAuthCookie(tbUserName.Text, persistCookie);

            lh.LoginClaims(tbUserName.Text, persistCookie, Context);

            var strRedirect = Request.QueryString["ReturnUrl"];
            if (string.IsNullOrEmpty(strRedirect))
            {
                strRedirect = "~/";
            }

            Response.Redirect(strRedirect, true);
        }

        private void Logout()
        {
            var lh = new LoginHelper();
            lh.Logout(Context);
            Response.Redirect("~/");
        }
    }
}