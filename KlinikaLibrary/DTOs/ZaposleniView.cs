namespace KlinikaLibrary.DTOs
{
    public class ZaposleniView
    {
        public string JMBG { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public string Tip { get; set; }

        public ZaposleniView(string jmbg, string ime, string prezime, string tip)
        {
            JMBG = jmbg;
            Ime = ime;
            Prezime = prezime;
            Tip = tip;
        }
    }
}