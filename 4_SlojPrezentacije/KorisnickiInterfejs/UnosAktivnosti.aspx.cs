using System;
using System.Configuration;
using System.Globalization;
using System.Web.UI;
using PrezentacionaLogika;

namespace KorisnickiInterfejs
{
    public partial class UnosAktivnosti : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string connStr = ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;
                var forma = new FormaAktivnostUnosKlasa(connStr);
                int korisnikId = Convert.ToInt32(Session["KorisnikId"]);

                ddlParcele.DataSource = forma.UcitajParcele(korisnikId);
                ddlParcele.DataTextField = "Naziv";
                ddlParcele.DataValueField = "Id";
                ddlParcele.DataBind();

                ddlTipovi.DataSource = forma.UcitajTipoveAktivnosti();
                ddlTipovi.DataTextField = "Naziv";
                ddlTipovi.DataValueField = "Id";
                ddlTipovi.DataBind();
            }
        }

        protected void btnSacuvaj_Click(object sender, EventArgs e)
        {
            string connStr = ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;
            var forma = new FormaAktivnostUnosKlasa(connStr);

            // robustniji parse datuma 
            DateTime datum;
            var formati = new[] { "yyyy-MM-dd", "dd.MM.yyyy.", "dd.MM.yyyy" };
            if (!DateTime.TryParseExact(txtDatum.Text.Trim(), formati, CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out datum))
            {
                lblPoruka.Text = "Unesite ispravan datum.";
                return;
            }

            int parcelaId = int.Parse(ddlParcele.SelectedValue);
            int tipId = int.Parse(ddlTipovi.SelectedValue);
            string opis = txtOpis.Text?.Trim() ?? "";

            bool uspesno = forma.Snimi(parcelaId, tipId, opis, datum, out string poruka);
            lblPoruka.Text = poruka; // PL vraća tačnu poruku (validacija/baza)
        }
    }
}
