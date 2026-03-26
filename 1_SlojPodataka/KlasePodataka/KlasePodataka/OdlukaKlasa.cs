using System;

namespace KlasePodataka
{
    public class OdlukaKlasa
    {
        // CRC: Model odluke; Saradjuje sa: OdlukaLogika, SPOdlukaDBKlasa.
        public int IDOdluka { get; set; }
        public string TekstOdluke { get; set; }
        public DateTime DatumDonosenja { get; set; }
        public int IDTacka { get; set; }
    }
}
