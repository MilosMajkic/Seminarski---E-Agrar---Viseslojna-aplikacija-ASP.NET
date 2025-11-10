using KlasePodataka;
using KlasePodataka.Entiteti;
using System;
using System.Data;

namespace PrezentacionaLogika
{
    public class FormaPrijavaPodsticajEditKlasa
    {
        private string _stringKonekcije; // konekcioni string za bazu

        // konstruktor – prima konekciju i čuva je za dalje
        public FormaPrijavaPodsticajEditKlasa(string konekcija)
        {
            _stringKonekcije = konekcija;
        }

        // vraća sve prijave za podsticaj (pregled svih)
        public DataSet DajSvePrijave()
        {
            return new SPPrijavaPodsticajDBKlasa(_stringKonekcije).DajPregledPrijavaZaPodsticaj();
        }

        // vraća prijave za jednog korisnika (DataTable)
        public DataTable DajPrijaveZaKorisnika(int korisnikId)
        {
            return new SPPrijavaPodsticajDBKlasa(_stringKonekcije).DajPregledPrijavaZaKorisnika(korisnikId);
        }

        // isto kao prethodna metoda, vraća prijave za korisnika
        public DataTable DajPrijave(int korisnikId)
        {
            return new SPPrijavaPodsticajDBKlasa(_stringKonekcije).DajPregledPrijavaZaKorisnika(korisnikId);
        }

        // briše prijavu po ID-u
        public bool Obrisi(int id)
        {
            return new SPPrijavaPodsticajDBKlasa(_stringKonekcije).ObrisiPrijavu(id);
        }

        // učitava sve parcele
        public DataTable UcitajParcele()
        {
            return new SPParcelaDBKlasa(_stringKonekcije).UcitajSve();
        }

        // učitava sve podsticajne mere
        public DataTable UcitajPodsticajneMere()
        {
            return new SPPodsticajnaMeraDBKlasa(_stringKonekcije).UcitajSve();
        }

        // vraća prijavu za podsticaj po ID-u
        public PrijavaZaPodsticajKlasa DajPoId(int id)
        {
            return new SPPrijavaPodsticajDBKlasa(_stringKonekcije).UcitajPoId(id);
        }

        // vraća površinu određene parcele
        public decimal DajPovrsinuParcele(int parcelaId)
        {
            return new SPPrijavaPodsticajDBKlasa(_stringKonekcije).DajPovrsinuParcele(parcelaId);
        }

        // izmena postojeće prijave
        public bool Izmeni(int id, int parcelaId, int meraId, decimal povrsina, DateTime datum)
        {
            // kreiramo objekat prijave i punimo podacima
            PrijavaZaPodsticajKlasa prijava = new PrijavaZaPodsticajKlasa
            {
                Id = id,
                ParcelaId = parcelaId,
                PodsticajnaMeraId = meraId,
                Povrsina = povrsina,
                Datum = datum
            };

            // prosleđujemo objekt bazi na izmenu
            return new SPPrijavaPodsticajDBKlasa(_stringKonekcije).IzmeniPrijavu(prijava);
        }
    }
}
