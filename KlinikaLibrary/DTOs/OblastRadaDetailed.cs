using System.Collections.Generic;

namespace KlinikaLibrary.DTOs
{
    public class OblastRadaDetailed
    {
        public int OblastRadaID { get; set; }
        public string Naziv { get; set; }
        public IList<ZaposleniDetailed> Zaposleni { get; set; }
        public OblastRadaDetailed()
        {
            Zaposleni = new List<ZaposleniDetailed>();
        }
    }
}