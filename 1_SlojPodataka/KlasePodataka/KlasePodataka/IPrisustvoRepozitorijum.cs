using System.Data;

namespace KlasePodataka
{
    public interface IPrisustvoRepozitorijum
    {
        DataTable DajPrisustvaZaSastanak(int idSastanak);

        bool SacuvajPrisustvo(PrisustvoKlasa prisustvo);

        bool ObrisiPrisustvo(int idPrisustvo);

        int DajBrojPrisutnihZaSastanak(int idSastanak);

        int DajUkupanBrojEvidentiranihPrisustava();
    }
}
