using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using KlasePodataka.Entiteti;

namespace KlasePodataka
{
    public class SPPrijavaPodsticajDBKlasa
    {
        private string _stringKonekcije;

        public SPPrijavaPodsticajDBKlasa(string konekcija)
        {
            _stringKonekcije = konekcija;
        }

        public bool PrijaviZaPodsticaj(PrijavaZaPodsticajKlasa p)
        {
            int broj = 0;
            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            {
                SqlCommand cmd = new SqlCommand("PrijaviZaPodsticaj", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ParcelaId", p.ParcelaId);
                cmd.Parameters.AddWithValue("@PodsticajnaMeraId", p.PodsticajnaMeraId);
                cmd.Parameters.AddWithValue("@Povrsina", p.Povrsina);
                cmd.Parameters.AddWithValue("@Datum", p.Datum);

                conn.Open();
                broj = cmd.ExecuteNonQuery();
            }
            return broj > 0;
        }

        public bool IzmeniPrijavu(PrijavaZaPodsticajKlasa p)
        {
            int broj = 0;
            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            {
                SqlCommand cmd = new SqlCommand("IzmeniPrijavuZaPodsticaj", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", p.Id);
                cmd.Parameters.AddWithValue("@ParcelaId", p.ParcelaId);
                cmd.Parameters.AddWithValue("@PodsticajnaMeraId", p.PodsticajnaMeraId);
                cmd.Parameters.AddWithValue("@Povrsina", p.Povrsina);
                cmd.Parameters.AddWithValue("@Datum", p.Datum);

                conn.Open();
                broj = cmd.ExecuteNonQuery();
            }
            return broj > 0;
        }

        public bool ObrisiPrijavu(int id)
        {
            int broj = 0;
            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            {
                SqlCommand cmd = new SqlCommand("ObrisiPrijavuZaPodsticaj", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                broj = cmd.ExecuteNonQuery();
            }
            return broj > 0;
        }
        public DataSet DajPregledPrijavaZaPodsticaj()
        {
            DataSet ds = new DataSet();

            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM PregledPrijavaZaPodsticaj", conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(ds);
            }

            return ds;
        }
        public bool SnimiPrijavu(PrijavaZaPodsticajKlasa prijava)
        {
            bool uspesno = false;

            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            {
                SqlCommand cmd = new SqlCommand("PrijaviZaPodsticaj", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ParcelaId", prijava.ParcelaId);
                cmd.Parameters.AddWithValue("@PodsticajnaMeraId", prijava.PodsticajnaMeraId);
                cmd.Parameters.AddWithValue("@Povrsina", prijava.Povrsina);
                cmd.Parameters.AddWithValue("@Datum", prijava.Datum);

                conn.Open();
                int redova = cmd.ExecuteNonQuery();
                uspesno = redova > 0;
            }

            return uspesno;
        }
        public decimal DajPovrsinuParcele(int parcelaId)
        {
            decimal povrsina = 0;

            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            {
                SqlCommand cmd = new SqlCommand("DajPovrsinuParcele", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ParcelaId", parcelaId);

                conn.Open();
                object rezultat = cmd.ExecuteScalar();
                if (rezultat != null && rezultat != DBNull.Value)
                {
                    povrsina = Convert.ToDecimal(rezultat);
                }
            }

            return povrsina;
        }
        public DataTable DajPrijavePoNazivuParceleZaKorisnika(int korisnikId, string nazivParcele)
        {
            DataTable tabela = new DataTable();

            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            {
                SqlCommand cmd = new SqlCommand("DajPrijavePoNazivuParceleZaKorisnika", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@KorisnikId", korisnikId);
                cmd.Parameters.AddWithValue("@NazivParcele", nazivParcele);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(tabela);
            }

            return tabela;
        }


        public PrijavaZaPodsticajKlasa UcitajPoId(int id)
        {
            PrijavaZaPodsticajKlasa prijava = null;

            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            {
                SqlCommand cmd = new SqlCommand("DajPrijavuZaPodsticajPoId", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    prijava = new PrijavaZaPodsticajKlasa
                    {
                        Id = (int)reader["Id"],
                        ParcelaId = (int)reader["ParcelaId"],
                        PodsticajnaMeraId = (int)reader["PodsticajnaMeraId"],
                        Povrsina = Convert.ToDecimal(reader["Povrsina"]),
                        Datum = Convert.ToDateTime(reader["Datum"])
                    };
                }
            }

            return prijava;
        }
        public DataTable DajPregledPrijavaZaKorisnika(int korisnikId)
        {
            DataTable tabela = new DataTable();

            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            {
                SqlCommand cmd = new SqlCommand("DajPregledPrijavaZaPodsticajZaKorisnika", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@KorisnikId", korisnikId);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(tabela);
            }

            return tabela;
        }

        public int BrojUradjenihObaveznih(int parcelaId, int godina)
        {
            const string sql = @"
                SELECT COUNT(DISTINCT a.TipAktivnostiId)
                FROM Aktivnost a
                JOIN ObaveznaAktivnost oa ON oa.TipAktivnostiId = a.TipAktivnostiId
                WHERE a.ParcelaId = @ParcelaId
                  AND YEAR(a.Datum) = @Godina;";

            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@ParcelaId", SqlDbType.Int).Value = parcelaId;
                cmd.Parameters.Add("@Godina", SqlDbType.Int).Value = godina;
                conn.Open();
                object o = cmd.ExecuteScalar();
                return (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);
            }
        } 


    }
}
