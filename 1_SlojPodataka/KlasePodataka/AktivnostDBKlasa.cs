using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data;
using DBUtils;                     //  biblioteka za rad sa bazom (sadrži TabelaKlasa, KonekcijaKlasa itd.)
using KlasePodataka.Entiteti;      //  model klase "AktivnostKlasa"

namespace KlasePodataka
{
    //  Klasa koja upravlja podacima o Aktivnostima (čitanje, upisivanje u bazu itd.)
    // Nasleđuje TabelaKlasa → znači da već ima metode za rad sa bazom (DajPodatke, IzvrsiAzuriranje...).
    public class AktivnostDBKlasa : TabelaKlasa
    {
        //  Konstruktor: prima konekciju i ime tabele, prosleđuje to bazi (TabelaKlasa).
        public AktivnostDBKlasa(KonekcijaKlasa konekcija, string nazivTabele)
            : base(konekcija, nazivTabele) { }

        //  Vraća sve aktivnosti iz baze kao DataSet.
        // Koristi već postojeću metodu iz TabelaKlasa: DajPodatke(sqlUpit).
        public DataSet DajSveAktivnosti()
        {
            return this.DajPodatke("SELECT * FROM Aktivnost");
        }

        //  Dodaje novu aktivnost u tabelu "Aktivnost".
        //  Trenutno se koristi string interpolacija → potencijal za SQL Injection.
        public bool DodajAktivnost(AktivnostKlasa a)
        {
            // Kreira SQL INSERT komandu sa vrednostima iz objekta "AktivnostKlasa"
            string upit = $"INSERT INTO Aktivnost (Opis, Datum, ParcelaId, TipAktivnostiId) " +
                          $"VALUES ('{a.Opis}', '{a.Datum:yyyy-MM-dd}', {a.ParcelaId}, {a.TipAktivnostiId})";

            // Izvršava SQL preko metode IzvrsiAzuriranje (nasleđene iz TabelaKlasa)
            return this.IzvrsiAzuriranje(upit);
        }
    }
}
