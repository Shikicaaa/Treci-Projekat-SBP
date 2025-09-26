using System;

namespace KlinikaLibrary.DTOs
{
    public class TerminDetailed
    {
        public int TerminID { get; set; }
        public string Status { get; set; }
        public DateTime Datum { get; set; }
        public LekarDetailed Lekar { get; set; }
        public PacijentDetailed Pacijent { get; set; }
        public OdeljenjeDetailed Odeljenje { get; set; }
        public PregledDetailed Pregled { get; set; }
    }
}