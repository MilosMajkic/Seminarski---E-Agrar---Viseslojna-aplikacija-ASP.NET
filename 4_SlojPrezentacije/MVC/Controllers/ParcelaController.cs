using System;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web.Mvc;
using System.Data.SqlClient;
using KlasePodataka;               // SPParcelaDBKlasa, SPKorisnikDBKlasa
using KlasePodataka.Entiteti;      // ParcelaKlasa

namespace MVC.Controllers
{
    public class ParcelaController : Controller
    {
        private readonly SPParcelaDBKlasa _spParcela;
        private readonly SPKorisnikDBKlasa _spKorisnik;

        public ParcelaController()
        {
            var cs = ConfigurationManager.ConnectionStrings["NasaKonekcija"].ConnectionString;
            _spParcela = new SPParcelaDBKlasa(cs);
            _spKorisnik = new SPKorisnikDBKlasa(cs);
        }

        // GET: /Parcela
        public ActionResult Index()
        {
            var dt = _spParcela.UcitajSve();            // DataTable
            var model = dt.AsEnumerable().Select(r => new ParcelaKlasa
            {
                Id = SafeInt(r, "Id"),
                Naziv = SafeString(r, "Naziv"),
                Povrsina = SafeDecimal(r, "Povrsina"),
                Lokacija = SafeString(r, "Lokacija"),
                KorisnikId = SafeInt(r, "KorisnikId")
            }).ToList();

            return View(model);
        }

        // GET: /Parcela/Create
        public ActionResult Create()
        {
            ViewBag.Korisnici = UcitajKorisnikeSelect();
            return View(new ParcelaKlasa());
        }

        // POST: /Parcela/Create
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Create(ParcelaKlasa model)
        {
            if (string.IsNullOrWhiteSpace(model.Naziv))
                ModelState.AddModelError("Naziv", "Naziv je obavezan.");
            if (model.Povrsina <= 0)
                ModelState.AddModelError("Povrsina", "Površina mora biti > 0.");
            if (model.KorisnikId <= 0)
                ModelState.AddModelError("KorisnikId", "Morate izabrati korisnika.");

            if (!ModelState.IsValid)
            {
                ViewBag.Korisnici = UcitajKorisnikeSelect();
                return View(model);
            }

            try
            {
                if (_spParcela.DodajParcelu(model))
                {
                    TempData["ok"] = "Parcela je uspešno dodata.";
                    return RedirectToAction("Index");
                }
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                ModelState.AddModelError("Naziv", "Parcela sa tim nazivom već postoji.");
            }

            ModelState.AddModelError("", "Greška pri dodavanju parcele.");
            ViewBag.Korisnici = UcitajKorisnikeSelect();
            return View(model);
        }

        // GET: /Parcela/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);

            var ent = _spParcela.DajParceluPoId(id.Value);
            if (ent == null)
                return HttpNotFound();

            ViewBag.Korisnici = UcitajKorisnikeSelect(selectedId: ent.KorisnikId);
            return View(ent);
        }

        // POST: /Parcela/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Edit(ParcelaKlasa model)
        {
            if (string.IsNullOrWhiteSpace(model.Naziv))
                ModelState.AddModelError("Naziv", "Naziv je obavezan.");
            if (model.Povrsina <= 0)
                ModelState.AddModelError("Povrsina", "Površina mora biti > 0.");
            if (model.KorisnikId <= 0)
                ModelState.AddModelError("KorisnikId", "Morate izabrati korisnika.");

            if (!ModelState.IsValid)
            {
                ViewBag.Korisnici = UcitajKorisnikeSelect(selectedId: model.KorisnikId);
                return View(model);
            }

            try
            {
                if (_spParcela.IzmeniParcelu(model))
                {
                    TempData["ok"] = "Parcela je uspešno izmenjena.";
                    return RedirectToAction("Index");
                }
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                ModelState.AddModelError("Naziv", "Parcela sa tim nazivom već postoji.");
            }

            ModelState.AddModelError("", "Greška pri izmeni parcele.");
            ViewBag.Korisnici = UcitajKorisnikeSelect(selectedId: model.KorisnikId);
            return View(model);
        }

        // POST: /Parcela/Delete/5
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            bool ok = _spParcela.ObrisiParcelu(id);
            TempData[ok ? "ok" : "err"] = ok ? "Parcela je obrisana." : "Greška pri brisanju parcele.";
            return RedirectToAction("Index");
        }

        // -------- helpers --------
        private SelectList UcitajKorisnikeSelect(int? selectedId = null)
        {
            DataTable dt = _spKorisnik.DajSveKorisnike();
            var items = dt.AsEnumerable()
                          .Select(r => new
                          {
                              Id = r.Field<int>("Id"),
                              Text = string.Format("{0} {1} ({2})",
                                      SafeString(r, "Ime"),
                                      SafeString(r, "Prezime"),
                                      SafeString(r, "Email"))
                          })
                          .ToList();

            return new SelectList(items, "Id", "Text", selectedId);
        }

        private static int SafeInt(DataRow r, string col)
            => r.Table.Columns.Contains(col) && r[col] != DBNull.Value ? Convert.ToInt32(r[col]) : 0;
        private static decimal SafeDecimal(DataRow r, string col)
            => r.Table.Columns.Contains(col) && r[col] != DBNull.Value ? Convert.ToDecimal(r[col]) : 0m;
        private static string SafeString(DataRow r, string col)
            => r.Table.Columns.Contains(col) && r[col] != DBNull.Value ? r[col].ToString() : string.Empty;
    }
}
