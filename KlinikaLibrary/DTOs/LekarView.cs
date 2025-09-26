namespace KlinikaLibrary.DTOs
{
    public class LekarView : ZaposleniView
    {
        public string BRLicence { get; set; }
        public string Specijalizacija { get; set; }
        public LekarView(string jmbg, string ime, string prezime, string tip, string spec, string brlic) : base(jmbg, ime, prezime, tip)
        {
            BRLicence = brlic;
            Specijalizacija = spec;
        }
    }
}