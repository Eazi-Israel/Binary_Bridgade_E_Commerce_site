using System;
using CampusGear_01.ServiceReference1;

namespace CampusGear_01.Admin
{
    public partial class AdminDashBoard : System.Web.UI.Page
    {
        UserServiceClient client = new UserServiceClient();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Restrict to admin users
            if (Session["UserType"] == null || Session["UserType"].ToString() != "admin")
            {
                Response.Redirect("~/Home/Home.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadStats();
            }

            if (client.State == System.ServiceModel.CommunicationState.Opened)
                client.Close();
        }

        private void LoadStats()
        {
            try
            {
                int registeredUsers = client.GetRegisteredUsers();    // available in service
                int productsCount = client.GetNumProducts();         // available in service

                // Put values into Literal/Label controls (assumes you have controls with these ids)
                // If your markup uses different control IDs replace accordingly
                if (this.FindControl("lblRegisteredUsers") != null)
                    ((System.Web.UI.WebControls.Literal)this.FindControl("lblRegisteredUsers")).Text = registeredUsers.ToString();

                if (this.FindControl("lblProductsCount") != null)
                    ((System.Web.UI.WebControls.Literal)this.FindControl("lblProductsCount")).Text = productsCount.ToString();

                // Note: Your service does not expose a GetTotalOrders or GetTotalRevenue.
                // We'll compute what we can from available endpoints. Leave placeholders otherwise.
                if (this.FindControl("lblTotalOrders") != null)
                    ((System.Web.UI.WebControls.Literal)this.FindControl("lblTotalOrders")).Text = "N/A";

                if (this.FindControl("lblTotalRevenue") != null)
                    ((System.Web.UI.WebControls.Literal)this.FindControl("lblTotalRevenue")).Text = "N/A";
            }
            catch
            {
                // fail gracefully
            }
        }
    }
}
