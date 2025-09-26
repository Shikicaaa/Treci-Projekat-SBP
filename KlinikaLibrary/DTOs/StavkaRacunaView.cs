namespace KlinikaLibrary.DTOs
{
    public class StavkaRacunaView
    {
        public UslugaView Usluga { get; set; }
        public int RacunID { get; set; }
        public double Popust { get; set; }
        public double Kolicina { get; set; }
        public StavkaRacunaView(UslugaView u, int id, double pop, double kol)
        {
            Usluga = u;
            RacunID = id;
            Popust = pop;
            Kolicina = kol;
        }
    }
}