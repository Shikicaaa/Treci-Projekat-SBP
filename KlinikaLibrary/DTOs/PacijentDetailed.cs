using System;

namespace KlinikaLibrary.DTOs
{
    public class PacijentDetailed
    {
        public string BrojKartona { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public char Pol { get; set; }
        public string Adresa { get; set; }
        public DateTime DatumRodjenja { get; set; }
        public string KontaktTelefon { get; set; }
        public string Email { get; set; }
        public string BrojRFZO { get; set; }
        public char ImaRFZO { get; set; }
        public string IzabraniLekarJMBG { get; set; }

        public PacijentDetailed(string bk, string ime, string prezime, char p, string adresa, DateTime datumrodj, string kontakt, string email, string rfzo, char imarfzo, string lekarjmbg)
        {
            BrojKartona = bk;
            Ime = ime;
            Prezime = prezime;
            Pol = p;
            Adresa = adresa;
            DatumRodjenja = datumrodj;
            KontaktTelefon = kontakt;
            Email = email;
            BrojRFZO = rfzo;
            ImaRFZO = imarfzo;
            IzabraniLekarJMBG = lekarjmbg;
        }
    }
}