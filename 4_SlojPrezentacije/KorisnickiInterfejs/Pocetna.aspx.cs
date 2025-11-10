using System;
using System.Web.UI;

namespace KorisnickiInterfejs
{
    public partial class Pocetna : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["KorisnikImePrezime"] != null)
                {
                    lblPozdrav.Text = "Prijavljeni ste kao: " + Session["KorisnikImePrezime"].ToString();
                }
                else
                {
                    // Ako nema sesije – vrati korisnika na login
                    Response.Redirect("Login.aspx");
                }
            }
        }
    }
}
