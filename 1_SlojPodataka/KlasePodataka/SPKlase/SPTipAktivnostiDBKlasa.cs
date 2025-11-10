using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using KlasePodataka.Entiteti;

namespace KlasePodataka
{
    public class SPTipAktivnostiDBKlasa
    {
        private string _stringKonekcije;

        public SPTipAktivnostiDBKlasa(string stringKonekcije)
        {
            _stringKonekcije = stringKonekcije;
        }

        public bool DodajTip(TipAktivnostiKlasa tip)
        {
            bool uspesno = false;

            using (SqlConnection konekcija = new SqlConnection(_stringKonekcije))
            {
                SqlCommand komanda = new SqlCommand("DodajTipAktivnosti", konekcija);
                komanda.CommandType = CommandType.StoredProcedure;

                komanda.Parameters.AddWithValue("@Naziv", tip.Naziv);

                konekcija.Open();
                int broj = komanda.ExecuteNonQuery();
                uspesno = broj > 0;
            }

            return uspesno;
        }

        public bool IzmeniTip(TipAktivnostiKlasa tip)
        {
            bool uspesno = false;

            using (SqlConnection konekcija = new SqlConnection(_stringKonekcije))
            {
                SqlCommand komanda = new SqlCommand("IzmeniTipAktivnosti", konekcija);
                komanda.CommandType = CommandType.StoredProcedure;

                komanda.Parameters.AddWithValue("@Id", tip.Id);
                komanda.Parameters.AddWithValue("@Naziv", tip.Naziv);

                konekcija.Open();
                int broj = komanda.ExecuteNonQuery();
                uspesno = broj > 0;
            }

            return uspesno;
        }

        public bool ObrisiTip(int id)
        {
            bool uspesno = false;

            using (SqlConnection konekcija = new SqlConnection(_stringKonekcije))
            {
                SqlCommand komanda = new SqlCommand("ObrisiTipAktivnosti", konekcija);
                komanda.CommandType = CommandType.StoredProcedure;

                komanda.Parameters.AddWithValue("@Id", id);

                konekcija.Open();
                int broj = komanda.ExecuteNonQuery();
                uspesno = broj > 0;
            }

            return uspesno;
        }

        public List<TipAktivnostiKlasa> DajSve()
        {
            List<TipAktivnostiKlasa> lista = new List<TipAktivnostiKlasa>();

            using (SqlConnection konekcija = new SqlConnection(_stringKonekcije))
            {
                SqlCommand komanda = new SqlCommand("DajSveTipoveAktivnosti", konekcija);
                komanda.CommandType = CommandType.StoredProcedure;

                konekcija.Open();
                SqlDataReader reader = komanda.ExecuteReader();

                while (reader.Read())
                {
                    TipAktivnostiKlasa tip = new TipAktivnostiKlasa
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Naziv = reader["Naziv"].ToString()
                    };

                    lista.Add(tip);
                }
            }

            return lista;
        }
    }
}
