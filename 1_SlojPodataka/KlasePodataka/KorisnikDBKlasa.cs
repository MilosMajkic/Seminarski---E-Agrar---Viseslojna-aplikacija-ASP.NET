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
    public class KorisnikDBKlasa : TabelaKlasa
    {
        public KorisnikDBKlasa(KonekcijaKlasa konekcija, string nazivTabele)
            : base(konekcija, nazivTabele) { }

        public DataSet DajSveKorisnike()
        {
            return this.DajPodatke("SELECT * FROM Korisnik");
        }

        public bool DodajKorisnika(KorisnikKlasa k)
        {
            string upit = $"INSERT INTO Korisnik (Ime, Prezime, Email, Lozinka) VALUES ('{k.Ime}', '{k.Prezime}', '{k.Email}', '{k.Lozinka}')";
            return this.IzvrsiAzuriranje(upit);
        }
    }
}
