using System.Collections.Generic;

namespace KlinikaLibrary.DTOs
{
    public class MedicinskaSestraDetailed : ZaposleniDetailed
    {
        public IList<OblastRadaDetailed> OblastiRada { get; set; }
        public IList<SertifikatDetailed> Sertifikati { get; set; }
        public MedicinskaSestraDetailed()
        {
            Tip = "MedicinskaSestra";
            OblastiRada = new List<OblastRadaDetailed>();
            Sertifikati = new List<SertifikatDetailed>();
        }
    }
}