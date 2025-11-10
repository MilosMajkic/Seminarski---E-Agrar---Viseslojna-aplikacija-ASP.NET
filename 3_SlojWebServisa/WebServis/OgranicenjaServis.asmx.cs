using System;
using System.Linq;
using System.Web.Services;
using System.Globalization;
using System.Xml.Linq;

namespace WebServis
{
    /// <summary>
    /// DTO klasa koja predstavlja sezonsko pravilo za neku aktivnost (iz XML-a).
    /// </summary>
    public class SezonaDto
    {
        public int TipId { get; set; }   // ID tipa aktivnosti
        public string Od { get; set; }   // Početak sezone ("MM-dd")
        public string Do { get; set; }   // Kraj sezone ("MM-dd")
        public string Opis { get; set; } // Tekstualni opis iz XML-a
    }

    /// <summary>
    /// DTO klasa koja predstavlja obaveznu aktivnost za prijavu podsticaja (iz XML-a).
    /// </summary>
    public class ObaveznaAktivnostDto
    {
        public int TipId { get; set; }    // ID aktivnosti
        public string Naziv { get; set; } // Naziv aktivnosti (inner text)
    }

    /// <summary>
    /// Web servis koji čita ograničenja i pravila iz XML fajlova.
    /// Koristi se za validaciju unosa aktivnosti i prijava za podsticaje.
    /// </summary>
    [WebService(Namespace = "http://tvojprojekat.rs/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class OgranicenjaServis : WebService
    {
        // Putanje do XML fajlova (na serveru)
        private string XmlAktivnost => Server.MapPath("~/XML/OgranicenjaAktivnost.xml");
        private string XmlPrijava => Server.MapPath("~/XML/OgranicenjaPrijavaZaPodsticaj.xml");

        #region Helpers

        /// <summary>
        /// Učitava XML dokument sa zadate putanje.
        /// </summary>
        private static XDocument LoadXml(string path) => XDocument.Load(path);

        /// <summary>
        /// Čita vrednost elementa (string) iz XML-a na osnovu putanje elemenata.
        /// </summary>
        private static string ReadScalar(XDocument doc, params string[] path)
        {
            XElement cur = doc.Root;
            foreach (var p in path)
                cur = cur?.Element(p);
            return cur?.Value ?? string.Empty;
        }

        /// <summary>
        /// Čita bool vrednost iz XML-a.
        /// </summary>
        private static bool ReadBool(XDocument doc, params string[] path)
            => bool.Parse(ReadScalar(doc, path));

        /// <summary>
        /// Čita decimal vrednost iz XML-a.
        /// </summary>
        private static decimal ReadDecimal(XDocument doc, params string[] path)
            => decimal.Parse(ReadScalar(doc, path), CultureInfo.InvariantCulture);

        #endregion

        // ===========================
        //  AKTIVNOST (READ-ONLY)
        // ===========================

        [WebMethod(Description = "Da li je opis obavezan za unos aktivnosti (iz XML-a).")]
        public bool OpisObavezan()
        {
            var doc = LoadXml(XmlAktivnost);
            return ReadBool(doc, "Aktivnost", "OpisObavezan");
        }

        [WebMethod(Description = "Tekst poruke za obavezan opis (iz XML-a).")]
        public string PorukaOpis()
        {
            var doc = LoadXml(XmlAktivnost);
            return ReadScalar(doc, "Aktivnost", "PorukaOpis");
        }

        [WebMethod(Description = "Da li je zabranjen budući datum (iz XML-a).")]
        public bool ZabraniBuduciDatum()
        {
            var doc = LoadXml(XmlAktivnost);
            return ReadBool(doc, "Aktivnost", "ZabraniBuduciDatum");
        }

        [WebMethod(Description = "Tekst poruke za nevalidan datum (iz XML-a).")]
        public string PorukaDatum()
        {
            var doc = LoadXml(XmlAktivnost);
            return ReadScalar(doc, "Aktivnost", "PorukaDatum");
        }

        [WebMethod(Description = "Vraća sezonska pravila za aktivnosti (lista sezona po tipId).")]
        public SezonaDto[] DajSezonskaPravila()
        {
            var doc = LoadXml(XmlAktivnost);
            var arr = doc.Root?
                .Element("Aktivnost")?
                .Element("SezonskaPravila")?
                .Elements("Sezona")
                .Select(x => new SezonaDto
                {
                    TipId = (int)x.Attribute("tipId"),
                    Od = (string)x.Attribute("od"),
                    Do = (string)x.Attribute("do"),
                    Opis = (x.Value ?? "").Trim()
                })
                .ToArray() ?? new SezonaDto[0];

            return arr;
        }

        // =====================================
        //  PRIJAVA ZA PODSTICAJ (READ-ONLY)
        // =====================================

        [WebMethod(Description = "Minimalna površina za prijavu (iz XML-a).")]
        public decimal MinimalnaPovrsina()
        {
            var doc = LoadXml(XmlPrijava);
            return ReadDecimal(doc, "PrijavaZaPodsticaj", "MinimalnaPovrsina");
        }

        [WebMethod(Description = "Da li je dozvoljeno preklapanje površina (iz XML-a).")]
        public bool DozvoliPreklapanje()
        {
            var doc = LoadXml(XmlPrijava);
            return ReadBool(doc, "PrijavaZaPodsticaj", "DozvoliPreklapanje");
        }

        [WebMethod(Description = "Poruka greške vezana za preklapanje/površinu (iz XML-a).")]
        public string PorukaPreklapanje()
        {
            var doc = LoadXml(XmlPrijava);
            return ReadScalar(doc, "PrijavaZaPodsticaj", "PorukaGreske");
        }

        [WebMethod(Description = "Da li je za pun iznos potrebno da SVE obavezne aktivnosti budu urađene (iz XML-a).")]
        public bool FullAmountRequiresAll()
        {
            var doc = LoadXml(XmlPrijava);
            var el = doc.Root?.Element("PrijavaZaPodsticaj")?.Element("ObavezneAktivnosti");
            if (el == null) return false;
            var attr = el.Attribute("fullAmountRequiresAll");
            return attr != null && bool.Parse(attr.Value);
        }

        [WebMethod(Description = "Vraća listu obaveznih aktivnosti (tipId + naziv) iz XML-a.")]
        public ObaveznaAktivnostDto[] ObavezneAktivnosti()
        {
            var doc = LoadXml(XmlPrijava);
            var arr = doc.Root?
                .Element("PrijavaZaPodsticaj")?
                .Element("ObavezneAktivnosti")?
                .Elements("Aktivnost")
                .Select(x => new ObaveznaAktivnostDto
                {
                    TipId = (int)x.Attribute("tipId"),
                    Naziv = (x.Value ?? "").Trim()
                })
                .ToArray() ?? new ObaveznaAktivnostDto[0];

            return arr;
        }

        [WebMethod(Description = "Da li je dozvoljeno delimično odobrenje iznosa (iz XML-a).")]
        public bool DelimicnoOdobrenjeDozvoljeno()
        {
            var doc = LoadXml(XmlPrijava);
            var el = doc.Root?.Element("PrijavaZaPodsticaj")?.Element("DelimicnoOdobrenje");
            if (el == null) return false;
            var attr = el.Attribute("dozvoljeno");
            return attr != null && bool.Parse(attr.Value);
        }

        [WebMethod(Description = "Način delimičnog odobrenja (npr. PoProcentu).")]
        public string DelimicnoOdobrenjeNacin()
        {
            var doc = LoadXml(XmlPrijava);
            return ReadScalar(doc, "PrijavaZaPodsticaj", "DelimicnoOdobrenje", "Nacin");
        }

        [WebMethod(Description = "Procenat po aktivnosti za delimično odobrenje (npr. 0.25).")]
        public decimal ProcenatPoAktivnosti()
        {
            var doc = LoadXml(XmlPrijava);
            return ReadDecimal(doc, "PrijavaZaPodsticaj", "DelimicnoOdobrenje", "ProcenatPoAktivnosti");
        }

        [WebMethod(Description = "Poruka koja se prikazuje kada nisu ispunjene sve obavezne aktivnosti.")]
        public string PorukaAkoNijePuno()
        {
            var doc = LoadXml(XmlPrijava);
            return ReadScalar(doc, "PrijavaZaPodsticaj", "DelimicnoOdobrenje", "PorukaAkoNijePuno");
        }
    }
}
