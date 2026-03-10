using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CampusGear_01.ServiceReference1;

namespace CampusGear_01.Account
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (password.Value.Trim() != confirmPassword.Value.Trim())
            {
                return;
            }

            UserServiceClient client = new UserServiceClient();
            var isRegistered = client.isRegistered(
                username.Value,
                email.Value,
                password.Value,
                "customer");

            if (isRegistered)
            {
                Response.Redirect("Login.aspx");
            }


            client.Close();
        }
    }
}