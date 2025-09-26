using System.Collections.Generic;

namespace KlinikaLibrary.DTOs
{
    public class PregledDetailed
    {
        public int PregledID { get; set; }
        public string Opis { get; set; }
        public string Dijagnoza { get; set; }
        public string Terapija { get; set; }
        public PacijentDetailed Pacijent { get; set; }
        public OdeljenjeDetailed Odeljenje { get; set; }
        public LekarDetailed Lekar { get; set; }
        public TerminDetailed Termin { get; set; }
        public IList<LaboratorijskaAnalizaDetailed> Analize { get; set; }

        public PregledDetailed()
        {
            Analize = new List<LaboratorijskaAnalizaDetailed>();
        }
    }
}