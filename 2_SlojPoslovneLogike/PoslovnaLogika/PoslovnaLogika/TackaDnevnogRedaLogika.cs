using System;
using System.Collections.Generic;
using System.Data;
using KlaseMapiranja;
using KlasePodataka;

namespace PoslovnaLogika
{
    public class TackaDnevnogRedaLogika
    {
        // CRC: Poslovna pravila za tacke dnevnog reda; Saradjuje sa: SPTackaDnevnogRedaDBKlasa, TackaDnevnogRedaMapiranjeKlasa.
        private readonly SPTackaDnevnogRedaDBKlasa tackaDB;

        public TackaDnevnogRedaLogika(string stringKonekcije)
        {
            // Namena: Inicijalizacija poslovne logike tacaka dnevnog reda.
            this.tackaDB = new SPTackaDnevnogRedaDBKlasa(stringKonekcije);
        }

        public DataTable DajSveTackeDnevnogReda()
        {
            // Namena: Vraća sve tačke dnevnog reda.
            return this.tackaDB.DajSveTackeDnevnogReda();
        }

        public List<TackaDnevnogRedaKlasa> DajSveTackeDnevnogRedaKaoListu()
        {
            // Namena: Vraća sve tačke dnevnog reda kao listu objekata.
            TackaDnevnogRedaListaKlasa listaTacaka = new TackaDnevnogRedaListaKlasa();

            foreach (TackaDnevnogRedaKlasa tacka in TackaDnevnogRedaMapiranjeKlasa.MapirajTabelu(this.tackaDB.DajSveTackeDnevnogReda()))
            {
                listaTacaka.DodajElement(tacka);
            }

            return listaTacaka.ListaTacaka;
        }

        public DataTable DajTackuDnevnogRedaPoId(int idTacka)
        {
            // Namena: Vraća tačku dnevnog reda po ID-u.
            if (idTacka <= 0)
            {
                return new DataTable();
            }

            return this.tackaDB.DajTackuDnevnogRedaPoId(idTacka);
        }

        public TackaDnevnogRedaKlasa DajTackuDnevnogRedaPoIdKaoObjekat(int idTacka)
        {
            // Namena: Vraća tačku dnevnog reda po ID-u kao objekat.
            DataTable tabela = this.DajTackuDnevnogRedaPoId(idTacka);
            return TackaDnevnogRedaMapiranjeKlasa.MapirajRed(MapiranjePomocnikKlasa.DajPrviRedIliNull(tabela));
        }

        public bool DodajNovuTackuDnevnogReda(TackaDnevnogRedaKlasa tacka)
        {
            // Namena: Dodaje novu tačku dnevnog reda uz validaciju.
            if (this.ValidirajTacku(tacka) == false)
            {
                return false;
            }

            return this.tackaDB.DodajNovuTackuDnevnogReda(tacka);
        }

        public bool IzmeniTackuDnevnogReda(TackaDnevnogRedaKlasa tacka)
        {
            // Namena: Izmena tačke dnevnog reda uz validaciju.
            if (this.ValidirajTacku(tacka) == false)
            {
                return false;
            }

            if (tacka.IDTacka <= 0)
            {
                return false;
            }

            return this.tackaDB.IzmeniTackuDnevnogReda(tacka);
        }

        public bool ObrisiTackuDnevnogReda(int idTacka)
        {
            // Namena: Brisanje tačke dnevnog reda.
            if (idTacka <= 0)
            {
                return false;
            }

            return this.tackaDB.ObrisiTackuDnevnogReda(idTacka);
        }

        private bool ValidirajTacku(TackaDnevnogRedaKlasa tacka)
        {
            // Namena: Poslovna validacija tačke dnevnog reda.
            if (tacka == null)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(tacka.Naziv))
            {
                return false;
            }

            if (tacka.RedniBroj <= 0)
            {
                return false;
            }

            return tacka.IDSastanak > 0;
        }

        public bool DodajNovuTackuDnevnogReda(string naziv, string opis, int redniBroj, int idSastanak)
        {
            // Namena: Kreira tačku iz parametara i dodaje je.
            TackaDnevnogRedaKlasa tacka = new TackaDnevnogRedaKlasa();
            tacka.Naziv = naziv;
            tacka.Opis = opis;
            tacka.RedniBroj = redniBroj;
            tacka.IDSastanak = idSastanak;

            return this.DodajNovuTackuDnevnogReda(tacka);
        }

        public bool IzmeniTackuDnevnogReda(int idTacka, string naziv, string opis, int redniBroj, int idSastanak)
        {
            // Namena: Kreira tačku iz parametara i menja je.
            TackaDnevnogRedaKlasa tacka = new TackaDnevnogRedaKlasa();
            tacka.IDTacka = idTacka;
            tacka.Naziv = naziv;
            tacka.Opis = opis;
            tacka.RedniBroj = redniBroj;
            tacka.IDSastanak = idSastanak;

            return this.IzmeniTackuDnevnogReda(tacka);
        }

        public int DajSledeciRedniBrojZaSastanak(int idSastanak)
        {
            // Namena: Određivanje sledećeg rednog broja za sastanak.
            if (idSastanak <= 0)
            {
                return 1;
            }

            List<TackaDnevnogRedaKlasa> tacke = this.DajTackeZaSastanakKaoListu(idSastanak);
            int trazeniRedniBroj = 1;

            while (true)
            {
                bool pronadjen = false;

                foreach (TackaDnevnogRedaKlasa tacka in tacke)
                {
                    if (tacka.RedniBroj == trazeniRedniBroj)
                    {
                        pronadjen = true;
                        break;
                    }
                }

                if (pronadjen == false)
                {
                    return trazeniRedniBroj;
                }

                trazeniRedniBroj++;
            }
        }

        public DataTable DajTackeZaSastanak(int idSastanak)
        {
            // Namena: Vraća tačke za određeni sastanak.
            if (idSastanak <= 0)
            {
                return new DataTable();
            }

            return this.tackaDB.DajTackeDnevnogRedaZaSastanak(idSastanak);
        }

        public List<TackaDnevnogRedaKlasa> DajTackeZaSastanakKaoListu(int idSastanak)
        {
            // Namena: Vraća tačke za određeni sastanak kao listu objekata.
            TackaDnevnogRedaListaKlasa listaTacaka = new TackaDnevnogRedaListaKlasa();

            foreach (TackaDnevnogRedaKlasa tacka in TackaDnevnogRedaMapiranjeKlasa.MapirajTabelu(this.DajTackeZaSastanak(idSastanak)))
            {
                listaTacaka.DodajElement(tacka);
            }

            return listaTacaka.ListaTacaka;
        }
    }
}
