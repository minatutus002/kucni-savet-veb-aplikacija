using System;
using System.Web.UI;
using KlasePodataka;

namespace PrezentacionaLogika
{
    public static class SesijaKorisnikaPomocnik
    {
        // CRC: Pomoćna klasa za rad sa sesijom prijavljenog korisnika; Saradjuje sa: ASP.NET Page i KorisnikKlasa.
        public const string UlogaAdministrator = "administrator";
        public const string UlogaStanar = "stanar";

        private const string KljucIdKorisnik = "IDKorisnik";
        private const string KljucIme = "Ime";
        private const string KljucPrezime = "Prezime";
        private const string KljucUloga = "Uloga";

        public static void SacuvajPrijavu(Page stranica, KorisnikKlasa korisnik)
        {
            if (stranica == null || korisnik == null)
            {
                return;
            }
            else
            {
                stranica.Session[KljucIdKorisnik] = korisnik.IDKorisnik.ToString();
                stranica.Session[KljucIme] = korisnik.Ime;
                stranica.Session[KljucPrezime] = korisnik.Prezime;
                stranica.Session[KljucUloga] = korisnik.Uloga;
            }
        }

        public static bool JePrijavljen(Page stranica)
        {
            return string.IsNullOrWhiteSpace(DajUlogu(stranica)) == false;
        }

        public static bool JeAdministrator(Page stranica)
        {
            return string.Equals(DajUlogu(stranica), UlogaAdministrator, StringComparison.OrdinalIgnoreCase);
        }

        public static bool JeStanar(Page stranica)
        {
            return string.Equals(DajUlogu(stranica), UlogaStanar, StringComparison.OrdinalIgnoreCase);
        }

        public static string DajUlogu(Page stranica)
        {
            return DajVrednostSesije(stranica, KljucUloga);
        }

        public static string DajIme(Page stranica)
        {
            return DajVrednostSesije(stranica, KljucIme);
        }

        public static string DajPrezime(Page stranica)
        {
            return DajVrednostSesije(stranica, KljucPrezime);
        }

        public static string DajPunoIme(Page stranica)
        {
            return (DajIme(stranica) + " " + DajPrezime(stranica)).Trim();
        }

        public static int DajIdKorisnika(Page stranica)
        {
            bool uspesnoParsiranje = int.TryParse(DajVrednostSesije(stranica, KljucIdKorisnik), out int idKorisnik);
            return uspesnoParsiranje ? idKorisnik : 0;
        }

        public static void Odjavi(Page stranica)
        {
            if (stranica == null)
            {
                return;
            }
            else
            {
                stranica.Session.Clear();
                stranica.Session.Abandon();
            }
        }

        private static string DajVrednostSesije(Page stranica, string kljuc)
        {
            if (stranica == null || stranica.Session[kljuc] == null)
            {
                return string.Empty;
            }
            else
            {
                return stranica.Session[kljuc].ToString();
            }
        }
    }
}
