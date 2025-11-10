using KlasePodataka.Entiteti;
using System;
using System.Data;
using System.Data.SqlClient;

namespace KlasePodataka
{
    /// <summary>
    /// Data Access Layer (DAL) za tabelu / entitet Aktivnost.
    /// Ova klasa komunicira direktno sa SQL Server bazom putem stored procedura i upita.
    /// </summary>
    public class SPAktivnostDBKlasa
    {
        // Connection string do baze
        private string _stringKonekcije;

        public SPAktivnostDBKlasa(string noviStringKonekcije)
        {
            _stringKonekcije = noviStringKonekcije;
        }

        /// <summary>
        /// Snima novu aktivnost u bazu pozivom stored procedure "DodajAktivnost".
        /// </summary>
        public bool SnimiNovuAktivnost(AktivnostKlasa aktivnost)
        {
            bool uspesno = false;

            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            {
                SqlCommand cmd = new SqlCommand("DodajAktivnost", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                // Prosleđujemo parametre SP-u
                cmd.Parameters.AddWithValue("@Opis", aktivnost.Opis);
                cmd.Parameters.AddWithValue("@Datum", aktivnost.Datum);
                cmd.Parameters.AddWithValue("@ParcelaId", aktivnost.ParcelaId);
                cmd.Parameters.AddWithValue("@TipAktivnostiId", aktivnost.TipAktivnostiId);

                conn.Open();
                int redova = cmd.ExecuteNonQuery();
                uspesno = redova > 0;  // ako je pogođeno bar 1 red → uspešno
            }

            return uspesno;
        }

        /// <summary>
        /// Izmena postojeće aktivnosti u bazi (SP: IzmeniAktivnost).
        /// </summary>
        public bool IzmeniAktivnost(AktivnostKlasa aktivnost)
        {
            bool uspesno = false;

            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            {
                SqlCommand cmd = new SqlCommand("IzmeniAktivnost", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", aktivnost.Id);
                cmd.Parameters.AddWithValue("@Opis", aktivnost.Opis);
                cmd.Parameters.AddWithValue("@Datum", aktivnost.Datum);
                cmd.Parameters.AddWithValue("@ParcelaId", aktivnost.ParcelaId);
                cmd.Parameters.AddWithValue("@TipAktivnostiId", aktivnost.TipAktivnostiId);

                conn.Open();
                int redova = cmd.ExecuteNonQuery();
                uspesno = redova > 0;
            }

            return uspesno;
        }

        /// <summary>
        /// Brisanje aktivnosti po ID-u (SP: ObrisiAktivnost).
        /// </summary>
        public bool ObrisiAktivnost(int aktivnostId)
        {
            bool uspesno = false;

            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            {
                SqlCommand cmd = new SqlCommand("ObrisiAktivnost", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", aktivnostId);

                conn.Open();
                int redova = cmd.ExecuteNonQuery();
                uspesno = redova > 0;
            }

            return uspesno;
        }

        /// <summary>
        /// Vraća sve aktivnosti iz baze (SP: DajSveAktivnosti).
        /// Rezultat je DataSet (može sadržati više tabela).
        /// </summary>
        public DataSet DajSveAktivnosti()
        {
            DataSet ds = new DataSet();

            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            {
                SqlCommand cmd = new SqlCommand("DajSveAktivnosti", conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(ds);
            }

            return ds;
        }

        /// <summary>
        /// Pretraga aktivnosti po opisu za datog korisnika (SP: DajAktivnostiPoOpisuZaKorisnika).
        /// </summary>
        public DataSet DajAktivnostiPoOpisuZaKorisnika(string opis, int korisnikId)
        {
            DataSet ds = new DataSet();

            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            {
                SqlCommand cmd = new SqlCommand("DajAktivnostiPoOpisuZaKorisnika", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Opis", opis);
                cmd.Parameters.AddWithValue("@KorisnikId", korisnikId);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(ds);
            }

            return ds;
        }

        /// <summary>
        /// Vraća pregled aktivnosti iz view-a PregledAktivnosti.
        /// (kao DataSet)
        /// </summary>
        public DataSet DajPregledAktivnosti()
        {
            DataSet ds = new DataSet();

            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM PregledAktivnosti", conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(ds);
            }

            return ds;
        }

        /// <summary>
        /// Vraća listu parcela za datog korisnika.
        /// </summary>
        public DataTable DajParcelePoKorisniku(int korisnikId)
        {
            DataTable tabela = new DataTable();
            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            {
                string upit = @"SELECT Id, Naziv FROM Parcela WHERE KorisnikId = @KorisnikId";
                using (SqlCommand cmd = new SqlCommand(upit, conn))
                {
                    cmd.Parameters.AddWithValue("@KorisnikId", korisnikId);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(tabela);
                }
            }
            return tabela;
        }

        /// <summary>
        /// Isto kao DajPregledAktivnosti, ali rezultat vraća u DataTable.
        /// </summary>
        public DataTable DajPregledAktivnost()
        {
            DataTable tabela = new DataTable();

            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM PregledAktivnosti", conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(tabela);
            }

            return tabela;
        }

        /// <summary>
        /// Vraća pregled aktivnosti za datog korisnika (SP: DajPregledAktivnostiZaKorisnika).
        /// </summary>
        public DataTable DajAktivnostiZaKorisnika(int korisnikId)
        {
            DataTable tabela = new DataTable();
            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            {
                SqlCommand cmd = new SqlCommand("DajPregledAktivnostiZaKorisnika", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@KorisnikId", korisnikId);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(tabela);
            }
            return tabela;
        }
    }
}
