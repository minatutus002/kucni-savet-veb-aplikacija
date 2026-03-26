using System;

namespace KlasePodataka
{
    public class GlasKlasa
    {
        // CRC: Model glasa; Saradjuje sa: GlasLogika, SPGlasDBKlasa.
        public int IDGlas { get; set; }
        public string TipGlasa { get; set; }
        public DateTime DatumGlasanja { get; set; }
        public int IDOdluka { get; set; }
        public int IDKorisnik { get; set; }
    }
}
