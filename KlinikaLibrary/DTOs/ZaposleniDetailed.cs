using System;

namespace KlinikaLibrary.DTOs
{
    public abstract class ZaposleniDetailed
    {
        public string JMBG { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public DateTime DatumRodjenja { get; set; }
        public string KontaktTelefon { get; set; }
        public string Adresa { get; set; }
        public string Email { get; set; }
        public DateTime DatumZaposlenja { get; set; }
        public string Tip { get; protected set; }
    }
}