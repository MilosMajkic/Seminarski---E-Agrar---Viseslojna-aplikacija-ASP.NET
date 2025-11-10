using System;
using System.Configuration;
using System.Data;
using PrezentacionaLogika;

namespace KorisnickiInterfejs
{
    public partial class AktivnostiTabela : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    string connStr = ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;
                    var forma = new FormaAktivnostStampaKlasa(connStr);

                    int korisnikId = Convert.ToInt32(Session["KorisnikId"]); // <- dodat red
                    gvAktivnosti.DataSource = forma.UcitajAktivnosti(korisnikId);
                    gvAktivnosti.DataBind();
                }
                catch (Exception ex)
                {
                    lblPoruka.Text = "Greška: " + ex.Message;
                }
            }
        }
    }
}
