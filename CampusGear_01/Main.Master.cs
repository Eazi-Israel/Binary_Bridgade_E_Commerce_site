using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CampusGear_01.ServiceReference1;

namespace CampusGear_01
{
    public partial class Main : System.Web.UI.MasterPage
    {
        UserServiceClient client = new UserServiceClient();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] != null)
            {
                if (Session["UserType"].ToString() == "customer")
                {
                    manageUsers.Visible = false;
                    manageProduct.Visible = false;
                    addNewAdmin.Visible = false;
                    addProd.Visible = false;
                    logout.Visible = true;
                    btnLogin.Visible = false;
                    btnRegister.Visible = false;
                }else if(Session["UserType"].ToString() == "admin")
                {
                    logout.Visible = true;
                    btnLogin.Visible = false;
                    btnRegister.Visible = false;
                }

            }
            else
            {
                manageUsers.Visible = false;
                manageProduct.Visible = false;
                addNewAdmin.Visible = false;
                addProd.Visible = false;
                logout.Visible = false;
                btnLogin.Visible = true;
                viewOrder.Visible = false;
                btnRegister.Visible = true;
                profile.Visible = false;
            }

            CheckForCart();
        }

        protected void CheckForCart()
        {
            if (Session["CartId"] == null)
            {
                HttpCookie cartCookie = Request.Cookies["CartToken"];

                // Checks if the Browser already has a Cookie Storing the Cart Data
                if (cartCookie != null)
                {
                    var existingCart = client.GetCartByToken(cartCookie.Value);

                    if (existingCart != null)
                    {
                        Session["CartId"] = existingCart.CartID;
                        return; // Exits the rest of the code If there is a Cookie Storing Cart Data
                    }
                }

                // If Not, Creates a New Shopping Cart as well as a Cookie to Store the Cart
                Guid cartToken = Guid.NewGuid();

                var newCart = new ShoppingCartDTO
                {
                    UserID = (Session["UserId"] != null)
                                ? int.Parse(Session["UserId"].ToString())
                                : (int?)null,
                    CartToken = cartToken,
                    DateCreated = DateTime.Now,
                    LastUpdated = DateTime.Now,
                };

                // Gets the Cart After Service Database Assigns A Cart ID to Cart
                var cart = client.initializeCart(newCart);

                Session["CartId"] = cart.CartID;

                // Store Cart Token in Cookie For later User
                HttpCookie cookie = new HttpCookie("CartToken", cartToken.ToString())
                {
                    // Amount of Time the Browser Stores the Cookie For
                    Expires = DateTime.Now.AddDays(7)
                };

                // Adds cookie To a Cookie Collection
                Response.Cookies.Add(cookie);
            }
        }
    }
}