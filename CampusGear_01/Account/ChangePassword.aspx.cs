using System;
using CampusGear_01.ServiceReference1;

namespace CampusGear_01.Account
{
    public partial class ChangePassword : System.Web.UI.Page
    {
        UserServiceClient client = new UserServiceClient();

        protected void Page_Load(object sender, EventArgs e)
        {
            // wire the click handler if the markup lacks OnClick (safe guard)
            if (!IsPostBack)
            {
                if (Session["UserId"] == null)
                {
                    Response.Redirect("~/Account/Login.aspx");
                    return;
                }
            }
        }

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["UserId"] == null)
                {
                    Response.Redirect("~/Account/Login.aspx");
                    return;
                }

                string current = currentPassword.Value?.Trim();
                string newPw = newPassword.Value?.Trim();
                string confirm = confirmPassword.Value?.Trim();

                if (string.IsNullOrEmpty(current) || string.IsNullOrEmpty(newPw) || string.IsNullOrEmpty(confirm))
                {
                    lblMessage.Text = "All fields are required.";
                    lblMessage.Visible = true;
                    return;
                }

                if (newPw != confirm)
                {
                    lblMessage.Text = "New password and confirmation do not match.";
                    lblMessage.Visible = true;
                    return;
                }

                // verify current password by using LogIn (service verifies hash)
                string userEmail = Session["UserEmail"]?.ToString();
                if (string.IsNullOrEmpty(userEmail))
                {
                    lblMessage.Text = "Unable to determine user email.";
                    lblMessage.Visible = true;
                    return;
                }

                var user = client.LogIn(userEmail, current);

                if (user == null)
                {
                    lblMessage.Text = "Current password is incorrect.";
                    lblMessage.Visible = true;
                    return;
                }

                int userId = int.Parse(Session["UserId"].ToString());
                bool changed = client.ChangePassword(userId, newPw);

                if (changed)
                {
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                    lblMessage.Text = "Password changed successfully.";
                    lblMessage.Visible = true;
                }
                else
                {
                    lblMessage.Text = "Failed to change password. Try again.";
                    lblMessage.Visible = true;
                }
            }
            catch
            {
                lblMessage.Text = "An error occurred.";
                lblMessage.Visible = true;
            }
            finally
            {
                if (client.State == System.ServiceModel.CommunicationState.Opened)
                    client.Close();
            }
        }
    }
}
