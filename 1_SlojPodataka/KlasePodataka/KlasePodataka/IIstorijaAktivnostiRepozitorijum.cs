using System.Data;

namespace KlasePodataka
{
    public interface IIstorijaAktivnostiRepozitorijum
    {
        bool DodajAktivnost(AktivnostKlasa aktivnost);

        DataTable DajPoslednjeAktivnosti(int maxBroj);

        bool DaLiJeSastanakOtkazan(int idSastanak);
    }
}
