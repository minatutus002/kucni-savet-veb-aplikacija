using System;
using System.Collections.Generic;
using System.Data;
using KlaseMapiranja;
using KlasePodataka;

namespace PoslovnaLogika
{
    public class OdlukaLogika
    {
        // CRC: Poslovna pravila za odluke; Saradjuje sa: SPOdlukaDBKlasa, OdlukaMapiranjeKlasa.
        private const int MaksimalanBrojDanaZaDonosenjeOdlukePosleSastanka = 7;
        private readonly IOdlukaRepozitorijum odlukaDB;
        private readonly string stringKonekcije;

        public OdlukaLogika(string stringKonekcije)
            : this(stringKonekcije, null)
        {
            // Delegira inicijalizaciju na konstruktor sa opcionalnim repozitorijumom.
        }

        public OdlukaLogika(string stringKonekcije, IOdlukaRepozitorijum odlukaRepozitorijum)
        {
            // Namena: Inicijalizacija poslovne logike odluka.
            this.stringKonekcije = stringKonekcije;
            this.odlukaDB = odlukaRepozitorijum ?? new SPOdlukaDBKlasa(stringKonekcije);
        }

        public DataTable DajSveOdluke()
        {
            // Namena: Vraća sve odluke.
            return this.odlukaDB.DajSveOdluke();
        }

        public DataTable DajOdlukeSaTackamaISastancimaZaTacku(int idTacka)
        {
            // Namena: Vraća odluke preko pogleda sa tačkom dnevnog reda i sastankom.
            if (idTacka <= 0)
            {
                return new DataTable();
            }

            return this.odlukaDB.DajOdlukeSaTackamaISastancimaZaTacku(idTacka);
        }

        public List<OdlukaKlasa> DajSveOdlukeKaoListu()
        {
            // Namena: Vraća sve odluke kao listu objekata.
            OdlukaListaKlasa listaOdluka = new OdlukaListaKlasa();

            foreach (OdlukaKlasa odluka in OdlukaMapiranjeKlasa.MapirajTabelu(this.odlukaDB.DajSveOdluke()))
            {
                listaOdluka.DodajElement(odluka);
            }

            return listaOdluka.ListaOdluka;
        }

        public DataTable DajOdlukuPoId(int idOdluka)
        {
            // Namena: Vraća odluku po ID-u.
            if (idOdluka <= 0)
            {
                return new DataTable();
            }

            return this.odlukaDB.DajOdlukuPoId(idOdluka);
        }

        public OdlukaKlasa DajOdlukuPoIdKaoObjekat(int idOdluka)
        {
            // Namena: Vraća odluku po ID-u kao objekat.
            DataTable tabela = this.DajOdlukuPoId(idOdluka);
            return OdlukaMapiranjeKlasa.MapirajRed(MapiranjePomocnikKlasa.DajPrviRedIliNull(tabela));
        }

        public bool DodajNovuOdluku(OdlukaKlasa odluka)
        {
            // Namena: Dodaje novu odluku uz validaciju.
            if (this.ValidirajOdluku(odluka) == false)
            {
                return false;
            }

            return this.odlukaDB.DodajNovuOdluku(odluka);
        }

        public bool IzmeniOdluku(OdlukaKlasa odluka)
        {
            // Namena: Izmena odluke uz validaciju.
            if (this.ValidirajOdluku(odluka) == false)
            {
                return false;
            }

            if (odluka.IDOdluka <= 0)
            {
                return false;
            }

            return this.odlukaDB.IzmeniOdluku(odluka);
        }

        public bool ObrisiOdluku(int idOdluka)
        {
            // Namena: Brisanje odluke.
            if (idOdluka <= 0)
            {
                return false;
            }

            return this.odlukaDB.ObrisiOdluku(idOdluka);
        }

        private bool ValidirajOdluku(OdlukaKlasa odluka)
        {
            // Namena: Poslovna validacija odluke.
            if (odluka == null)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(odluka.TekstOdluke))
            {
                return false;
            }

            if (odluka.DatumDonosenja == DateTime.MinValue)
            {
                return false;
            }

            if (odluka.IDTacka <= 0)
            {
                return false;
            }

            return string.IsNullOrWhiteSpace(this.DajPorukuNeispravnogDatumaOdluke(odluka.IDTacka, odluka.DatumDonosenja));
        }

        public string DajPorukuNeispravnogDatumaOdluke(int idTacka, DateTime datumDonosenja)
        {
            // Namena: Vraća poruku ako datum odluke nije usklađen sa terminom povezanog sastanka.
            if (idTacka <= 0 || datumDonosenja == DateTime.MinValue)
            {
                return string.Empty;
            }

            TackaDnevnogRedaLogika tackaLogika = new TackaDnevnogRedaLogika(this.stringKonekcije);
            TackaDnevnogRedaKlasa tacka = tackaLogika.DajTackuDnevnogRedaPoIdKaoObjekat(idTacka);

            if (tacka == null)
            {
                return "Izabrana tačka dnevnog reda nije pronađena.";
            }

            SastanakLogika sastanakLogika = new SastanakLogika(this.stringKonekcije);
            SastanakKlasa sastanak = sastanakLogika.DajSastanakPoIdKaoObjekat(tacka.IDSastanak);

            if (sastanak == null)
            {
                return "Sastanak za izabranu tačku dnevnog reda nije pronađen.";
            }

            DateTime datumSastanka = sastanak.DatumVreme.Date;
            DateTime datumOdluke = datumDonosenja.Date;

            if (datumOdluke < datumSastanka)
            {
                return "Datum odluke ne može biti pre datuma sastanka.";
            }

            if (datumOdluke > datumSastanka.AddDays(MaksimalanBrojDanaZaDonosenjeOdlukePosleSastanka))
            {
                return "Datum odluke ne može biti više od 7 dana posle datuma sastanka.";
            }

            return string.Empty;
        }

