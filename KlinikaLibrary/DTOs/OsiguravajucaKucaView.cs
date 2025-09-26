using System.Collections.Generic;

namespace KlinikaLibrary.DTOs
{
    public class OsiguravajucaKucaView
    {
        public virtual int BrojKuce { get; set; }
        public virtual string Naziv { get; set; }
        public virtual List<OsiguranjeView> Polise { get; set; }

        public OsiguravajucaKucaView(int brojkuce, string naziv, List<OsiguranjeView> polise)
        {
            BrojKuce = brojkuce;
            Naziv = naziv;
            Polise = polise;
        }
        public OsiguravajucaKucaView() { }
    }
}