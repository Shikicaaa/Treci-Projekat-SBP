namespace KlinikaLibrary.DTOs
{
    public class UslugaView
    {
        public int UslugaID { get; set; }
        public string Naziv { get; set; }
        public double Cena { get; set; }
        public UslugaView(int id, string naz, double cen)
        {
            UslugaID = id;
            Naziv = naz;
            Cena = cen;
        }
    }
}