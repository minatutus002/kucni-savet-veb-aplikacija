using System;
using KlasePodataka;
using PoslovnaLogika;

namespace PrezentacionaLogika
{
    public class FormaLoginKlasa
    {
        public KorisnikKlasa PrijaviKorisnika(string stringKonekcije, string korisnickoIme, string sifra)
        {
            KorisnikLogika korisnikLogika = new KorisnikLogika(stringKonekcije);
            return korisnikLogika.PrijaviKorisnikaKaoObjekat(korisnickoIme.Trim(), sifra.Trim());
        }

        public string DajCiljnuStranicu(KorisnikKlasa korisnik)
        {
            if (korisnik == null)
            {
                return string.Empty;
            }
            else
            {
                return string.Equals(korisnik.Uloga, SesijaKorisnikaPomocnik.UlogaAdministrator, StringComparison.OrdinalIgnoreCase)
                    ? "PocetnaAdmin.aspx"
                    : "PocetnaStanar.aspx";
            }
        }
    }
}
