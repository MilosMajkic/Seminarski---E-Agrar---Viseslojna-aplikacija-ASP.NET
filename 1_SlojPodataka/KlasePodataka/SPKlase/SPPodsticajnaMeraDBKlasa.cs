using KlasePodataka.Entiteti;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace KlasePodataka
{
    public class SPPodsticajnaMeraDBKlasa
    {
        private string _stringKonekcije;

        public SPPodsticajnaMeraDBKlasa(string konekcija)
        {
            _stringKonekcije = konekcija;
        }

        public List<PodsticajnaMeraKlasa> DajSve()
        {
            List<PodsticajnaMeraKlasa> lista = new List<PodsticajnaMeraKlasa>();

            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM PodsticajnaMera", conn);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new PodsticajnaMeraKlasa
                        {
                            Id = (int)reader["Id"],
                            Naziv = reader["Naziv"].ToString(),
                            CenaPoHektaru = (decimal)reader["CenaPoHektaru"]
                        });
                    }
                }
            }

            return lista;
        }
        public DataTable UcitajSve()
        {
            DataTable tabela = new DataTable();
            using (SqlConnection conn = new SqlConnection(_stringKonekcije))
            {
                SqlCommand cmd = new SqlCommand("DajSvePodsticajneMere", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(tabela);
            }
            return tabela;
        }
    }
}
