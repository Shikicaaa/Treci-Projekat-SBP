namespace KlinikaLibrary.DTOs
{
    public class PacijentView
    {
        public string BrojKartona { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public string KontaktTelefon { get; set; }

        public PacijentView(string brojKartona, string ime, string prezime, string kontakt)
        {
            BrojKartona = brojKartona;
            Ime = ime;
            Prezime = prezime;
            KontaktTelefon = kontakt;
        }
    }
}