using PrezentacionaLogika;
using System;
using System.Configuration;
using System.Data;
using System.Web.UI.WebControls;

namespace KorisnickiInterfejs
{
    public partial class PrijavaPodsticajEdit : System.Web.UI.Page
    {
        private FormaPrijavaPodsticajEditKlasa forma;

        protected void Page_Load(object sender, EventArgs e)
        {
            string konekcija = ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;
            forma = new FormaPrijavaPodsticajEditKlasa(konekcija);

            if (!IsPostBack)
            {
                PrikaziPrijave();
            }
        }

        private void PrikaziPrijave()
        {
            try
            {
                int korisnikId = Convert.ToInt32(Session["KorisnikId"]);
                DataTable tabela = forma.DajPrijave(korisnikId);

                gvPrijave.DataSource = tabela;
                gvPrijave.DataKeyNames = new string[] { "PrijavaId" }; // obavezno ako koristiš DataKeys
                gvPrijave.DataBind();
            }
            catch (Exception ex)
            {
                lblPoruka.Text = "Greška: " + ex.Message;
            }
        }

        protected void gvPrijave_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Izmeni" || e.CommandName == "Obrisi")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                int id = Convert.ToInt32(gvPrijave.DataKeys[index].Value);

                if (e.CommandName == "Izmeni")
                {
                    Response.Redirect("PrijavaPodsticajDetaljiIzmena.aspx?id=" + id);
                }
                else if (e.CommandName == "Obrisi")
                {
                    if (forma.Obrisi(id))
                    {
                        lblPoruka.Text = "Uspešno obrisano!";
                        PrikaziPrijave();
                    }
                    else
                    {
                        lblPoruka.Text = "Greška pri brisanju!";
                    }
                }
            }
        }
    }
}
