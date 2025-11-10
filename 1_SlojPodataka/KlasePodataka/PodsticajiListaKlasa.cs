using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KlasePodataka.Entiteti;

namespace KlasePodataka
{
    public class PodsticajiListaKlasa
    {
        private List<PodsticajnaMeraKlasa> _listaPodsticaja;

        public List<PodsticajnaMeraKlasa> ListaPodsticaja
        {
            get { return _listaPodsticaja; }
            set
            {
                if (_listaPodsticaja != value)
                    _listaPodsticaja = value;
            }
        }

        public PodsticajiListaKlasa()
        {
            _listaPodsticaja = new List<PodsticajnaMeraKlasa>();
        }

        public void DodajPodsticaj(PodsticajnaMeraKlasa p)
        {
            _listaPodsticaja.Add(p);
        }

        public void ObrisiPodsticaj(PodsticajnaMeraKlasa p)
        {
            _listaPodsticaja.Remove(p);
        }

        public void ObrisiNaPoziciji(int index)
        {
            _listaPodsticaja.RemoveAt(index);
        }

        public void IzmeniPodsticaj(PodsticajnaMeraKlasa stari, PodsticajnaMeraKlasa novi)
        {
            int i = _listaPodsticaja.IndexOf(stari);
            _listaPodsticaja.RemoveAt(i);
            _listaPodsticaja.Insert(i, novi);
        }
    }
}
