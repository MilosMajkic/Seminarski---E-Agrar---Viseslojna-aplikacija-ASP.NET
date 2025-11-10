using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlasePodataka.Entiteti
{
    public class ParcelaKlasa
    {
        public int Id { get; set; }
        public string Naziv { get; set; }
        public decimal Povrsina { get; set; }
        public string Lokacija { get; set; }
        public int KorisnikId { get; set; }
    }
}
