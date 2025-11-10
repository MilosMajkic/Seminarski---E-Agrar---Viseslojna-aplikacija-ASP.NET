using System;                         
using System.Collections.Generic;     
using System.Data;                     
using KlasePodataka;                  
using KlasePodataka.Entiteti;         
using PoslovnaLogika;                

namespace PrezentacionaLogika           // sloj prezentacione logike
{
    public class FormaAktivnostUnosKlasa
    {
        private readonly string _stringKonekcije; // čuva connection string za bazu

        // konstruktor – prima konekcioni string
        public FormaAktivnostUnosKlasa(string konekcija)
        {
            _stringKonekcije = konekcija;
        }

        //glavna metoda za snimanje aktivnosti
        // - prvo radi validaciju preko poslovne logike
        // - ako je sve ok, snima u bazu
        public bool Snimi(int parcelaId, int tipAktivnostiId, string opis, DateTime datum, out string poruka)
        {
            // kreira se objekat AktivnostKlasa
            var aktivnost = new AktivnostKlasa
            {
                ParcelaId = parcelaId,
                TipAktivnostiId = tipAktivnostiId,
                Opis = opis,
                Datum = datum.Date  // uzimamo samo datum (bez vremena)
            };

            // 1) Validacija u poslovnoj logici (BL sloj)
            var bl = new AktivnostPoslovnaKlasa();
            if (!bl.Validiraj(aktivnost, out poruka))
                return false; // ako validacija ne uspe, metoda se prekida

            // 2) Ako je validacija prošla, snimamo u bazu
            var db = new SPAktivnostDBKlasa(_stringKonekcije);
            bool ok = db.SnimiNovuAktivnost(aktivnost);

            // vraćamo poruku zavisno od uspešnosti
            poruka = ok ? "Uspešno sačuvano." : "Greška pri čuvanju u bazu.";
            return ok;
        }

        // učitava parcele korisnika (za dropdown u formi)
        public DataTable UcitajParcele(int korisnikId)
        {
            return new SPAktivnostDBKlasa(_stringKonekcije).DajParcelePoKorisniku(korisnikId);
        }

        // učitava sve tipove aktivnosti (za izbor tipa aktivnosti)
        public DataTable UcitajTipoveAktivnosti()
        {
            var db = new SPTipAktivnostiDBKlasa(_stringKonekcije); // pristup DB sloju
            List<TipAktivnostiKlasa> svi = db.DajSve(); // dobija listu svih tipova aktivnosti

            // pravimo DataTable za prikaz u UI
            var tabela = new DataTable();
            tabela.Columns.Add("Id", typeof(int));
            tabela.Columns.Add("Naziv", typeof(string));

            // punimo tabelu podacima iz liste
            foreach (var tip in svi)
                tabela.Rows.Add(tip.Id, tip.Naziv);

            return tabela; // vraćamo tabelu za UI
        }
    }
}
