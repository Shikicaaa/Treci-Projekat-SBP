using System.Collections.Generic;

namespace KlinikaLibrary.DTOs
{
    public class LaborantDetailed : ZaposleniDetailed
    {
        public IList<OblastRadaDetailed> OblastiRada { get; set; }
        public IList<SertifikatDetailed> Sertifikati { get; set; }
        public IList<LaboratorijskaAnalizaDetailed> LabAnalize { get; set; }
        public LaborantDetailed()
        {
            Tip = "Laborant";
            OblastiRada = new List<OblastRadaDetailed>();
            Sertifikati = new List<SertifikatDetailed>();
            LabAnalize = new List<LaboratorijskaAnalizaDetailed>();
        }
    }
}