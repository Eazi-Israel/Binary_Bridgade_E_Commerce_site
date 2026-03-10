using System;
using CampusGear_01.ServiceReference1;

namespace CampusGear_01.Account
{
    public partial class UpdateProfile : System.Web.UI.Page
    {
        UserServiceClient client = new UserServiceClient();
        protected global::System.Web.UI.HtmlControls.HtmlInputText username;
        protected global::System.Web.UI.HtmlControls.HtmlInputText email;

        protected void Page_Load(object sender, EventArgs e)
        {
            // check login
            if (Session["UserType"] == null || Session["UserType"].ToString() != "admin")
            {
                Response.Redirect("~/Home/Home.aspx");
                return;
            }

            if (!IsPostBack)
            {
                PopulateProfile();
            }
        }

        private void PopulateProfile()
        {
            try
            {
                int userId = int.Parse(Session["UserId"].ToString());
                var user = client.GetUserById(userId);
                if (user == null) return;

                // Many of the markup inputs are plain HTML inputs without runat=server,
                // so we fill them client-side via registered script to avoid changing markup.
                var script = $@"
                    document.addEventListener('DOMContentLoaded', function() {{
                        var u = document.getElementById('username');
                        if (u) u.value = '{Server.HtmlEncode(user.Username)}';
                        var e = document.getElementById('email');
                        if (e) e.value = '{Server.HtmlEncode(user.Email)}';
                    }});";
                ClientScript.RegisterStartupScript(this.GetType(), "fillProfile", script, true);
            }
            catch { }
        }

        protected void btnUpdateProfile_Click(object sender, EventArgs e)
        {
            int userId = int.Parse(Session["UserId"].ToString());
            var user = new UserDTO
            {
                UserID = userId,
                Username = username.Value.Trim(),
                Email = email.Value.Trim(),
                UserType = Session["UserType"].ToString() // keep type unchanged
            };

            bool updated = client.UpdateUser(user);

            if (updated)
            {
                Session["Username"] = user.Username;
                Session["UserEmail"] = user.Email;
                ClientScript.RegisterStartupScript(this.GetType(), "updated", "alert('Profile updated successfully.');", true);
            }
            else
            {
                ClientScript.RegisterStartupScript(this.GetType(), "failed", "alert('Failed to update profile.');", true);
            }
        }
    }
}
