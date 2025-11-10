using KlasePodataka;                 // uvozimo sloj podataka
using KlasePodataka.Entiteti;        // uvozimo entitete (model klase)
using System;                        // osnovne .NET klase
using System.Collections.Generic;    // generičke kolekcije (npr. List<T>)
using System.Data;                   // rad sa DataTable i DataSet

namespace PrezentacionaLogika          // sloj prezentacione logike
{
    public class FormaAktivnostEditKlasa
    {
        private string _stringKonekcije;  // čuva connection string za bazu

        // konstruktor – prima string konekcije i čuva ga za dalje korišćenje
        public FormaAktivnostEditKlasa(string konekcija)
        {
            _stringKonekcije = konekcija;
        }

        // vraća sve aktivnosti određenog korisnika u vidu DataTable
        public DataTable DajSveAktivnosti(int korisnikId)
        {
            return new SPAktivnostDBKlasa(_stringKonekcije).DajAktivnostiZaKorisnika(korisnikId);
        }

        // briše aktivnost po ID-u, vraća true/false da li je uspešno
        public bool Obrisi(int id)
        {
            return new SPAktivnostDBKlasa(_stringKonekcije).ObrisiAktivnost(id);
        }

        // vraća jednu aktivnost po ID-u (traži je u tabeli)
        public AktivnostKlasa DajAktivnostPoId(int id)
        {
            DataSet ds = new SPAktivnostDBKlasa(_stringKonekcije).DajSveAktivnosti(); // učitava sve aktivnosti
            DataTable tabela = ds.Tables[0]; // uzima prvu tabelu
            foreach (DataRow red in tabela.Rows) // prolazi kroz redove
            {
                if (Convert.ToInt32(red["AktivnostId"]) == id) // traži red sa tim ID-jem
                {
                    return new AktivnostKlasa
                    {
                        Id = id,
                        Opis = red["Opis"].ToString(),
                        Datum = Convert.ToDateTime(red["Datum"]),
                        ParcelaId = Convert.ToInt32(red["ParcelaId"]),
                        TipAktivnostiId = 0 // ovde bi trebalo dodati ako postoji u view-u
                    };
                }
            }
            return null; // ako nije pronašao, vraća null
        }

        //  učitava sve parcele određenog korisnika
        public DataTable UcitajParcele(int korisnikId)
        {
            return new SPAktivnostDBKlasa(_stringKonekcije).DajParcelePoKorisniku(korisnikId);
        }

        // učitava sve tipove aktivnosti i vraća kao DataTable
        public DataTable UcitajTipoveAktivnosti()
        {
            var db = new SPTipAktivnostiDBKlasa(_stringKonekcije); // pristup DB klasi
            var lista = db.DajSve(); // dobija listu tipova aktivnosti
            DataTable tabela = new DataTable(); // pravi novu tabelu u memoriji
            tabela.Columns.Add("Id", typeof(int));
            tabela.Columns.Add("Naziv", typeof(string));

            foreach (var tip in lista) // puni tabelu podacima
            {
                tabela.Rows.Add(tip.Id, tip.Naziv);
            }

            return tabela; // vraća tabelu
        }

        // menja postojeću aktivnost
        public bool Izmeni(int id, string opis, DateTime datum, int parcelaId, int tipId)
        {
            AktivnostKlasa a = new AktivnostKlasa
            {
                Id = id,
                Opis = opis,
                Datum = datum,
                ParcelaId = parcelaId,
                TipAktivnostiId = tipId
            };

            return new SPAktivnostDBKlasa(_stringKonekcije).IzmeniAktivnost(a); // poziv na DB sloj da izvrši izmenu
        }
    }
}
