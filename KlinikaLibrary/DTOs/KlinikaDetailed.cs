using System.Collections.Generic;

namespace KlinikaLibrary.DTOs
{
    public class KlinikaDetailed
    {
        public int KlinikaID { get; set; }
        public string Naziv { get; set; }
        public IList<LokacijaDetailed> Lokacije { get; set; }
        public IList<ZaposleniDetailed> Zaposleni { get; set; }
        public IList<OdeljenjeDetailed> Odeljenja { get; set; }

        public KlinikaDetailed()
        {
            Lokacije = new List<LokacijaDetailed>();
            Zaposleni = new List<ZaposleniDetailed>();
            Odeljenja = new List<OdeljenjeDetailed>();
        }

        public KlinikaDetailed(int id, string naziv) : this()
        {
            KlinikaID = id;
            Naziv = naziv;
        }
    }
}