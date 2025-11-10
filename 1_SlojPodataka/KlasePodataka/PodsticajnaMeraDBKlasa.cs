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
    public class PodsticajnaMeraDBKlasa : TabelaKlasa
    {
        public PodsticajnaMeraDBKlasa(KonekcijaKlasa konekcija, string nazivTabele)
            : base(konekcija, nazivTabele) { }

        public DataSet DajSveMere()
        {
            return this.DajPodatke("SELECT * FROM PodsticajnaMera");
        }

        public bool DodajMeru(PodsticajnaMeraKlasa m)
        {
            string upit = $"INSERT INTO PodsticajnaMera (Naziv, CenaPoHektaru) VALUES ('{m.Naziv}', {m.CenaPoHektaru})";
            return this.IzvrsiAzuriranje(upit);
        }
    }
}
