using System;
using PrezentacionaLogika;
using System.Configuration;

namespace KorisnickiInterfejs
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // ne pravi duplikat ove metode
        }

        protected void PrijavaButton_Click(object sender, EventArgs e)
        {
            string cs = ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;
            var login = new FormaLoginKlasa(cs)
            {
                KorisnickoIme = KorisnickoImeTextBox.Text.Trim(),
                Sifra = SifraTextBox.Text
            };

            if (login.VazeciKorisnik())
            {
                Session["KorisnikImePrezime"] = login.DajImePrezimeKorisnika();
                Session["KorisnikId"] = login.DajIdKorisnika();
                Session["Email"] = KorisnickoImeTextBox.Text.Trim();

                // PROVERA ZA ADMINA (iz Web.config)
                string adminEmail = ConfigurationManager.AppSettings["AdminEmail"] ?? "admin@gmail.com";
                if (Session["Email"].ToString().Equals(adminEmail, StringComparison.OrdinalIgnoreCase))
                {
                    Session["Uloga"] = "Admin";
                    Response.Redirect("~/AdminPocetna.aspx", endResponse: false);
                    return;
                }

                // običan korisnik
                Session["Uloga"] = "Korisnik";
                Response.Redirect("~/Pocetna.aspx", endResponse: false);
            }
            else
            {
                lblStatus.Text = "Neispravno korisničko ime ili lozinka!";
            }
        }
    }
}
