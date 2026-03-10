using System;
using CampusGear_01.ServiceReference1;

namespace CampusGear_01.Account
{
    public partial class CustomerProfile : System.Web.UI.Page
    {
        UserServiceClient client = new UserServiceClient();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Account/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadProfile();
            }
        }

        private void LoadProfile()
        {
            try
            {
                int userId = int.Parse(Session["UserId"].ToString());
                var user = client.GetUserById(userId);
                if (user == null) return;

                // Many fields in the markup are plain HTML fields without runat=server.
                // To avoid changing markup we inject a small script to populate those fields client-side.
                string script = $@"
                    document.addEventListener('DOMContentLoaded', function() {{
                        var el = document.getElementById('fullname');
                        if(el) el.value = '{Server.HtmlEncode(user.Username)}';
                        var em = document.getElementById('email');
                        if(em) em.value = '{Server.HtmlEncode(user.Email)}';
                    }});";
                ClientScript.RegisterStartupScript(this.GetType(), "fillProfile", script, true);
            }
            catch { }
            finally
            {
                if (client.State == System.ServiceModel.CommunicationState.Opened)
                    client.Close();
            }
        }
    }
}
