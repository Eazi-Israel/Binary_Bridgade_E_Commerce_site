using CampusGear_01.ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CampusGear_01.Products
{
    public partial class AddProduct : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserType"] == null || Session["UserType"].ToString() != "admin")
            {
                Response.Redirect("~/Home/Home.aspx");
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            var client = new UserServiceClient();

            var product = new ProductDTO
            {
                Name = name.Value,
                Description = description.Value,
                ImageURL = imgURL.Value,
                Category = categoryFilter.Value,
                Price = decimal.Parse(price.Value),
                Active = true,
                Stock = int.Parse(stock.Value),
                IsFeatured = (int.Parse(featured.Value) == 0) ? false : true,
                DiscountPercent = int.Parse(discount.Value),
                DateAdded = DateTime.Now
            };

            client.AddProduct(product);
            client.Close();

            Response.Redirect("~/Admin/ManageProducts.aspx");
        }
    }
}