using KlasePodataka;   
using System;          
using System.Data;      

namespace PrezentacionaLogika   // sloj prezentacione logike
{
    public class FormaLoginKlasa
    {
        private string _stringKonekcije;   // konekcioni string ka bazi
        private string _korisnickoIme;     // korisničko ime koje unosi korisnik
        private string _sifra;             // lozinka koju unosi korisnik

        // svojstvo za korisničko ime (getter i setter)
        public string KorisnickoIme
        {
            get { return _korisnickoIme; }
            set { _korisnickoIme = value; }
        }

        // svojstvo za šifru (getter i setter)
        public string Sifra
        {
            get { return _sifra; }
            set { _sifra = value; }
        }

        // konstruktor – dobija string konekcije
        public FormaLoginKlasa(string novaKonekcija)
        {
            _stringKonekcije = novaKonekcija;
        }

        //  Provera da li postoji korisnik sa datim username + password
        public bool VazeciKorisnik()
        {
            SPKorisnikDBKlasa db = new SPKorisnikDBKlasa(_stringKonekcije);
            DataSet ds = db.DajKorisnikaPoKorisnickomImenuISifri(_korisnickoIme, _sifra);

            // ako ima bar jedan red u tabeli – korisnik postoji
            return ds.Tables[0].Rows.Count > 0;
        }

        //  Vraća ime i prezime korisnika (ako postoji)
        public string DajImePrezimeKorisnika()
        {
            SPKorisnikDBKlasa db = new SPKorisnikDBKlasa(_stringKonekcije);
            DataSet ds = db.DajKorisnikaPoKorisnickomImenuISifri(_korisnickoIme, _sifra);

            if (ds.Tables[0].Rows.Count > 0)
            {
                string ime = ds.Tables[0].Rows[0]["Ime"].ToString();
                string prezime = ds.Tables[0].Rows[0]["Prezime"].ToString();
                return ime + " " + prezime;
            }

            return ""; // ako korisnik nije pronađen
        }

        //  Vraća ID korisnika iz baze
        public int DajIdKorisnika()
        {
            int id = -1; // podrazumevano -1 (ako korisnik ne postoji)
            SPKorisnikDBKlasa db = new SPKorisnikDBKlasa(_stringKonekcije);
            DataSet ds = db.DajKorisnikaPoKorisnickomImenuISifri(_korisnickoIme, _sifra);

            if (ds.Tables[0].Rows.Count > 0)
            {
                id = Convert.ToInt32(ds.Tables[0].Rows[0]["Id"]);
            }

            return id;
        }
    }
}
