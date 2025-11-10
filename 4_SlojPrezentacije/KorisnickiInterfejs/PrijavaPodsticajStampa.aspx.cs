using PrezentacionaLogika;
using System;
using System.Configuration;
using System.Data;

namespace KorisnickiInterfejs
{
    public partial class PrijavaPodsticajStampa : System.Web.UI.Page
    {
        private FormaPrijavaPodsticajStampaKlasa forma;

        protected void Page_Load(object sender, EventArgs e)
        {
            string konekcija = ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;
            forma = new FormaPrijavaPodsticajStampaKlasa(konekcija);

            if (!IsPostBack)
            {
                int korisnikId = Convert.ToInt32(Session["KorisnikId"] ?? "0");
                PrikaziPodatke(korisnikId);
            }
        }

        private void PrikaziPodatke(int korisnikId, string nazivParcele = "")
        {
            try
            {
                DataTable tabela = string.IsNullOrWhiteSpace(nazivParcele)
                    ? forma.DajSvePrijave(korisnikId)
                    : forma.DajPrijavePoNazivuParcele(korisnikId, nazivParcele);

                //  obračun: Površina * CenaPoHa * Koeficijent (0/0.25/0.5/0.75/1.0)
                forma.PrimeniKoeficijentNaTabelu(tabela);

                gvPrijave.DataSource = tabela;
                gvPrijave.DataBind();
            }
            catch (Exception ex)
            {
                lblPoruka.Text = "Greška: " + ex.Message;
            }
        }

        protected void btnPretrazi_Click(object sender, EventArgs e)
        {
            string nazivParcele = txtOpis.Text.Trim();
            int korisnikId = Convert.ToInt32(Session["KorisnikId"] ?? "0");
            PrikaziPodatke(korisnikId, nazivParcele);
        }
    }
}
