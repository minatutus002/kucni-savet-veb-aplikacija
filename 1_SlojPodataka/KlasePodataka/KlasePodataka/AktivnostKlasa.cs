using System;

namespace KlasePodataka
{
    public class AktivnostKlasa
    {
        // CRC: Model istorije aktivnosti; Saradjuje sa: IstorijaAktivnostiLogika, SPIstorijaAktivnostiDBKlasa.
        public int IDAktivnost { get; set; }
        public string Entitet { get; set; }
        public int EntitetId { get; set; }
        public string Akcija { get; set; }
        public string Opis { get; set; }
        public DateTime DatumVreme { get; set; }
        public string KorisnikPrikaz { get; set; }
    }
}
