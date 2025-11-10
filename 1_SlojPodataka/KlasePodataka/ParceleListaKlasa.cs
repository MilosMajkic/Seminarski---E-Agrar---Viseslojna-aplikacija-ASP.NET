using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KlasePodataka.Entiteti;

namespace KlasePodataka
{
    public class ParceleListaKlasa
    {
        private List<ParcelaKlasa> _listaParcela;

        public List<ParcelaKlasa> ListaParcela
        {
            get { return _listaParcela; }
            set
            {
                if (_listaParcela != value)
                    _listaParcela = value;
            }
        }

        public ParceleListaKlasa()
        {
            _listaParcela = new List<ParcelaKlasa>();
        }

        public void DodajParcelu(ParcelaKlasa nova)
        {
            _listaParcela.Add(nova);
        }

        public void ObrisiParcelu(ParcelaKlasa p)
        {
            _listaParcela.Remove(p);
        }

        public void ObrisiParceluNaPoziciji(int pozicija)
        {
            _listaParcela.RemoveAt(pozicija);
        }

        public void IzmeniParcelu(ParcelaKlasa stara, ParcelaKlasa nova)
        {
            int index = _listaParcela.IndexOf(stara);
            _listaParcela.RemoveAt(index);
            _listaParcela.Insert(index, nova);
        }
    }
}
