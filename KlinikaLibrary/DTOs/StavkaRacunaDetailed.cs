namespace KlinikaLibrary.DTOs
{
    public class StavkaRacunaDetailed
    {
        public UslugaDetailed Usluga { get; set; }
        public RacunDetailed Racun { get; set; }
        public double Popust { get; set; }
        public double Kolicina { get; set; }
        public StavkaRacunaDetailed() { }
    }
}