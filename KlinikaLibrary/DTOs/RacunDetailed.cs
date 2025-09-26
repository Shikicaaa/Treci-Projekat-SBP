using System;
using System.Collections.Generic;

namespace KlinikaLibrary.DTOs
{
    public class RacunDetailed
    {
        public int RacunID { get; set; }
        public string NacinPlacanja { get; set; }
        public double IznosOsiguranja { get; set; }
        public double IznosPacijent { get; set; }
        public double Cena { get; set; }
        public DateTime Datum { get; set; }
        public PacijentView Pacijent { get; set; }
        public LekarView Lekar { get; set; }
        public IList<StavkaRacunaView> StavkaRacuna { get; set; }
        public RacunDetailed(int id, string nacin, double iznoso, double iznosp, DateTime datum, PacijentView p, LekarView l, IList<StavkaRacunaView> stavke)
        {
            RacunID = id;
            NacinPlacanja = nacin;
            IznosOsiguranja = iznoso;
            IznosPacijent = iznosp;
            Cena = iznoso + iznosp;
            Datum = datum;
            Pacijent = p;
            Lekar = l;
            StavkaRacuna = stavke;
        }
    }
}