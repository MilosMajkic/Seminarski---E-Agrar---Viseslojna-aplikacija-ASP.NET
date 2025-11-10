using System;
using System.Linq;
using KlasePodataka.Entiteti;

namespace PoslovnaLogika
{
    public class PrijavaPoslovnaKlasa
    {
        /// <summary>
        /// Osnovna validacija prijave (površina, preklapanje prema XML poruci).
        /// </summary>
        public bool Validiraj(PrijavaZaPodsticajKlasa prijava, decimal povrsinaParcele, out string poruka)
        {
            var servis = new WSOgranicenja.OgranicenjaServis();
            poruka = "";

            // 1) Minimalna površina
            var min = servis.MinimalnaPovrsina();
            if (prijava.Povrsina < min)
            {
                poruka = $"Minimalna površina je {min} ha.";
                return false;
            }

            // 2) Preklapanje/Površina > površine parcele (ako je zabranjeno)
            if (!servis.DozvoliPreklapanje() && prijava.Povrsina > povrsinaParcele)
            {
                poruka = servis.PorukaPreklapanje();
                return false;
            }

            return true;
        }

        /// <summary>
        /// Izračun koeficijenta na osnovu broja urađenih obaveznih aktivnosti i pravila iz XML-a.
        /// - Ako je fullAmountRequiresAll=true i delimično NIJE dozvoljeno → 1 ili 0
        /// - Ako je delimično dozvoljeno i nacin=PoProcentu → brojUradjenih * ProcenatPoAktivnosti (max 1)
        /// Napomena: brojUradjenih treba da izračuna Data sloj prema stvarnim aktivnostima u bazi
        /// za datu parcelu i godinu (ovo je čista BL logika).
        /// </summary>
        public decimal ObracunajKoeficijent(int brojUradjenihObaveznih)
        {
            var servis = new WSOgranicenja.OgranicenjaServis();

            var obavezne = servis.ObavezneAktivnosti() ?? Array.Empty<WSOgranicenja.ObaveznaAktivnostDto>();
            int ukupno = obavezne.Length;
            if (ukupno <= 0)
                return 1m; // Ako nema liste obaveznih u XML-u, tretiramo kao 100%

            bool requiresAll = servis.FullAmountRequiresAll();
            bool allowPartial = servis.DelimicnoOdobrenjeDozvoljeno();

            if (requiresAll && !allowPartial)
            {
                return (brojUradjenihObaveznih >= ukupno) ? 1m : 0m;
            }

            if (allowPartial &&
                string.Equals(servis.DelimicnoOdobrenjeNacin(), "PoProcentu", StringComparison.OrdinalIgnoreCase))
            {
                var perAct = servis.ProcenatPoAktivnosti(); // npr. 0.25
                var k = perAct * Math.Min(brojUradjenihObaveznih, ukupno);
                return k > 1m ? 1m : (k < 0m ? 0m : k);
            }

            // Default fallback: sve ili ništa
            return (brojUradjenihObaveznih >= ukupno) ? 1m : 0m;
        }

        /// <summary>
        /// Pomoćna: izračun ukupnog iznosa = Povrsina * CenaPoHektaru * Koeficijent
        /// </summary>
        public decimal IzracunajUkupanIznos(decimal povrsina, decimal cenaPoHektaru, int brojUradjenihObaveznih)
        {
            var k = ObracunajKoeficijent(brojUradjenihObaveznih);
            return Math.Round(povrsina * cenaPoHektaru * k, 2);
        }

        /// <summary>
        /// Pomoćna poruka kada nije pun iznos (ako želiš da prikažeš korisniku razlog).
        /// </summary>
        public string PorukaAkoNijePunIznos()
        {
            var servis = new WSOgranicenja.OgranicenjaServis();
            // Ako postoji poruka u XML-u, vrati je; inače generiši podrazumevanu.
            var msg = servis.PorukaAkoNijePuno();
            return string.IsNullOrWhiteSpace(msg)
                ? "Bez svih obaveznih aktivnosti ne odobrava se ceo iznos; iznos se obračunava srazmerno."
                : msg;
        }
    }
}
