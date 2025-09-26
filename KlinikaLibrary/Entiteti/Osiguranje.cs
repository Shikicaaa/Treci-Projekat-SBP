using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KlinikaLibrary.Entiteti
{
    public class Osiguranje
    {
        public virtual string brojPolice { get; set; }
        public virtual DateTime DatumIsteka { get; set; }
        public virtual Pacijent Pacijent { get; set; }
        public virtual OsiguravajucaKuca Kuca { get; set; }
    }
}
