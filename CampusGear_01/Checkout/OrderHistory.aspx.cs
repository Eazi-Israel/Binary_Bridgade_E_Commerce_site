using System;
using System.Linq;
using CampusGear_01.ServiceReference1;

namespace CampusGear_01.Checkout
{
    public partial class OrderHistory : System.Web.UI.Page
    {
        UserServiceClient client = new UserServiceClient();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Account/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadHistory();
            }
        }

        private void LoadHistory()
        {
            int userId = int.Parse(Session["UserId"].ToString());
            var invoices = client.GetInvoicesByUserId(userId);

            if (invoices != null && invoices.Count() > 0)
            {
                rptOrders.DataSource = invoices;
                rptOrders.DataBind();
            }
            else
            {
                litHistoryInfo.Text = "You have no orders yet.";
            }
        }
    }
}
