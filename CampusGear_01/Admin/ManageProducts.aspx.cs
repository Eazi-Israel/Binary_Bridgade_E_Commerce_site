using CampusGear_01.ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CampusGear_01.Admin
{
    public partial class ManageProducts : System.Web.UI.Page
    {
        UserServiceClient client = new UserServiceClient();

        protected void Page_Load(object sender, EventArgs e)
        {
            // Restrict Access to Only Admins
            if (Session["UserType"] == null || Session["UserType"].ToString() != "admin")
            {
                Response.Redirect("~/Home/Home.aspx");
            }

            if (!IsPostBack)
            {
                OnLoadProducts();

            }
            client.Close();
        }

        protected void OnLoadProducts()
        {
            var products = client.GetAllProducts();

            RepeatProducts.DataSource = products;
            RepeatProducts.DataBind();
        }

        protected void ChangeActiveStatus(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "ToggleStatus")
            {
                int productId = int.Parse((string)e.CommandArgument);

                var product = client.GetProductById(productId);

                if (product != null)
                {
                    product.Active = !product.Active;
                    client.UpdateProduct(product);
                }
            }
        }

        // Searches For A Product That Contains A Key Word Within The Name or Description
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = searchInput.Value;
            var productsByKeyword = client.GetAllProducts().Where(p => p.Name.Contains(keyword) || p.Description.Contains(keyword));

            RepeatProducts.DataSource = productsByKeyword;
            RepeatProducts.DataBind();
            
        }
    }
  
}