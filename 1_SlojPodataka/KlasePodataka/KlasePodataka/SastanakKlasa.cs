using System;

namespace KlasePodataka
{
    public class SastanakKlasa
    {
        // CRC: Model sastanka; Saradjuje sa: SastanakLogika, SPSastanakDBKlasa.
        public int IDSastanak { get; set; }
        public DateTime DatumVreme { get; set; }
        public string Mesto { get; set; }
        public string Tema { get; set; }
        public string Opis { get; set; }
        public int IDZgrada { get; set; }
    }
}
