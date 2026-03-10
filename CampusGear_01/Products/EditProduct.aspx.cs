using System;
using CampusGear_01.ServiceReference1;

namespace CampusGear_01.Products
{
    public partial class EditProduct : System.Web.UI.Page
    {
        UserServiceClient client = new UserServiceClient();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserType"] == null || Session["UserType"].ToString() != "admin")
            {
                Response.Redirect("~/Home/Home.aspx");
                return;
            }

            if (!IsPostBack)
            {
                int id;
                if (int.TryParse(Request.QueryString["id"], out id))
                {
                    LoadProduct(id);
                }
            }
        }

        private void LoadProduct(int id)
        {
            try
            {
                var product = client.GetProductById(id);
                if (product == null) return;

                // fill server controls (the aspx inputs have runat=server in your markup)
                name.Value = product.Name;
                description.Value = product.Description;
                imgURL.Value = product.ImageURL;
                categoryFilter.Value = product.Category;
                price.Value = product.Price.ToString();
                stock.Value = product.Stock.ToString();
                featured.Value = product.IsFeatured ? "1" : "0";
                discount.Value = product.DiscountPercent.ToString();
            }
            catch { }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                int id;
                if (!int.TryParse(Request.QueryString["id"], out id)) return;

                var product = client.GetProductById(id);
                if (product == null) return;

                product.Name = name.Value;
                product.Description = description.Value;
                product.ImageURL = imgURL.Value;
                product.Category = categoryFilter.Value;
                decimal parsedPrice;
                decimal.TryParse(price.Value, out parsedPrice);
                product.Price = parsedPrice;
                int parsedStock;
                int.TryParse(stock.Value, out parsedStock);
                product.Stock = parsedStock;
                int parsedFeat;
                int.TryParse(featured.Value, out parsedFeat);
                product.IsFeatured = (parsedFeat != 0);
                int parsedDiscount;
                int.TryParse(discount.Value, out parsedDiscount);
                product.DiscountPercent = parsedDiscount;

                client.UpdateProduct(product);
                client.Close();

                Response.Redirect("~/Admin/ManageProducts.aspx");
            }
            catch
            {
                if (client.State == System.ServiceModel.CommunicationState.Opened)
                    client.Abort();
                throw;
            }
        }
    }
}
