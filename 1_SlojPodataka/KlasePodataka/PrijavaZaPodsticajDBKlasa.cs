using DBUtils;
using KlasePodataka.Entiteti;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlasePodataka
{
    public class PrijavaZaPodsticajDBKlasa : TabelaKlasa
    {
        public PrijavaZaPodsticajDBKlasa(KonekcijaKlasa konekcija, string nazivTabele)
            : base(konekcija, nazivTabele)
        {
        }

        public DataSet DajSvePrijave()
        {
            return this.DajPodatke("SELECT * FROM PrijavaZaPodsticaj");
        }

        public bool DodajPrijavu(PrijavaZaPodsticajKlasa p)
        {
            string upit = $"INSERT INTO PrijavaZaPodsticaj (ParcelaId, PodsticajnaMeraId, Povrsina, Datum) " +
                          $"VALUES ({p.ParcelaId}, {p.PodsticajnaMeraId}, {p.Povrsina}, '{p.Datum:yyyy-MM-dd}')";
            return this.IzvrsiAzuriranje(upit);
        }

        public bool IzmeniPrijavu(PrijavaZaPodsticajKlasa p)
        {
            string upit = $"UPDATE PrijavaZaPodsticaj SET ParcelaId = {p.ParcelaId}, " +
                          $"PodsticajnaMeraId = {p.PodsticajnaMeraId}, Povrsina = {p.Povrsina}, " +
                          $"Datum = '{p.Datum:yyyy-MM-dd}' WHERE Id = {p.Id}";
            return this.IzvrsiAzuriranje(upit);
        }

        public bool ObrisiPrijavu(int id)
        {
            string upit = $"DELETE FROM PrijavaZaPodsticaj WHERE Id = {id}";
            return this.IzvrsiAzuriranje(upit);
        }
       

    }
}
