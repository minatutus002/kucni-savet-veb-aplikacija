using System.Data;

namespace KlasePodataka
{
    public interface IGlasRepozitorijum
    {
        DataTable DajSveGlasove();

        DataTable DajGlasoveZaOdluku(int idOdluka);

        DataTable DajRezimeGlasanjaPoOdluci(int idOdluka);

        bool DaLiKorisnikImaGlasove(int idKorisnik);

        bool DodajNoviGlas(GlasKlasa glas);

        bool IzmeniGlas(GlasKlasa glas);

        bool ObrisiGlas(int idGlas);

        bool KorisnikJeVecGlasaoZaOdluku(int idOdluka, int idKorisnik);
    }
}
