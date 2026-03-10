using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CampusGear_01.ServiceReference1;

namespace CampusGear_01.Checkout
{
    public partial class ShoppingCart : System.Web.UI.Page
    {
        UserServiceClient client = new UserServiceClient();
        protected void Page_Load(object sender, EventArgs e)
        {
            int cartId = int.Parse(Session["CartId"].ToString());
            var cartItems = client.GetCartItems(cartId);
            decimal cartTotal = 0;

            if (!IsPostBack)
            {
                RepeatCartItems.DataSource = cartItems;
                RepeatCartItems.DataBind();
            }

            if (cartItems.Count() == 0)
            {
                lblcartTotal.InnerHtml = "<h2>Your Cart Is Empty. Check Here After Adding Items</h2";
            }
            else
            {
                foreach (var item in cartItems)
                {
                    cartTotal += item.UnitPrice * item.Quantity;
                }
                decimal VAT = cartTotal * (decimal)0.14;
                decimal TotalwithVAT = cartTotal + VAT;

                lblcartTotal.InnerHtml += "<h3>SubTotal: " + cartTotal.ToString("F2") + "</h3>";
                lblcartTotal.InnerHtml += "<h3>VAT: " + VAT.ToString("F2") + "</h3>";
                lblcartTotal.InnerHtml += "<h3>Total Price: " + TotalwithVAT.ToString("F2") + "</h3>";
                checkoutButton.Style["display"] = "block";
            }
        }

        /// <summary>
        /// Removes A Cart Item From The Cart
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnRemoveItem_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            RepeaterItem item = (RepeaterItem)btn.NamingContainer;
            HiddenField hfCartItem = (HiddenField)item.FindControl("hfCartItemId");

            int cartItemId = int.Parse(hfCartItem.Value);

            if (client.RemoveCartItem(cartItemId))
            {
                // Reloads Page After Removing the Item
                Response.Redirect("ShoppingCart.aspx");
                return;
            }
            else
            {
                Console.WriteLine("Could not Remove Items");
            }
        }
    }
}