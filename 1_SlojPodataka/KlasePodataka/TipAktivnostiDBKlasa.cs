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
    public class TipAktivnostiDBKlasa : TabelaKlasa
    {
        public TipAktivnostiDBKlasa(KonekcijaKlasa konekcija, string nazivTabele)
            : base(konekcija, nazivTabele) { }

        public DataSet DajSveTipove()
        {
            return this.DajPodatke("SELECT * FROM TipAktivnosti");
        }

        public bool DodajTip(TipAktivnostiKlasa t)
        {
            string upit = $"INSERT INTO TipAktivnosti (Naziv) VALUES ('{t.Naziv}')";
            return this.IzvrsiAzuriranje(upit);
        }

    }
}
