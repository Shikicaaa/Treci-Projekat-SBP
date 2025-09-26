using System;

namespace KlinikaLibrary.DTOs
{
    public class LaboratorijskaAnalizaDetailed
    {
        public string Vrsta { get; set; }
        public string RefVrednosti { get; set; }
        public string Rezultat { get; set; }
        public DateTime DatumUzorkovanja { get; set; }
        public DateTime DatumUvida { get; set; }
        public string Komentar { get; set; }
    }
}