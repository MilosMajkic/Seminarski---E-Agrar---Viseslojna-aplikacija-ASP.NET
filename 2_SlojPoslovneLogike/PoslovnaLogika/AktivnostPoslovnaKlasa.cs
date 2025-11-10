using System;
using System.Globalization;
using System.Linq;
using KlasePodataka.Entiteti;

namespace PoslovnaLogika
{
    public class AktivnostPoslovnaKlasa
    {
        public bool Validiraj(AktivnostKlasa aaktivnost, out string poruka)
        {
            var servis = new WSOgranicenja.OgranicenjaServis();
            poruka = "";

            // 1) Opis obavezan
            if (servis.OpisObavezan() && string.IsNullOrWhiteSpace(aaktivnost.Opis))
            {
                poruka = servis.PorukaOpis();
                return false;
            }
            else
            {

            }
            // 2) Budući datum zabranjen
            if (servis.ZabraniBuduciDatum() && aaktivnost.Datum > DateTime.Today)
            {
                poruka = servis.PorukaDatum();
                return false;
            }
            else
            {

            }

            // 3) Sezonska pravila (ako postoje za dati tip)
            var sezone = servis.DajSezonskaPravila() ?? Array.Empty<WSOgranicenja.SezonaDto>();
            var sezoneZaTip = sezone.Where(s => s.TipId == aaktivnost.TipAktivnostiId).ToArray();

            if (sezoneZaTip.Length > 0 && !DatumJeUSezoni(aaktivnost.Datum, sezoneZaTip))
            {
                // (Nema poruke u servisu za sezonu — pravimo smislen generički tekst)
                poruka = "Datum aktivnosti ne spada u dozvoljeni sezonski period za izabrani tip aktivnosti.";
                return false;
            }
            else
            {

            }

            return true;
        }

        /// <summary>
        /// Provera da li prosleđeni datum upada u bar jedan sezonski prozor (MM-dd) za dati tip.
        /// Podržava i slučaj kada prozor prelazi kraj godine (npr. 11-15 .. 02-10).
        /// </summary>
        private static bool DatumJeUSezoni(DateTime datum, WSOgranicenja.SezonaDto[] sezoneZaTip)
        {
            var mmdd = datum.ToString("MM-dd", CultureInfo.InvariantCulture);

            foreach (var s in sezoneZaTip)
            {
                var od = s.Od ?? "";
                var @do = s.Do ?? "";

                // "Normalan" prozor (od <= do), npr. 03-01 .. 06-30
                if (string.Compare(od, @do, StringComparison.Ordinal) <= 0)
                {
                    if (string.Compare(mmdd, od, StringComparison.Ordinal) >= 0 &&
                        string.Compare(mmdd, @do, StringComparison.Ordinal) <= 0)
                        return true;
                }
                else
                {
                    // Prozor prelazi Nov/Dec → Jan (npr. 11-15 .. 02-10)
                    if (string.Compare(mmdd, od, StringComparison.Ordinal) >= 0 ||
                        string.Compare(mmdd, @do, StringComparison.Ordinal) <= 0)
                        return true;
                }
            }

            return false;
        }
    }
}
