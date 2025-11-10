using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlasePodataka.Entiteti
{
    /// <summary>
    /// Entitet koji predstavlja jednu aktivnost na parceli.
    /// Ovo je samo "podatkovna klasa" (DTO) bez logike.
    /// </summary>
    public class AktivnostKlasa
    {
        /// <summary>
        /// Jedinstveni identifikator aktivnosti (primarni ključ u bazi).
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Tekstualni opis aktivnosti (npr. "oranje", "prskanje").
        /// Validacija opisa zavisi od poslovnih pravila (npr. da li je obavezan).
        /// </summary>
        public string Opis { get; set; }

        /// <summary>
        /// Datum kada je aktivnost izvršena.
        /// U poslovnoj logici se proverava da li je datum budući
        /// ili da li upada u dozvoljenu sezonu za dati tip aktivnosti.
        /// </summary>
        public DateTime Datum { get; set; }

        /// <summary>
        /// Id parcele na kojoj je izvršena aktivnost (FK prema tabeli Parcela).
        /// </summary>
        public int ParcelaId { get; set; }

        /// <summary>
        /// Id tipa aktivnosti (FK prema tabeli TipAktivnosti).
        /// Na osnovu ovog ID-a se u BL proverava koje sezonske restrikcije važe.
        /// </summary>
        public int TipAktivnostiId { get; set; }
    }
}
