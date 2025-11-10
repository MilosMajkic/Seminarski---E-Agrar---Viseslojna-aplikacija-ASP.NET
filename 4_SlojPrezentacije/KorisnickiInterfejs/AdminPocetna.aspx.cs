using System;

namespace KorisnickiInterfejs
{
    public partial class AdminPocetna : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (!"Admin".Equals(Convert.ToString(Session["Uloga"]), StringComparison.OrdinalIgnoreCase))
                {
                    Response.Redirect("~/Prijava.aspx");
                    return;
                }
            }
        }
    }
}
