namespace KlinikaLibrary.DTOs
{
    public class LokacijaDetailed
    {
        public int LokacijaID { get; set; }
        public string Adresa { get; set; }
        public string RadnoVreme { get; set; }
        public KlinikaDetailed Klinika { get; set; }

        public LokacijaDetailed() { }
    }
}