using System.Collections.Generic;

namespace KlinikaLibrary.DTOs
{
    public class LekarDetailed : ZaposleniDetailed
    {
        public string BRLicence { get; set; }
        public string Specijalizacija { get; set; }
        public IList<PregledDetailed> Pregledi { get; set; }
        public IList<TerminDetailed> Termini { get; set; }
        public IList<RacunDetailed> Racuni { get; set; }
        public IList<OdeljenjeDetailed> Odeljenja { get; set; }

        public LekarDetailed()
        {
            Tip = "Lekar";
            Pregledi = new List<PregledDetailed>();
            Termini = new List<TerminDetailed>();
            Racuni = new List<RacunDetailed>();
            Odeljenja = new List<OdeljenjeDetailed>();
        }
    }
}