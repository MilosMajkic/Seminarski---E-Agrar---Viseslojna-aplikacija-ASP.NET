using System;
using System.Configuration;
using System.Web.UI.WebControls;
using PrezentacionaLogika;

namespace KorisnickiInterfejs
{
    public partial class AktivnostEdit : System.Web.UI.Page
    {
        private FormaAktivnostEditKlasa _forma;

        protected void Page_Load(object sender, EventArgs e)
        {
            string connStr = ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;
            _forma = new FormaAktivnostEditKlasa(connStr);

            if (!IsPostBack)
            {
                int korisnikId = Convert.ToInt32(Session["KorisnikId"]);
                gvAktivnosti.DataSource = _forma.DajSveAktivnosti(korisnikId);
                gvAktivnosti.DataBind();
            }
        }

        protected void gvAktivnosti_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int korisnikId = Convert.ToInt32(Session["KorisnikId"]);
            int id = Convert.ToInt32(e.CommandArgument);

            string connStr = ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;
            _forma = new FormaAktivnostEditKlasa(connStr);

            if (e.CommandName == "Obrisi")
            {
                bool obrisano = _forma.Obrisi(id);
                lblPoruka.Text = obrisano ? "Uspešno obrisano." : "Greška pri brisanju.";

                // Ponovo učitavanje aktivnosti nakon brisanja
                gvAktivnosti.DataSource = _forma.DajSveAktivnosti(korisnikId);
                gvAktivnosti.DataBind();
            }
            else if (e.CommandName == "Izmeni")
            {
                Response.Redirect("AktivnostDetaljiIzmena.aspx?id=" + id);
            }
        }
    }
}
