using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using DBUtils;
using KlasePodataka.Entiteti;

namespace KlasePodataka
{
    public class ParcelaDBKlasa : TabelaKlasa
    {
        public ParcelaDBKlasa(KonekcijaKlasa konekcija, string nazivTabele)
            : base(konekcija, nazivTabele)
        {
        }

        public DataSet DajSveParcele()
        {
            return this.DajPodatke("SELECT * FROM Parcela");
        }

        public bool DodajParcelu(ParcelaKlasa p)
        {
            string upit = $"INSERT INTO Parcela (Naziv, Povrsina, Lokacija, KorisnikId) " +
                          $"VALUES ('{p.Naziv}', {p.Povrsina}, '{p.Lokacija}', {p.KorisnikId})";
            return this.IzvrsiAzuriranje(upit);
        }

        public bool IzmeniParcelu(ParcelaKlasa p)
        {
            string upit = $"UPDATE Parcela SET Naziv = '{p.Naziv}', Povrsina = {p.Povrsina}, Lokacija = '{p.Lokacija}' WHERE Id = {p.Id}";
            return this.IzvrsiAzuriranje(upit);
        }

        public bool ObrisiParcelu(int id)
        {
            string upit = $"DELETE FROM Parcela WHERE Id = {id}";
            return this.IzvrsiAzuriranje(upit);
        }

    }
}
