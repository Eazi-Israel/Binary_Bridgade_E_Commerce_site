using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CampusGear_01.ServiceReference1;

namespace CampusGear_01.Products
{
    public partial class ProductDetails : System.Web.UI.Page
    {
        UserServiceClient client = new UserServiceClient();
        protected void Page_Load(object sender, EventArgs e)
        {
            int cartId = int.Parse(Session["CartId"].ToString());
            int productId = int.Parse(Request.QueryString["id"]);
            
            if (!IsPostBack)
            {
                RepeatProductDetails.DataSource = new List<ProductDTO> {client.GetProductById(productId)};
                RepeatProductDetails.DataBind();
            }
            // Check If Product is Already in Cart Redirect Them To Shopping Cart
            if (client.AlreadyInCart(cartId, productId))
            {
                foreach (RepeaterItem item in RepeatProductDetails.Items)
                {
                    Button btn = (Button)item.FindControl("btnAddToCart");

                    if (btn != null)
                    {
                        btn.Text = "Go To Cart";
                        btn.PostBackUrl = "~/Checkout/ShoppingCart.aspx";
                        return;
                    }
                }
            }
        }

        protected void btnAddToCart_Click(object sender, EventArgs e)
        {
            int cartId = int.Parse(Session["CartId"].ToString());
            int productId = int.Parse(Request.QueryString["id"]);

            // Add The Product To the Shopping Cart
            var cartItem = new CartItemDTO
            {
                CartID = cartId,
                ProductID = productId,
                Quantity = 1,
            };

            // Checks If Product Is Successfully Added To Cart
            if (client.AddToCart(cartItem))
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Added To Cart')", true);

                foreach (RepeaterItem item in RepeatProductDetails.Items)
                {
                    Label AddedToCart = (Label)item.FindControl("lblMessage");

                    if (AddedToCart != null)
                    {
                        AddedToCart.Text = "Item Successfully Added To Cart";
                        AddedToCart.Visible = true;

                        Response.Redirect($"ProductDetails.aspx?id={productId}");
                    }
                }
            }
            else
            {
                throw new Exception("Couldn't Add Item To Cart");
            }

        }
    }
}