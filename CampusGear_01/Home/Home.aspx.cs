using CampusGear_01.ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CampusGear_01.Home
{
    public partial class Home : System.Web.UI.Page
    {
        UserServiceClient client = new UserServiceClient();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var products = client.GetAllProducts().Where(p => p.IsFeatured == true);

                RepeatFeatured.DataSource = products;
                RepeatFeatured.DataBind();
                
                client.Close();
            }
        }
    }
}