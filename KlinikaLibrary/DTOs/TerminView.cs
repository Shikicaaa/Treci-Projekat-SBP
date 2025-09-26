using System;

namespace KlinikaLibrary.DTOs
{
    public class TerminView
    {
        public int TerminID { get; set; }
        public string Status { get; set; }
        public DateTime Datum { get; set; }
        public TerminView() { }
    }
}