        public bool DodajNovuOdluku(string tekstOdluke, DateTime datumDonosenja, int idTacka)
        {
            // Namena: Kreira odluku iz parametara i dodaje je.
            OdlukaKlasa odluka = new OdlukaKlasa();
            odluka.TekstOdluke = tekstOdluke;
            odluka.DatumDonosenja = datumDonosenja;
            odluka.IDTacka = idTacka;

            return this.DodajNovuOdluku(odluka);
        }

        public bool IzmeniOdluku(int idOdluka, string tekstOdluke, DateTime datumDonosenja, int idTacka)
        {
            // Namena: Kreira odluku iz parametara i menja je.
            OdlukaKlasa odluka = new OdlukaKlasa();
            odluka.IDOdluka = idOdluka;
            odluka.TekstOdluke = tekstOdluke;
            odluka.DatumDonosenja = datumDonosenja;
            odluka.IDTacka = idTacka;

            return this.IzmeniOdluku(odluka);
        }

        public DataTable DajOdlukeZaTacku(int idTacka)
        {
            // Namena: Vraća odluke za tačku dnevnog reda.
            if (idTacka <= 0)
            {
                return new DataTable();
            }

            return this.odlukaDB.DajOdlukeZaTacku(idTacka);
        }

        public List<OdlukaKlasa> DajOdlukeZaTackuKaoListu(int idTacka)
        {
            // Namena: Vraća odluke za tačku dnevnog reda kao listu objekata.
            OdlukaListaKlasa listaOdluka = new OdlukaListaKlasa();

            foreach (OdlukaKlasa odluka in OdlukaMapiranjeKlasa.MapirajTabelu(this.DajOdlukeZaTacku(idTacka)))
            {
                listaOdluka.DodajElement(odluka);
            }

            return listaOdluka.ListaOdluka;
        }

        public bool TackaVecImaOdluku(int idTacka)
        {
            // Namena: Provera da li tačka već ima odluku.
            if (idTacka <= 0)
            {
                return false;
            }

            return this.DajOdlukeZaTackuKaoListu(idTacka).Count > 0;
        }

        public DataTable DajSveOdlukeZaGlasanje()
        {
            // Namena: Vraća odluke za glasanje.
            return this.odlukaDB.DajSveOdlukeZaGlasanje();
        }

        public List<OdlukaKlasa> DajSveOdlukeZaGlasanjeKaoListu()
        {
            // Namena: Vraća odluke za glasanje kao listu objekata.
            OdlukaListaKlasa listaOdluka = new OdlukaListaKlasa();

            foreach (OdlukaKlasa odluka in OdlukaMapiranjeKlasa.MapirajTabelu(this.odlukaDB.DajSveOdlukeZaGlasanje()))
            {
                listaOdluka.DodajElement(odluka);
            }

            return listaOdluka.ListaOdluka;
        }

        public DataTable DajDetaljeOdlukePoId(int idOdluka)
        {
            // Namena: Vraća proširene podatke o odluci zajedno sa sastankom.
            if (idOdluka <= 0)
            {
                return new DataTable();
            }

            return this.odlukaDB.DajDetaljeOdlukePoId(idOdluka);
        }

        public string DajStatusOdluke(int idOdluka)
        {
            // Namena: Vraća izvedeni status odluke na osnovu rezimea glasanja i statusa sastanka.
            DataTable tabela = this.DajDetaljeOdlukePoId(idOdluka);

            if (tabela.Rows.Count == 0)
            {
                return string.Empty;
            }

            DataRow red = tabela.Rows[0];
            int idSastanak = StatusPomocnikKlasa.DajCelobrojnuVrednost(red, "IDSastanak");
            DateTime datumVremeSastanka = red["DatumVremeSastanka"] == DBNull.Value ? DateTime.MinValue : (DateTime)red["DatumVremeSastanka"];
            IstorijaAktivnostiLogika istorijaLogika = new IstorijaAktivnostiLogika(this.stringKonekcije);
            bool otkazan = istorijaLogika.DaLiJeSastanakOtkazan(idSastanak);
            bool glasanjeZakljucano = StatusPomocnikKlasa.DaLiJeGlasanjeZakljucano(datumVremeSastanka, otkazan);
            GlasLogika glasLogika = new GlasLogika(this.stringKonekcije);
            DataTable tabelaRezime = glasLogika.DajRezimeGlasanjaPoOdluci(idOdluka);
            KorisnikLogika korisnikLogika = new KorisnikLogika(this.stringKonekcije);
            int brojStanara = korisnikLogika.DajBrojStanara();
            int minimalniBrojGlasova = (brojStanara / 2) + 1;
            int brojZa = 0;
            int brojProtiv = 0;
            int brojGlasova = 0;

            if (tabelaRezime.Rows.Count > 0)
            {
                DataRow redRezimea = tabelaRezime.Rows[0];
                brojZa = StatusPomocnikKlasa.DajCelobrojnuVrednost(redRezimea, "BrojZa");
                brojProtiv = StatusPomocnikKlasa.DajCelobrojnuVrednost(redRezimea, "BrojProtiv");
                brojGlasova = StatusPomocnikKlasa.DajCelobrojnuVrednost(redRezimea, "UkupanBrojGlasova");
            }

            return StatusPomocnikKlasa.DajStatusOdluke(glasanjeZakljucano, brojGlasova >= minimalniBrojGlasova, brojZa, brojProtiv);
        }
    }
}
