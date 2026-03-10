using CampusGear_01.ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CampusGear_01.Products
{
    public partial class Products : System.Web.UI.Page
    {
        UserServiceClient client = new UserServiceClient();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    var products = client.GetAllProducts().Where(p => p.Active == true);

                    RepeatProducts.DataSource = products;
                    RepeatProducts.DataBind();

                }
                client.Close();
            }
            catch
            {
                throw new Exception("Could Load Products!");
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = searchInput.Value.Trim();
            var productsByKeyword = client.GetAllProducts().Where(p => p.Name.Contains(keyword) || p.Description.Contains(keyword));

            RepeatProducts.DataSource = productsByKeyword;
            RepeatProducts.DataBind();
        }

        protected void RepeatProducts_ItemCommand(object source, RepeaterCommandEventArgs e)
        {

        }

        protected void categoryFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            string category = categoryFilter.Text;
            var products = client.GetAllProducts().Where(p => p.Category == category);

            RepeatProducts.DataSource = products;
            RepeatProducts.DataBind();
        }
    }
}