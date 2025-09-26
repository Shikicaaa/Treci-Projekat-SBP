using KlinikaLibrary.Entiteti;
using System.Collections.Generic;

namespace KlinikaLibrary.DTOs
{
    public class OdeljenjeDetailed
    {
        public int OdeljenjeID { get; set; }
        public string Naziv { get; set; }
        public string BrSobe { get; set; }
        public Lekar NadlezniLekar { get; set; }
        public IList<PregledDetailed> Pregledi { get; set; }
        public IList<ZaposleniDetailed> Zaposleni { get; set; }
        public IList<KlinikaDetailed> Klinike { get; set; }
        public OdeljenjeDetailed()
        {
            Pregledi = new List<PregledDetailed>();
            Zaposleni = new List<ZaposleniDetailed>();
            Klinike = new List<KlinikaDetailed>();
        }
    }
}