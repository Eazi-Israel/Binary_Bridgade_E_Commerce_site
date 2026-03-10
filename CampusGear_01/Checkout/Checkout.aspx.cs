using System;
using CampusGear_01.ServiceReference1;

namespace CampusGear_01.Checkout
{
    public partial class Checkout : System.Web.UI.Page
    {
        UserServiceClient client = new UserServiceClient();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Basic guard: user should be logged in
            if (Session["UserId"] == null)
            {
                // redirect to login and return
                Response.Redirect("~/Account/Login.aspx");
                return;
            }
        }

        protected void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            try
            {
                int userId = int.Parse(Session["UserId"].ToString());

                // CreateInvoice will transform the cart to invoice, remove cart items, and return invoice DTO
                var invoice = client.CreateInvoice(userId);

                if (invoice != null)
                {
                    // store invoice id in session if needed and redirect to confirmation
                    Session["LastInvoiceId"] = invoice.InvoiceID;
                    // redirect to a friendly confirmation page
                    Response.Redirect("~/Checkout/OrderConfirmation.aspx");
                }
                else
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "emptyCart", "alert('Your cart seems empty or an error occurred while placing your order.');", true);
                }
            }
            catch
            {
                ClientScript.RegisterStartupScript(this.GetType(), "error", "alert('An error occurred while placing your order.');", true);
            }
            finally
            {
                if (client.State == System.ServiceModel.CommunicationState.Opened)
                    client.Close();
            }
        }
    }
}
