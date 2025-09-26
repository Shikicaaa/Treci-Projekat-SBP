using System;

namespace KlinikaLibrary.DTOs
{
    public class OsiguranjeView
    {
        public virtual string BrojPolice { get; set; }
        public virtual DateTime DatumIsteka { get; set; }
        public virtual string BrojKartonaPacijenta { get; set; }

        public OsiguranjeView() { }
        public OsiguranjeView(string brojPolice, DateTime datumIsteka)
        {
            BrojPolice = brojPolice;
            DatumIsteka = datumIsteka;
        }
    }
}