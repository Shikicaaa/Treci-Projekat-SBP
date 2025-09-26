using System;
using System.Collections.Generic;

namespace KlinikaLibrary.DTOs
{
    public class SertifikatDetailed
    {
        public int SertifikatID { get; set; }
        public string Naziv { get; set; }
        public DateTime DatumIzdavanja { get; set; }
        public IList<ZaposleniDetailed> Zaposleni { get; set; }
        public SertifikatDetailed()
        {
            Zaposleni = new List<ZaposleniDetailed>();
        }
    }
}