using System.Data;

namespace KlasePodataka
{
    public interface IOdlukaRepozitorijum
    {
        DataTable DajSveOdluke();

        DataTable DajOdlukeSaTackamaISastancimaZaTacku(int idTacka);

        DataTable DajOdlukuPoId(int idOdluka);

        bool DodajNovuOdluku(OdlukaKlasa odluka);

        bool IzmeniOdluku(OdlukaKlasa odluka);

        bool ObrisiOdluku(int idOdluka);

        DataTable DajOdlukeZaTacku(int idTacka);

        DataTable DajSveOdlukeZaGlasanje();

        DataTable DajDetaljeOdlukePoId(int idOdluka);
    }
}
