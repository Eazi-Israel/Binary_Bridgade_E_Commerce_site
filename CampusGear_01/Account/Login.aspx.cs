using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CampusGear_01.ServiceReference1;

namespace CampusGear_01.Account
{
    public partial class Login : System.Web.UI.Page
    {
        UserServiceClient client = new UserServiceClient();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            UserDTO user = client.LogIn(email.Value, password.Value);

            if (user != null)
            {
                // Add Sessions With Relevant User Details
                Session["UserId"] = user.UserID;
                Session["Username"] = user.Username;
                Session["UserEmail"] = user.Email;
                Session["UserType"] = user.UserType;

                // Creates A Cookie To Store the User's Login Even After Leaving The Site
                HttpCookie newCookie = new HttpCookie("UserLogin", user.UserID.ToString())
                {
                    Expires = DateTime.Now.AddDays(7),
                    HttpOnly = true // Don't Let JavaScript Access The Cookie
                };
                Response.Cookies.Add(newCookie);

                // Assigns the Cart on The Site To the Users
                int userId = int.Parse(Session["UserId"].ToString());                //AssignCartAfterLogin();

                // Redirects User Based on Their Role
                if (user.UserType == "admin")
                    Response.Redirect("~/Admin/AdminDashboard.aspx");
                else
                    Response.Redirect("~/Products/Products.aspx");



            }
            client.Close();
        }

        /// <summary>
        /// Assigns A Cart To User After Login
        /// </summary>
        protected void AssignCartAfterLogin()
        {
            int cartId = int.Parse(Session["CartId"].ToString());
            int userId = int.Parse(Session["UserId"].ToString());

            ShoppingCartDTO cart = client.GetCartById(cartId);
            UserDTO user = client.GetUserById(userId);

            if (cart != null)
            {
                // If User With User Does Not Exist, Exit Code Block
                if (user == null) return;

                // Checks If User Already Has A Cart With Items Before Logging In
                if (client.UserHasCart(userId))
                {
                    // Gets Cart Assigned to User
                    var existingCart = client.GetCartByUserId(userId);

                    // Merges Previous And New Cart Together
                    client.MergeCarts(cartId, existingCart.CartID);
                }
                else
                {
                    // If User Has No Cart Assigned To Them, Assign a New Cart
                    client.UpdateCart(cartId, userId);
                }

            }
        }

    }
}