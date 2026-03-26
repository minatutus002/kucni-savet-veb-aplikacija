using System.Data;
using KlasePodataka;
using PoslovnaLogika;

namespace PrezentacionaLogika
{
    public class FormaStampanjeSastankaKlasa
    {
        public SastanakKlasa DajSastanak(string stringKonekcije, int idSastanak)
        {
            return new SastanakLogika(stringKonekcije).DajSastanakPoIdKaoObjekat(idSastanak);
        }

        public DataTable DajIzvestaj(string stringKonekcije, int idSastanak)
        {
            return new SastanakLogika(stringKonekcije).DajIzvestajSastanka(idSastanak);
        }
    }
}
