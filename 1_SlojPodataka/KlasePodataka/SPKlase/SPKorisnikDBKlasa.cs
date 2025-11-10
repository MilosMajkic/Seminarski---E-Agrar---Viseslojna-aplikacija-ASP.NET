using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

namespace KlasePodataka
{
    /// <summary>
    /// SPKorisnikDBKlasa
    /// ----------------------------------------------
    /// CRC (Class–Responsibility–Collaborators)
    /// Responsibilities:
    ///   - Pristup podacima za entitet Korisnik.
    ///   - Čitanje korisnika po kredencijalima (email/lozinka).
    ///   - Učitavanje liste svih korisnika (za npr. drop-down).
    /// Collaborators:
    ///   - SQL Server (ADO.NET: SqlConnection, SqlCommand, SqlDataAdapter).
    ///   - Konsumiraju je slojevi PrezentacionaLogika / MVC kontroleri.
    /// Notes:
    ///   - Klasa ne čuva stanje korisnika; bezbedno je kreirati novi instancu po potrebi.
    /// </summary>
    public class SPKorisnikDBKlasa
    {
        private readonly string _stringKonekcije;

        /// <summary>
        /// Inicijalizuje repozitorijum za rad sa korisnicima.
        /// </summary>
        /// <param name="noviStringKonekcije">Connection string ka SQL Server bazi.</param>
        public SPKorisnikDBKlasa(string noviStringKonekcije)
        {
            _stringKonekcije = noviStringKonekcije;
        }

        /// <summary>
        /// Vraća korisnika (ili 0 rezultata) na osnovu kombinacije email + lozinka.
        /// Namena: provera validnosti kredencijala pri prijavi.
        /// </summary>
        /// <param name="email">Email adresa korisnika (korisničko ime).</param>
        /// <param name="lozinka">Lozinka korisnika (u ovoj verziji očekuje se običan string).</param>
        /// <returns>
        /// DataSet sa jednom tabelom "Korisnik" (ako postoji red koji odgovara uslovu).
        /// U suprotnom — prazan DataSet.
        /// </returns>
        public DataSet DajKorisnikaPoKorisnickomImenuISifri(string email, string lozinka)
        {
            DataSet ds = new DataSet();

            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Korisnik WHERE Email = @Email AND Lozinka = @Lozinka", conn);

                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Lozinka", lozinka);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(ds);
            }

            return ds;
        }

        /// <summary>
        /// Vraća tabelu sa svim korisnicima.
        /// Namena: popunjavanje padajućih lista / administrativni pregledi.
        /// </summary>
        /// <remarks>
        /// Poziva stored proceduru 'DajSveKorisnike'.
        /// </remarks>
        /// <returns>
        /// DataTable sa kolonama koje vraća SP (npr. Id, Ime, Prezime, Email…).
        /// </returns>
        public DataTable DajSveKorisnike()
        {
            DataTable tabela = new DataTable();

            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            using (SqlCommand cmd = new SqlCommand("DajSveKorisnike", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(tabela);
            }

            return tabela;
        }
    }
}
