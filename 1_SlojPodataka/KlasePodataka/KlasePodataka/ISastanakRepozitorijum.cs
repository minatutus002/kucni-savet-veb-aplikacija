using System.Data;

namespace KlasePodataka
{
    public interface ISastanakRepozitorijum
    {
        DataTable DajSveSastanke();

        DataTable DajSveSastankeSaStatistikom();

        DataTable DajSastanakPoId(int idSastanak);

        bool DodajNoviSastanak(SastanakKlasa sastanak);

        bool IzmeniSastanak(SastanakKlasa sastanak);

        bool ObrisiSastanak(int idSastanak);

        DataTable DajIzvestajSastanka(int idSastanak);
    }
}
