using System;
using System.Linq;
using CampusGear_01.ServiceReference1;

namespace CampusGear_01.Admin
{
    public partial class ManageUsers : System.Web.UI.Page
    {
        UserServiceClient client = new UserServiceClient();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Only admins
            if (Session["UserType"] == null || Session["UserType"].ToString() != "admin")
            {
                Response.Redirect("~/Home/Home.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindUsers();
            }

            if (client.State == System.ServiceModel.CommunicationState.Opened)
                client.Close();
        }

        /// <summary>
        /// NOTE: The service does NOT expose a GetAllUsers() method.
        /// So we can't populate a full users list from server. We'll display a simple message and
        /// provide ability to search by known session user (if needed).
        /// If you add GetAllUsers() to the service, replace this method to call client.GetAllUsers() and bind the Repeater.
        /// </summary>
        private void BindUsers()
        {
            var users = client.GetAllUsers();
            if (users != null && users.Count() > 0)
            {
                RepeatUsers.DataSource = users;
                RepeatUsers.DataBind();
            }
            else
            {
                lblInfo.ForeColor = System.Drawing.Color.Red;
                lblInfo.Text = "No users found.";
            }
        }

    }
}
