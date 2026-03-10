using CampusGear_01.ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CampusGear_01.Checkout
{
    public partial class OrderConfirmation : System.Web.UI.Page
    {
        UserServiceClient client = new UserServiceClient();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["LastInvoiceId"] == null)
            {
                Response.Redirect("~/Home/Home.aspx");
                return;
            }

            int invoiceId = int.Parse(Session["LastInvoiceId"].ToString());
            var invoice = client.GetInvoiceById(invoiceId);

            if (invoice != null)
            {
                lblOrderNumber.Text = invoice.InvoiceID.ToString();
                lblOrderDate.Text = invoice.CheckoutDate.HasValue
                    ? invoice.CheckoutDate.Value.ToString("yyyy-MM-dd")
                    : "N/A";
                lblTotal.Text = "R" + invoice.TotalAmount.ToString("F2");

                rptOrderItems.DataSource = invoice.InvoiceItems;
                rptOrderItems.DataBind();
            }
        }
    }
}