using System.Collections.Generic;

namespace KlinikaLibrary.DTOs
{
    public class UslugaDetailed
    {
        public int UslugaID { get; set; }
        public string Naziv { get; set; }
        public double Cena { get; set; }
        public IList<StavkaRacunaDetailed> StavkaRacuna { get; set; }

        public UslugaDetailed()
        {
            StavkaRacuna = new List<StavkaRacunaDetailed>();
        }
    }
}