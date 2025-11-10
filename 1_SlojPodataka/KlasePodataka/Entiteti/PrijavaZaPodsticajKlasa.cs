using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlasePodataka.Entiteti
{
    public class PrijavaZaPodsticajKlasa
    {
        public int Id { get; set; }
        public int ParcelaId { get; set; }
        public int PodsticajnaMeraId { get; set; }
        public decimal Povrsina { get; set; }
        public DateTime Datum { get; set; }
    }
}
