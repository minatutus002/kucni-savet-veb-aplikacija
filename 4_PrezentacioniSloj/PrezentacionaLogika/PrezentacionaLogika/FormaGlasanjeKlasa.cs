using System;
using System.Collections.Generic;
using System.Data;
using KlasePodataka;
using PoslovnaLogika;

namespace PrezentacionaLogika
{
    public class FormaGlasanjeKlasa
    {
        public List<SifarnikStavkaKlasa> DajTipoveGlasova(string stringKonekcije)
        {
            return new GlasLogika(stringKonekcije).DajTipoveGlasova();
        }

        public DataTable DajOdlukeZaGlasanje(string stringKonekcije)
        {
            return new OdlukaLogika(stringKonekcije).DajSveOdlukeZaGlasanje();
        }

        public DataTable DajGlasoveZaPrikaz(string stringKonekcije, int idOdluka, int idKorisnikTrenutni)
        {
            GlasLogika glasLogika = new GlasLogika(stringKonekcije);
            DataTable tabela = glasLogika.DajGlasoveZaOdluku(idOdluka);
            DataTable rezultat = tabela.Clone();

            foreach (DataRow red in tabela.Rows)
            {
                if (Convert.ToInt32(red["IDKorisnik"]) == idKorisnikTrenutni)
                {
                    rezultat.ImportRow(red);
                }
            }

            if (rezultat.Columns.Contains("KorisnikPrikaz") == false)
            {
                rezultat.Columns.Add("KorisnikPrikaz", typeof(string));
            }

            KorisnikLogika korisnikLogika = new KorisnikLogika(stringKonekcije);

            foreach (DataRow red in rezultat.Rows)
            {
                bool uspesnoParsiranjeId = int.TryParse(red["IDKorisnik"].ToString(), out int idKorisnik);
                string prikaz;

                if (uspesnoParsiranjeId)
                {
                    KorisnikKlasa korisnik = korisnikLogika.DajKorisnikaPoIdKaoObjekat(idKorisnik);

                    if (korisnik != null)
                    {
                        string stan = korisnik.IDStan.ToString();
                        prikaz = idKorisnik == idKorisnikTrenutni ? "Vi (Stan " + stan + ")" : korisnik.Ime + " " + korisnik.Prezime + " (Stan " + stan + ")";
                    }
                    else
                    {
                        prikaz = "Korisnik #" + idKorisnik;
                    }
                }
                else
                {
                    prikaz = "Nepoznat korisnik";
                }

                red["KorisnikPrikaz"] = prikaz;
            }

            return rezultat;
        }
    }
}
