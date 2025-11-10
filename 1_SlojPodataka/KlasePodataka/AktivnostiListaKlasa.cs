using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KlasePodataka.Entiteti;

namespace KlasePodataka
{
    /// <summary>
    /// Klasa predstavlja kolekciju (listu) aktivnosti i metode za upravljanje njom.
    /// Ovo je zapravo "in-memory" skladište (čuva podatke u RAM-u).
    /// </summary>
    public class AktivnostiListaKlasa
    {
        // Privatna lista u kojoj čuvamo sve aktivnosti
        private List<AktivnostKlasa> _listaAktivnosti;

        /// <summary>
        /// Javna lista aktivnosti.
        /// Ako se promeni cela lista, zameniće postojeću (_listaAktivnosti).
        /// </summary>
        public List<AktivnostKlasa> ListaAktivnosti
        {
            get { return _listaAktivnosti; }
            set
            {
                if (_listaAktivnosti != value) // ✔️ provera da li se dodeljuje nova lista
                    _listaAktivnosti = value;
            }
        }

        /// <summary>
        /// Konstruktor inicijalizuje praznu listu aktivnosti.
        /// </summary>
        public AktivnostiListaKlasa()
        {
            _listaAktivnosti = new List<AktivnostKlasa>();
        }

        /// <summary>
        /// Dodaje novu aktivnost u listu.
        /// </summary>
        public void DodajAktivnost(AktivnostKlasa a)
        {
            _listaAktivnosti.Add(a);
        }

        /// <summary>
        /// Briše konkretnu aktivnost iz liste (pretraga po referenci objekta).
        /// </summary>
        public void ObrisiAktivnost(AktivnostKlasa a)
        {
            _listaAktivnosti.Remove(a);
        }

        /// <summary>
        /// Briše aktivnost na zadatoj poziciji u listi (indeks).
        /// </summary>
        public void ObrisiNaPoziciji(int index)
        {
            _listaAktivnosti.RemoveAt(index);
        }

        /// <summary>
        /// Menja postojeću aktivnost u listi:
        /// pronađe "staru", izbriše je i ubaci "novu" na isto mesto.
        /// </summary>
        public void IzmeniAktivnost(AktivnostKlasa stara, AktivnostKlasa nova)
        {
            int i = _listaAktivnosti.IndexOf(stara); // nađi indeks stare aktivnosti
            _listaAktivnosti.RemoveAt(i);            // ukloni staru
            _listaAktivnosti.Insert(i, nova);        // ubaci novu na isto mesto
        }
    }
}
