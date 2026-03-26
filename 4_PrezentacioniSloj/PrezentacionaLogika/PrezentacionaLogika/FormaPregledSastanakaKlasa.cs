using System;
using System.Data;

namespace PrezentacionaLogika
{
    public class FormaPregledSastanakaKlasa
    {
        public DateTime? DajDatum(string tekstDatuma)
        {
            return new FormaSastanciKlasa().DajDatum(tekstDatuma);
        }

        public DataTable DajSastankeZaPrikaz(string stringKonekcije, string filter, DateTime? datumOd, DateTime? datumDo)
        {
            return new FormaSastanciKlasa().DajSastankeZaPrikaz(stringKonekcije, filter, datumOd, datumDo);
        }
    }
}
