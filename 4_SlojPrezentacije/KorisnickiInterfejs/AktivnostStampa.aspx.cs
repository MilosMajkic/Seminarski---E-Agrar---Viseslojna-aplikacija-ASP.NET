using System;
using System.Configuration;
using System.Data;
using PrezentacionaLogika;

namespace KorisnickiInterfejs
{
    public partial class AktivnostStampa : System.Web.UI.Page
    {
        private FormaAktivnostStampaKlasa _forma;

        protected void Page_Load(object sender, EventArgs e)
        {
            string connStr = ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;
            _forma = new FormaAktivnostStampaKlasa(connStr);

            if (!IsPostBack)
                UcitajSve();
        }

        private void UcitajSve()
        {
            int korisnikId = Convert.ToInt32(Session["KorisnikId"]);
            gvAktivnosti.DataSource = _forma.DajSveAktivnosti(korisnikId);
            gvAktivnosti.DataBind();
        }

        protected void btnPretrazi_Click(object sender, EventArgs e)
        {
            int korisnikId = Convert.ToInt32(Session["KorisnikId"]);
            string opis = txtPretraga.Text.Trim();

            if (!string.IsNullOrEmpty(opis))
                gvAktivnosti.DataSource = _forma.PretraziPoOpisu(opis, korisnikId);
            else
                gvAktivnosti.DataSource = _forma.DajSveAktivnosti(korisnikId);

            gvAktivnosti.DataBind();
        }
    }
}
