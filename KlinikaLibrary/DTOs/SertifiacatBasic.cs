using System;

namespace KlinikaLibrary.DTOs
{
    public class SertifikatBasic
    {
        public int SertifikatID { get; set; }
        public string Naziv { get; set; }
        public DateTime DatumIzdavanja { get; set; }
        public SertifikatBasic() { }
    }
}