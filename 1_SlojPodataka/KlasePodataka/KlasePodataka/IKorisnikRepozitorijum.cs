using System.Data;

namespace KlasePodataka
{
    public interface IKorisnikRepozitorijum
    {
        DataTable DajSveKorisnike();

        DataTable DajSveKorisnikeSaStanovima();

        DataTable DajKorisnikaPoId(int idKorisnik);

        DataTable DajKorisnikaPoKorisnickomImenuISifri(string korisnickoIme, string sifra);

        bool DodajNovogKorisnika(KorisnikKlasa korisnik);

        bool IzmeniKorisnika(KorisnikKlasa korisnik);

        bool ObrisiKorisnika(int idKorisnik);

        bool KorisnickoImePostoji(string korisnickoIme, int idKorisnik);

        int DajBrojKorisnikaPoUlozi(string uloga);
    }
}
