using System.Collections.Generic;
using System.Data;
using KlasePodataka;

namespace KlaseMapiranja
{
    public static class KorisnikMapiranjeKlasa
    {
        // CRC: Mapiranje podataka korisnika; Saradjuje sa: KorisnikKlasa, DataTable rezultatima iz baze.

        public static KorisnikKlasa MapirajRed(DataRow red)
        {
            if (red == null)
            {
                return null;
            }

            KorisnikKlasa korisnik = new KorisnikKlasa();
            korisnik.IDKorisnik = MapiranjePomocnikKlasa.DajInt(red, "IDKorisnik");
            korisnik.Ime = MapiranjePomocnikKlasa.DajString(red, "Ime");
            korisnik.Prezime = MapiranjePomocnikKlasa.DajString(red, "Prezime");
            korisnik.KorisnickoIme = MapiranjePomocnikKlasa.DajString(red, "KorisnickoIme");
            korisnik.Sifra = MapiranjePomocnikKlasa.DajString(red, "Sifra");
            korisnik.Telefon = MapiranjePomocnikKlasa.DajString(red, "Telefon");
            korisnik.Email = MapiranjePomocnikKlasa.DajString(red, "Email");
            korisnik.Uloga = MapiranjePomocnikKlasa.DajString(red, "Uloga");
            korisnik.IDStan = MapiranjePomocnikKlasa.DajInt(red, "IDStan");

            return korisnik;
        }

        public static List<KorisnikKlasa> MapirajTabelu(DataTable tabela)
        {
            List<KorisnikKlasa> korisnici = new List<KorisnikKlasa>();

            if (tabela == null)
            {
                return korisnici;
            }

            foreach (DataRow red in tabela.Rows)
            {
                korisnici.Add(MapirajRed(red));
            }

            return korisnici;
        }
    }
}
