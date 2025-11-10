using System;
using System.Data;
using KlasePodataka;
using KlasePodataka.Entiteti;
using PoslovnaLogika;   // ⬅️ koristimo poslovnu logiku (validacija i obračuni)

namespace PrezentacionaLogika
{
    /// <summary>
    /// Klasa koja služi za unos prijava za podsticaje.
    /// Povezuje se sa bazom podataka i koristi poslovnu logiku za validaciju.
    /// </summary>
    public class FormaPrijavaPodsticajUnosKlasa
    {
        private readonly string _stringKonekcije;

        public FormaPrijavaPodsticajUnosKlasa(string konekcija)
        {
            _stringKonekcije = konekcija;
        }

        /// <summary>
        /// Vraća sve parcele za određenog korisnika.
        /// </summary>
        public DataTable UcitajParcele(int korisnikId)
            => new SPAktivnostDBKlasa(_stringKonekcije).DajParcelePoKorisniku(korisnikId);

        /// <summary>
        /// Učitava sve podsticajne mere iz baze i vraća ih u obliku DataTable (Id + Naziv).
        /// </summary>
        public DataTable UcitajMere()
        {
            var lista = new SPPodsticajnaMeraDBKlasa(_stringKonekcije).DajSve();

            var t = new DataTable();
            t.Columns.Add("Id", typeof(int));
            t.Columns.Add("Naziv", typeof(string));

            foreach (var m in lista)
                t.Rows.Add(m.Id, m.Naziv);

            return t;
        }

        /// <summary>
        /// Vraća površinu parcele na osnovu ID-a.
        /// </summary>
        public decimal DajPovrsinuParcele(int parcelaId)
            => new SPPrijavaPodsticajDBKlasa(_stringKonekcije).DajPovrsinuParcele(parcelaId);

        /// <summary>
        /// Snima prijavu u bazu uz validaciju u poslovnoj logici.
        /// - prvo validira podatke (npr. da površina ne prelazi površinu parcele),
        /// - zatim poziva metodu za snimanje u bazu,
        /// - na kraju UVEK prikazuje poruku iz XML-a; ako je moguće, doda i informaciju o koeficijentu.
        /// </summary>
        public bool Snimi(int parcelaId, int podsticajnaMeraId, decimal povrsina, DateTime datum, out string poruka)
        {
            // (opciono) iz baze uzimamo realnu površinu parcele da UI ne može da "promaši"
            decimal povrsinaParcele = DajPovrsinuParcele(parcelaId);

            // formiramo objekat prijave
            var prijava = new PrijavaZaPodsticajKlasa
            {
                ParcelaId = parcelaId,
                PodsticajnaMeraId = podsticajnaMeraId,
                Povrsina = povrsina,
                Datum = datum.Date
            };

            // 1) Validacija u poslovnoj logici (minimalna površina, preklapanje)
            var bl = new PrijavaPoslovnaKlasa();
            if (!bl.Validiraj(prijava, povrsinaParcele, out poruka))
                return false; // ako validacija padne, vraćamo false

            // 2) Snimanje u bazu
            var db = new SPPrijavaPodsticajDBKlasa(_stringKonekcije);
            bool ok = db.SnimiPrijavu(prijava);

            if (!ok)
            {
                poruka = "Greška pri čuvanju u bazu.";
                return false;
            }

            // 3) UVEK prikaži poruku iz XML-a (čak i kada je pun iznos)
            string xmlPoruka = bl.PorukaAkoNijePunIznos();

        

            poruka = "Uspešno sačuvano. " + xmlPoruka;
            return true;
        }
    }
}
