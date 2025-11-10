using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KlasePodataka.Entiteti;

namespace KlasePodataka
{
    public class PrijaveListaKlasa
    {
        private List<PrijavaZaPodsticajKlasa> _listaPrijava;

        public List<PrijavaZaPodsticajKlasa> ListaPrijava
        {
            get { return _listaPrijava; }
            set
            {
                if (_listaPrijava != value)
                    _listaPrijava = value;
            }
        }

        public PrijaveListaKlasa()
        {
            _listaPrijava = new List<PrijavaZaPodsticajKlasa>();
        }

        public void DodajPrijavu(PrijavaZaPodsticajKlasa p)
        {
            _listaPrijava.Add(p);
        }

        public void ObrisiPrijavu(PrijavaZaPodsticajKlasa p)
        {
            _listaPrijava.Remove(p);
        }

        public void ObrisiNaPoziciji(int index)
        {
            _listaPrijava.RemoveAt(index);
        }

        public void IzmeniPrijavu(PrijavaZaPodsticajKlasa stara, PrijavaZaPodsticajKlasa nova)
        {
            int i = _listaPrijava.IndexOf(stara);
            _listaPrijava.RemoveAt(i);
            _listaPrijava.Insert(i, nova);
        }
    }
}
