using System;
using System.Configuration;
using PrezentacionaLogika;

namespace KorisnickiInterfejs
{
    public partial class AktivnostDetaljiIzmena : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string connStr = ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;
                var forma = new FormaAktivnostEditKlasa(connStr);

                int korisnikId = Convert.ToInt32(Session["KorisnikId"]);
                ddlParcele.DataSource = forma.UcitajParcele(korisnikId);
                ddlParcele.DataTextField = "Naziv";
                ddlParcele.DataValueField = "Id";
                ddlParcele.DataBind();

                ddlTipovi.DataSource = forma.UcitajTipoveAktivnosti();
                ddlTipovi.DataTextField = "Naziv";
                ddlTipovi.DataValueField = "Id";
                ddlTipovi.DataBind();

                // Učitavanje ID aktivnosti iz QueryString
                if (Request.QueryString["id"] != null)
                {
                    int aktivnostId = int.Parse(Request.QueryString["id"]);
                    hfId.Value = aktivnostId.ToString();

                    var aktivnost = forma.DajAktivnostPoId(aktivnostId);
                    if (aktivnost != null)
                    {
                        ddlParcele.SelectedValue = aktivnost.ParcelaId.ToString();
                        txtOpis.Text = aktivnost.Opis;
                        txtDatum.Text = aktivnost.Datum.ToString("yyyy-MM-dd");
                        ddlTipovi.SelectedValue = aktivnost.TipAktivnostiId.ToString();
                    }
                }
            }
        }

        protected void btnIzmeni_Click(object sender, EventArgs e)
        {
            string connStr = ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;
            var forma = new FormaAktivnostEditKlasa(connStr);

            int id = int.Parse(hfId.Value);
            int parcelaId = int.Parse(ddlParcele.SelectedValue);
            int tipId = int.Parse(ddlTipovi.SelectedValue);
            string opis = txtOpis.Text;
            DateTime datum;

            if (!DateTime.TryParse(txtDatum.Text, out datum))
            {
                lblPoruka.Text = "Neispravan format datuma.";
                return;
            }

            bool uspesno = forma.Izmeni(id, opis, datum, parcelaId, tipId);
            if (uspesno)
                lblPoruka.Text = "Uspešno izmenjeno.";
            else
                lblPoruka.Text = "Greška prilikom izmene.";
        }
    }
}
