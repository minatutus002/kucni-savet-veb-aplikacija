using System;

namespace KlasePodataka
{
    public class PrisustvoKlasa
    {
        // CRC: Model prisustva; Saradjuje sa: PrisustvoLogika, SPPrisustvoDBKlasa.
        public int IDPrisustvo { get; set; }
        public DateTime DatumEvidencije { get; set; }
        public bool Prisutan { get; set; }
        public int IDSastanak { get; set; }
        public int IDKorisnik { get; set; }
    }
}
