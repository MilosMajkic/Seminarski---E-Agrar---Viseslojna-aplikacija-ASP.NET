using PrezentacionaLogika;
using System;
using System.Configuration;
using System.Data;

namespace KorisnickiInterfejs
{
    public partial class PrijavaPodsticajPregled : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                UcitajPrijave();
            }
        }

        private void UcitajPrijave()
        {
            string cs = ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;
            var formaStamp = new FormaPrijavaPodsticajStampaKlasa(cs);

            int korisnikId = Convert.ToInt32(Session["KorisnikId"] ?? "0");

            DataTable dt = formaStamp.DajSvePrijave(korisnikId);   
            formaStamp.PrimeniKoeficijentNaTabelu(dt);             

            gvPrijave.DataSource = dt;
            gvPrijave.DataBind();
        }

    }
}
