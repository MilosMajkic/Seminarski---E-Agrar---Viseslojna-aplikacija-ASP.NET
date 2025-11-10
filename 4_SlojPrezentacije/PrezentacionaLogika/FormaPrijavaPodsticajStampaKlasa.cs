using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using KlasePodataka;
using PoslovnaLogika;

namespace PrezentacionaLogika
{
    public class FormaPrijavaPodsticajStampaKlasa
    {
        private readonly string _stringKonekcije;

        public FormaPrijavaPodsticajStampaKlasa(string konekcija)
        {
            _stringKonekcije = konekcija;
        }

        public DataTable DajPrijave(string filter = "")
        {
            var ds = new SPPrijavaPodsticajDBKlasa(_stringKonekcije).DajPregledPrijavaZaPodsticaj();
            if (ds == null || ds.Tables.Count == 0) return new DataTable();

            var tabela = ds.Tables[0];

            if (!string.IsNullOrWhiteSpace(filter) && tabela.Columns.Contains("NazivParcele"))
            {
                var filtrirani = tabela.AsEnumerable()
                    .Where(r => ((r.Field<string>("NazivParcele") ?? string.Empty)
                                .IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0));
                return filtrirani.Any() ? filtrirani.CopyToDataTable() : tabela.Clone();
            }

            return tabela;
        }

        public DataTable DajSvePrijave(int korisnikId)
            => new SPPrijavaPodsticajDBKlasa(_stringKonekcije).DajPregledPrijavaZaKorisnika(korisnikId);

        public DataTable DajPrijavePoNazivuParcele(int korisnikId, string nazivParcele)
            => new SPPrijavaPodsticajDBKlasa(_stringKonekcije).DajPrijavePoNazivuParceleZaKorisnika(korisnikId, nazivParcele);

        /// <summary>
        /// Post-proces: dodaje kolone Koeficijent i UkupanIznos (Povrsina * CenaPoHa * K),
        /// gde je K izračunat prema pravilima iz XML-a i stvarnim aktivnostima u bazi.
        /// Pozovi pre DataBind().
        /// </summary>
        public void PrimeniKoeficijentNaTabelu(DataTable tabela)
        {
            if (tabela == null || tabela.Rows.Count == 0) return;

            var dbPrijava = new SPPrijavaPodsticajDBKlasa(_stringKonekcije);
            var dbMera = new SPPodsticajnaMeraDBKlasa(_stringKonekcije);
            var bl = new PrijavaPoslovnaKlasa();

            // Učitaj sve mere u mapu (Id -> CenaPoHektaru)
            var sveMere = dbMera.DajSve() ?? new List<KlasePodataka.Entiteti.PodsticajnaMeraKlasa>();
            var mapaCena = sveMere.ToDictionary(m => m.Id, m => m.CenaPoHektaru);

            if (!tabela.Columns.Contains("Koeficijent"))
                tabela.Columns.Add("Koeficijent", typeof(decimal));
            if (!tabela.Columns.Contains("UkupanIznos"))
                tabela.Columns.Add("UkupanIznos", typeof(decimal));

            foreach (DataRow r in tabela.Rows)
            {
                int parcelaId = SafeInt(r, "ParcelaId", "ParcelaID");
                int meraId = SafeInt(r, "PodsticajnaMeraId", "MeraId");
                DateTime datum = SafeDate(r, "Datum", "DatumPrijave");

                decimal povrsina = SafeDecimal(r, "PrijavljenaPovrsina", "Povrsina");
                decimal cenaPoHa = SafeDecimal(r, "CenaPoHa", "CenaPoHektaru");
                if (cenaPoHa <= 0 && meraId > 0 && mapaCena.TryGetValue(meraId, out var cena))
                    cenaPoHa = cena;

                int uradjeno = (parcelaId > 0 && datum != DateTime.MinValue)
                    ? dbPrijava.BrojUradjenihObaveznih(parcelaId, datum.Year)
                    : 0;

                decimal k = bl.ObracunajKoeficijent(uradjeno);
                decimal iznos = bl.IzracunajUkupanIznos(povrsina, cenaPoHa, uradjeno);

                r["Koeficijent"] = k;
                r["UkupanIznos"] = iznos;
            }
        }

        #region Helpers

        private static int SafeInt(DataRow r, params string[] cols)
        {
            foreach (var c in cols)
                if (r.Table.Columns.Contains(c) && r[c] != DBNull.Value)
                    return Convert.ToInt32(r[c]);
            return 0;
        }

        private static decimal SafeDecimal(DataRow r, params string[] cols)
        {
            foreach (var c in cols)
                if (r.Table.Columns.Contains(c) && r[c] != DBNull.Value)
                    try { return Convert.ToDecimal(r[c]); } catch { /* ignore */ }
            return 0m;
        }

        private static DateTime SafeDate(DataRow r, params string[] cols)
        {
            foreach (var c in cols)
                if (r.Table.Columns.Contains(c) && r[c] != DBNull.Value)
                    try { return Convert.ToDateTime(r[c]); } catch { /* ignore */ }
            return DateTime.MinValue;
        }

        #endregion
    }
}
