using System.Data;        // omogućava rad sa DataSet, DataTable i DataRow
using KlasePodataka;      // uvoz sloja podataka (DB klase)

namespace PrezentacionaLogika   // sloj prezentacione logike (između UI i baze)
{
    public class FormaAktivnostStampaKlasa
    {
        private string _stringKonekcije;  // čuva connection string za pristup bazi

        // konstruktor – prima connection string i čuva ga u polju
        public FormaAktivnostStampaKlasa(string konekcija)
        {
            _stringKonekcije = konekcija;
        }

        // vraća sve aktivnosti kao DataSet (verovatno za štampanje pregleda)
        public DataSet DajPodatke()
        {
            return new SPAktivnostDBKlasa(_stringKonekcije).DajPregledAktivnosti();
        }

        // učitava aktivnosti određenog korisnika i vraća DataTable
        public DataTable UcitajAktivnosti(int korisnikId)
        {
            SPAktivnostDBKlasa db = new SPAktivnostDBKlasa(_stringKonekcije);
            return db.DajAktivnostiZaKorisnika(korisnikId);
        }

        // vraća sve aktivnosti za korisnika (isto kao UcitajAktivnosti, samo direktno)
        public DataTable DajSveAktivnosti(int korisnikId)
        {
            return new SPAktivnostDBKlasa(_stringKonekcije).DajAktivnostiZaKorisnika(korisnikId);
        }

        // pretraga aktivnosti po opisu (filter) za određenog korisnika
        // vraća samo prvu tabelu iz DataSet-a
        public DataTable PretraziPoOpisu(string opis, int korisnikId)
        {
            return new SPAktivnostDBKlasa(_stringKonekcije)
                        .DajAktivnostiPoOpisuZaKorisnika(opis, korisnikId)
                        .Tables[0];
        }
    }
}
