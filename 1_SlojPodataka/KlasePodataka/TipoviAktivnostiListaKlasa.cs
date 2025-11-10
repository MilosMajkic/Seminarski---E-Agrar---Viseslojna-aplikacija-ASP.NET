using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KlasePodataka.Entiteti;

namespace KlasePodataka
{
    public class TipoviAktivnostiListaKlasa
    {
        private List<TipAktivnostiKlasa> _listaTipova;

        public List<TipAktivnostiKlasa> ListaTipova
        {
            get { return _listaTipova; }
            set
            {
                if (_listaTipova != value)
                    _listaTipova = value;
            }
        }

        public TipoviAktivnostiListaKlasa()
        {
            _listaTipova = new List<TipAktivnostiKlasa>();
        }

        public void DodajTip(TipAktivnostiKlasa t)
        {
            _listaTipova.Add(t);
        }

        public void ObrisiTip(TipAktivnostiKlasa t)
        {
            _listaTipova.Remove(t);
        }

        public void ObrisiNaPoziciji(int index)
        {
            _listaTipova.RemoveAt(index);
        }

        public void IzmeniTip(TipAktivnostiKlasa stari, TipAktivnostiKlasa novi)
        {
            int i = _listaTipova.IndexOf(stari);
            _listaTipova.RemoveAt(i);
            _listaTipova.Insert(i, novi);
        }
    }
}
