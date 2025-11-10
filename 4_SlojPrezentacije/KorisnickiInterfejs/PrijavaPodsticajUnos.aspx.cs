using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using PrezentacionaLogika;

namespace KorisnickiInterfejs
{
    public partial class PrijavaPodsticajUnos : Page
    {
        private FormaPrijavaPodsticajUnosKlasa forma;

        protected void Page_Load(object sender, EventArgs e)
        {
            string connStr = ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;
            forma = new FormaPrijavaPodsticajUnosKlasa(connStr);

            if (!IsPostBack)
            {
                int korisnikId = Convert.ToInt32(Session["KorisnikId"]);

                ddlParcele.DataSource = forma.UcitajParcele(korisnikId);
                ddlParcele.DataTextField = "Naziv";
                ddlParcele.DataValueField = "Id";
                ddlParcele.DataBind();

                ddlMere.DataSource = forma.UcitajMere();
                ddlMere.DataTextField = "Naziv";
                ddlMere.DataValueField = "Id";
                ddlMere.DataBind();

                // automatsko punjenje površine
                PostaviPovrsinu();
            }
        }

        protected void ddlParcele_SelectedIndexChanged(object sender, EventArgs e)
        {
            PostaviPovrsinu();
        }

        private void PostaviPovrsinu()
        {
            if (int.TryParse(ddlParcele.SelectedValue, out int parcelaId))
            {
                decimal povrsina = forma.DajPovrsinuParcele(parcelaId);
                txtPovrsina.Text = povrsina.ToString("0.##");
            }
        }

        protected void btnSnimi_Click(object sender, EventArgs e)
        {
            if (!DateTime.TryParse(txtDatum.Text, out DateTime datum))
            {
                lblPoruka.Text = "Unesite ispravan datum.";
                return;
            }

            int parcelaId = int.Parse(ddlParcele.SelectedValue);
            int meraId = int.Parse(ddlMere.SelectedValue);
            decimal povrsina = decimal.Parse(txtPovrsina.Text);

          
            bool uspesno = forma.Snimi(parcelaId, meraId, povrsina, datum, out string poruka);
            lblPoruka.Text = poruka;
        }

    }
}
