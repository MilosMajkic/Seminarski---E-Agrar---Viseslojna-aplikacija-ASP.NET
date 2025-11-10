using System;

namespace KorisnickiInterfejs
{
    public partial class Admin : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // ime/prezime u headeru (ako imaš u sesiji)
                string ime = Convert.ToString(Session["Ime"] ?? "");
                string prezime = Convert.ToString(Session["Prezime"] ?? "");
                lblKorisnik.Text = string.IsNullOrWhiteSpace(ime)
                    ? ""
                    : (ime + " " + prezime);
            }
        }

        protected void btnOdjava_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Login.aspx");
        }
    }
}
