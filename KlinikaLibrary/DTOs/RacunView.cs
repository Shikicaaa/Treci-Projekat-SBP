using System;

namespace KlinikaLibrary.DTOs
{
    public class RacunView
    {
        public int RacunID { get; set; }
        public string NacinPlacanja { get; set; }
        public double IznosOsiguranja { get; set; }
        public double IznosPacijent { get; set; }
        public double Cena { get; set; }
        public DateTime Datum { get; set; }
        public RacunView(int id, string nacin, double iznoso, double iznosp, DateTime datum)
        {
            RacunID = id;
            NacinPlacanja = nacin;
            IznosOsiguranja = iznoso;
            IznosPacijent = iznosp;
            Cena = iznoso + iznosp;
            Datum = datum;
        }
    }
}