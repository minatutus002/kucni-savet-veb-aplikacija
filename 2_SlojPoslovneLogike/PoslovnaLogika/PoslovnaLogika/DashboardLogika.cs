using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using KlasePodataka;

namespace PoslovnaLogika
{
    public class DashboardLogika
    {
        // CRC: Logika za dashboard statistiku i obaveštenja; Saradjuje sa: KorisnikLogika, StanLogika, SastanakLogika, OdlukaLogika, GlasLogika, PrisustvoLogika, IstorijaAktivnostiLogika.
        private readonly string stringKonekcije;

        public DashboardLogika(string stringKonekcije)
        {
            this.stringKonekcije = stringKonekcije;
        }

        public AdminStatistikaKlasa DajAdminStatistiku()
        {
            StanLogika stanLogika = new StanLogika(this.stringKonekcije);
            KorisnikLogika korisnikLogika = new KorisnikLogika(this.stringKonekcije);
            SastanakLogika sastanakLogika = new SastanakLogika(this.stringKonekcije);
            OdlukaLogika odlukaLogika = new OdlukaLogika(this.stringKonekcije);
            GlasLogika glasLogika = new GlasLogika(this.stringKonekcije);
            PrisustvoLogika prisustvoLogika = new PrisustvoLogika(this.stringKonekcije);

            AdminStatistikaKlasa statistika = new AdminStatistikaKlasa();
            statistika.BrojStanova = stanLogika.DajSveStanoveKaoListu().Count;
            statistika.BrojKorisnika = korisnikLogika.DajSveKorisnikeKaoListu().Count;
            statistika.BrojSastanaka = sastanakLogika.DajSveSastankeKaoListu().Count;
            statistika.BrojOdluka = odlukaLogika.DajSveOdlukeKaoListu().Count;
            statistika.BrojAktivnihGlasanja = this.DajBrojAktivnihGlasanja();
            statistika.BrojPrisustava = prisustvoLogika.DajUkupanBrojEvidentiranihPrisustava();
            return statistika;
        }

        public List<ObavestenjeKlasa> DajAdminObavestenja()
        {
            List<ObavestenjeKlasa> obavestenja = new List<ObavestenjeKlasa>();
            SastanakLogika sastanakLogika = new SastanakLogika(this.stringKonekcije);
            TackaDnevnogRedaLogika tackaLogika = new TackaDnevnogRedaLogika(this.stringKonekcije);
            IstorijaAktivnostiLogika istorijaLogika = new IstorijaAktivnostiLogika(this.stringKonekcije);

            // Najnovije uneti sastanci treba prvi da generišu upozorenja na dashboard-u.
            foreach (SastanakKlasa sastanak in sastanakLogika.DajSveSastankeKaoListu().OrderByDescending(s => s.IDSastanak))
            {
                bool otkazan = istorijaLogika.DaLiJeSastanakOtkazan(sastanak.IDSastanak);
                string status = StatusPomocnikKlasa.DajStatusSastanka(sastanak.DatumVreme, otkazan);
                int brojTacaka = tackaLogika.DajTackeZaSastanakKaoListu(sastanak.IDSastanak).Count;

                if (status == "Zakazan" && sastanak.DatumVreme <= DateTime.Now.AddDays(3))
                {
                    obavestenja.Add(new ObavestenjeKlasa { Naslov = "Predstojeći sastanak", Opis = sastanak.Tema + " - " + sastanak.DatumVreme.ToString("dd.MM.yyyy. HH:mm"), Tip = "info" });
                }

                if (status != "Otkazan" && brojTacaka == 0)
                {
                    obavestenja.Add(new ObavestenjeKlasa { Naslov = "Sastanak bez tačaka", Opis = sastanak.Tema + " još nema tačke dnevnog reda.", Tip = "warning" });
                }

                if (status == "Otkazan")
                {
                    obavestenja.Add(new ObavestenjeKlasa { Naslov = "Otkazan sastanak", Opis = sastanak.Tema + " je označen kao otkazan.", Tip = "danger" });
                }
            }

            return obavestenja.Take(6).ToList();
        }

        public List<ObavestenjeKlasa> DajObavestenjaZaStanara(int idKorisnik)
        {
            List<ObavestenjeKlasa> obavestenja = new List<ObavestenjeKlasa>();
            SastanakLogika sastanakLogika = new SastanakLogika(this.stringKonekcije);
            OdlukaLogika odlukaLogika = new OdlukaLogika(this.stringKonekcije);
            GlasLogika glasLogika = new GlasLogika(this.stringKonekcije);
            IstorijaAktivnostiLogika istorijaLogika = new IstorijaAktivnostiLogika(this.stringKonekcije);

            foreach (SastanakKlasa sastanak in sastanakLogika.DajSveSastankeKaoListu())
            {
                bool otkazan = istorijaLogika.DaLiJeSastanakOtkazan(sastanak.IDSastanak);
                string status = StatusPomocnikKlasa.DajStatusSastanka(sastanak.DatumVreme, otkazan);

                if (status == "Zakazan" && sastanak.DatumVreme <= DateTime.Now.AddDays(3))
                {
                    obavestenja.Add(new ObavestenjeKlasa { Naslov = "Predstojeći sastanak", Opis = sastanak.Tema + " - " + sastanak.DatumVreme.ToString("dd.MM.yyyy. HH:mm"), Tip = "info" });
                }
            }

            foreach (OdlukaKlasa odluka in odlukaLogika.DajSveOdlukeZaGlasanjeKaoListu())
            {
                bool vecGlasao = glasLogika.DajGlasKorisnikaZaOdluku(odluka.IDOdluka, idKorisnik, out int _, out string _);
                bool zakljucano = glasLogika.DaLiJeGlasanjeZakljucano(odluka.IDOdluka);

                if (vecGlasao == false && zakljucano == false)
                {
                    string statusOdluke = odlukaLogika.DajStatusOdluke(odluka.IDOdluka);
                    obavestenja.Add(new ObavestenjeKlasa { Naslov = "Čeka vaš glas", Opis = odluka.TekstOdluke + " (status: " + statusOdluke + ")", Tip = "warning" });
                }
            }

            return obavestenja.Take(6).ToList();
        }

        public DataTable DajPoslednjeAktivnosti(int maxBroj)
        {
            IstorijaAktivnostiLogika istorijaLogika = new IstorijaAktivnostiLogika(this.stringKonekcije);
            return istorijaLogika.DajPoslednjeAktivnosti(maxBroj);
        }

        private int DajBrojAktivnihGlasanja()
        {
            int brojAktivnih = 0;
            GlasLogika glasLogika = new GlasLogika(this.stringKonekcije);
            OdlukaLogika odlukaLogika = new OdlukaLogika(this.stringKonekcije);

            foreach (OdlukaKlasa odluka in odlukaLogika.DajSveOdlukeZaGlasanjeKaoListu())
            {
                if (glasLogika.DaLiJeGlasanjeZakljucano(odluka.IDOdluka) == false)
                {
                    brojAktivnih++;
                }
            }

            return brojAktivnih;
        }
    }
}
