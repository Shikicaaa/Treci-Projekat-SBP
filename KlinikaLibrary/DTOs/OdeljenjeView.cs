using KlinikaLibrary.Entiteti;

namespace KlinikaLibrary.DTOs
{
    public class OdeljenjeView
    {
        public int OdeljenjeID { get; set; }
        public string Naziv { get; set; }
        public string BrSobe { get; set; }
        public Lekar NadlezniLekar { get; set; }
        public OdeljenjeView(int id, string naziv, string brsobe, Lekar Nadlezni)
        {
            OdeljenjeID = id;
            Naziv = naziv;
            BrSobe = brsobe;
            NadlezniLekar = Nadlezni;
        }
    }
}