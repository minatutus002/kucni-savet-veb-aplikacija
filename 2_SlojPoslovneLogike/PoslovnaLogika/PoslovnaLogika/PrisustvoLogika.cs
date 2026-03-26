using System;
using System.Collections.Generic;
using System.Data;
using KlaseMapiranja;
using KlasePodataka;

namespace PoslovnaLogika
{
    public class PrisustvoLogika
    {
        // CRC: Poslovna pravila za prisustva; Saradjuje sa: SPPrisustvoDBKlasa, PrisustvoMapiranjeKlasa.
        private readonly IPrisustvoRepozitorijum prisustvoDB;

        public PrisustvoLogika(string stringKonekcije)
            : this(stringKonekcije, null)
        {
            // Delegira inicijalizaciju na konstruktor sa opcionalnim repozitorijumom.
        }

        public PrisustvoLogika(string stringKonekcije, IPrisustvoRepozitorijum prisustvoRepozitorijum)
        {
            // Namena: Inicijalizacija poslovne logike prisustva.
            this.prisustvoDB = prisustvoRepozitorijum ?? new SPPrisustvoDBKlasa(stringKonekcije);
        }

        public DataTable DajPrisustvaZaSastanak(int idSastanak)
        {
            // Namena: Vraća evidenciju prisustva za izabrani sastanak.
            if (idSastanak <= 0)
            {
                return new DataTable();
            }

            return this.prisustvoDB.DajPrisustvaZaSastanak(idSastanak);
        }

        public List<PrisustvoKlasa> DajPrisustvaZaSastanakKaoListu(int idSastanak)
        {
            // Namena: Vraća evidenciju prisustva kao listu objekata.
            PrisustvoListaKlasa listaPrisustava = new PrisustvoListaKlasa();

            foreach (PrisustvoKlasa prisustvo in PrisustvoMapiranjeKlasa.MapirajTabelu(this.DajPrisustvaZaSastanak(idSastanak)))
            {
                listaPrisustava.DodajElement(prisustvo);
            }

            return listaPrisustava.ListaPrisustava;
        }

        public bool SacuvajPrisustvo(PrisustvoKlasa prisustvo)
        {
            // Namena: Čuva evidenciju prisustva uz validaciju.
            if (this.ValidirajPrisustvo(prisustvo) == false)
            {
                return false;
            }

            return this.prisustvoDB.SacuvajPrisustvo(prisustvo);
        }

        public bool SacuvajPrisustvo(int idSastanak, int idKorisnik, bool prisutan)
        {
            // Namena: Kreira evidenciju prisustva iz parametara i čuva je.
            PrisustvoKlasa prisustvo = new PrisustvoKlasa();
            prisustvo.IDSastanak = idSastanak;
            prisustvo.IDKorisnik = idKorisnik;
            prisustvo.Prisutan = prisutan;
            prisustvo.DatumEvidencije = DateTime.Now;
            return this.SacuvajPrisustvo(prisustvo);
        }

        public bool ObrisiPrisustvo(int idPrisustvo)
        {
            // Namena: Briše evidenciju prisustva po identifikatoru.
            if (idPrisustvo <= 0)
            {
                return false;
            }

            return this.prisustvoDB.ObrisiPrisustvo(idPrisustvo);
        }

        public int DajBrojPrisutnihZaSastanak(int idSastanak)
        {
            // Namena: Vraća broj prisutnih korisnika za izabrani sastanak.
            if (idSastanak <= 0)
            {
                return 0;
            }

            return this.prisustvoDB.DajBrojPrisutnihZaSastanak(idSastanak);
        }

        public int DajUkupanBrojEvidentiranihPrisustava()
        {
            // Namena: Vraća ukupan broj evidentiranih prisustava.
            return this.prisustvoDB.DajUkupanBrojEvidentiranihPrisustava();
        }

        private bool ValidirajPrisustvo(PrisustvoKlasa prisustvo)
        {
            // Namena: Poslovna validacija evidencije prisustva.
            if (prisustvo == null)
            {
                return false;
            }

            if (prisustvo.IDSastanak <= 0)
            {
                return false;
            }

            if (prisustvo.IDKorisnik <= 0)
            {
                return false;
            }

            return prisustvo.DatumEvidencije != DateTime.MinValue;
        }
    }
}
