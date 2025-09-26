namespace KlinikaLibrary.DTOs
{
    public class KlinikaView
    {
        public int KlinikaID { get; set; }
        public string Naziv { get; set; }

        public KlinikaView(int id, string naziv)
        {
            KlinikaID = id;
            Naziv = naziv;
        }
    }
}