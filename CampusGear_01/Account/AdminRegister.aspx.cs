using System;
using System.Web;
using System.Web.UI;
using CampusGear_01.ServiceReference1;

namespace CampusGear_01.Account
{
    public partial class AdminRegister : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserType"] == null || Session["UserType"].ToString() != "admin")
            {
                Response.Redirect("~/Home/Home.aspx");
            }
        }

        protected void btnAdminRegister_Click(object sender, EventArgs e)
        {
            // validate passwords on server-side
            if (password.Value?.Trim() != confirmPassword.Value?.Trim())
            {
                // simple failure feedback (you can replace with a label in markup)
                ClientScript.RegisterStartupScript(this.GetType(), "pwMismatch", "alert('Passwords do not match');", true);
                return;
            }

            var client = new UserServiceClient();
            try
            {
                bool created = client.isRegistered(username.Value.Trim(), email.Value.Trim(), password.Value.Trim(), "admin");
                client.Close();

                if (created)
                {
                    // success - redirect to admin dashboard
                    Response.Redirect("~/Admin/AdminDashBoard.aspx");
                }
                else
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "exists", "alert('An account with that email already exists.');", true);
                }
            }
            catch (Exception ex)
            {
                if (client.State == System.ServiceModel.CommunicationState.Faulted) client.Abort();
                throw;
            }
        }
    }
}
