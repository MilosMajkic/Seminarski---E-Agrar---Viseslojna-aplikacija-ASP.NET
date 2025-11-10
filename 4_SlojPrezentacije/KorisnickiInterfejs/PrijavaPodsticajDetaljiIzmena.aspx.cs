using PrezentacionaLogika;
using System;
using System.Configuration;
using System.Web.UI.WebControls;

namespace KorisnickiInterfejs
{
    public partial class PrijavaPodsticajDetaljiIzmena : System.Web.UI.Page
    {
        FormaPrijavaPodsticajEditKlasa forma;

        protected void Page_Load(object sender, EventArgs e)
        {
            string konekcija = ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;
            forma = new FormaPrijavaPodsticajEditKlasa(konekcija);

            if (!IsPostBack)
            {
                int id = Convert.ToInt32(Request.QueryString["id"]);
                hfId.Value = id.ToString();

                ddlParcele.DataSource = forma.UcitajParcele();
                ddlParcele.DataTextField = "Naziv";
                ddlParcele.DataValueField = "Id";
                ddlParcele.DataBind();

                ddlMere.DataSource = forma.UcitajPodsticajneMere();
                ddlMere.DataTextField = "Naziv";
                ddlMere.DataValueField = "Id";
                ddlMere.DataBind();

                var prijava = forma.DajPoId(id);
                if (prijava != null)
                {
                    ddlParcele.SelectedValue = prijava.ParcelaId.ToString();
                    ddlMere.SelectedValue = prijava.PodsticajnaMeraId.ToString();
                    txtDatum.Text = prijava.Datum.ToString("yyyy-MM-dd");
                    txtPovrsina.Text = prijava.Povrsina.ToString("F2");
                }
            }
        }

        protected void ddlParcele_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (int.TryParse(ddlParcele.SelectedValue, out int parcelaId))
            {
                txtPovrsina.Text = forma.DajPovrsinuParcele(parcelaId).ToString("F2");
            }
        }

        protected void btnIzmeni_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(hfId.Value);
                int parcelaId = Convert.ToInt32(ddlParcele.SelectedValue);
                int meraId = Convert.ToInt32(ddlMere.SelectedValue);
                decimal povrsina = decimal.Parse(txtPovrsina.Text);
                DateTime datum = DateTime.Parse(txtDatum.Text);

                bool uspesno = forma.Izmeni(id, parcelaId, meraId, povrsina, datum);

                lblPoruka.Text = uspesno ? "Uspešno izmenjena prijava." : "Greška pri izmeni prijave.";
            }
            catch (Exception ex)
            {
                lblPoruka.Text = "Greška: " + ex.Message;
            }
        }
    }
}
