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
    public class SPParcelaDBKlasa
    {
        private string _stringKonekcije;

        public SPParcelaDBKlasa(string konekcija)
        {
            _stringKonekcije = konekcija;
        }

        public bool DodajParcelu(ParcelaKlasa parcela)
        {
            int broj = 0;
            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            {
                SqlCommand cmd = new SqlCommand("DodajParcelu", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Naziv", parcela.Naziv);
                cmd.Parameters.AddWithValue("@Povrsina", parcela.Povrsina);
                cmd.Parameters.AddWithValue("@Lokacija", parcela.Lokacija);
                cmd.Parameters.AddWithValue("@KorisnikId", parcela.KorisnikId);

                conn.Open();
                broj = cmd.ExecuteNonQuery();
            }
            return broj > 0;
        }

        public bool IzmeniParcelu(ParcelaKlasa parcela)
        {
            int broj = 0;
            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            {
                SqlCommand cmd = new SqlCommand("IzmeniParcelu", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", parcela.Id);
                cmd.Parameters.AddWithValue("@Naziv", parcela.Naziv);
                cmd.Parameters.AddWithValue("@Povrsina", parcela.Povrsina);
                cmd.Parameters.AddWithValue("@Lokacija", parcela.Lokacija);

                conn.Open();
                broj = cmd.ExecuteNonQuery();
            }
            return broj > 0;
        }

        public bool ObrisiParcelu(int id)
        {
            int broj = 0;
            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            {
                SqlCommand cmd = new SqlCommand("ObrisiParcelu", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                broj = cmd.ExecuteNonQuery();
            }
            return broj > 0;
        }
        public DataTable UcitajSve()
        {
            DataTable tabela = new DataTable();
            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            {
                SqlCommand cmd = new SqlCommand("DajSveParcele", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(tabela);
            }
            return tabela;
        }
        public ParcelaKlasa DajParceluPoId(int id)
        {
            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            using (SqlCommand cmd = new SqlCommand("DajParceluPoId", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();

                using (var rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) return null;

                    return new ParcelaKlasa
                    {
                        Id = Convert.ToInt32(rd["Id"]),
                        Naziv = rd["Naziv"].ToString(),
                        Povrsina = Convert.ToDecimal(rd["Povrsina"]),
                        Lokacija = rd["Lokacija"] == DBNull.Value ? null : rd["Lokacija"].ToString(),
                        KorisnikId = rd["KorisnikId"] == DBNull.Value ? 0 : Convert.ToInt32(rd["KorisnikId"])
                    };
                }
            }
        }


    }
}
