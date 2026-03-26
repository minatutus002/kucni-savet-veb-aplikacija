using System;
using System.Data;
using KlasePodataka;

namespace PoslovnaLogika
{
    public class IstorijaAktivnostiLogika
    {
        // CRC: Poslovna logika za istoriju aktivnosti; Saradjuje sa: SPIstorijaAktivnostiDBKlasa.
        private readonly IIstorijaAktivnostiRepozitorijum istorijaDB;

        public IstorijaAktivnostiLogika(string stringKonekcije)
            : this(stringKonekcije, null)
        {
            // Delegira inicijalizaciju na konstruktor sa opcionalnim repozitorijumom.
        }

        public IstorijaAktivnostiLogika(string stringKonekcije, IIstorijaAktivnostiRepozitorijum istorijaRepozitorijum)
        {
            // Namena: Inicijalizacija poslovne logike istorije aktivnosti.
            this.istorijaDB = istorijaRepozitorijum ?? new SPIstorijaAktivnostiDBKlasa(stringKonekcije);
        }

        public bool EvidentirajAktivnost(string entitet, int entitetId, string akcija, string opis, string korisnikPrikaz)
        {
            // Namena: Upisuje novu stavku u istoriju aktivnosti.
            AktivnostKlasa aktivnost = new AktivnostKlasa();
            aktivnost.Entitet = entitet;
            aktivnost.EntitetId = entitetId;
            aktivnost.Akcija = akcija;
            aktivnost.Opis = opis;
            aktivnost.DatumVreme = DateTime.Now;
            aktivnost.KorisnikPrikaz = korisnikPrikaz;
            return this.istorijaDB.DodajAktivnost(aktivnost);
        }

        public DataTable DajPoslednjeAktivnosti(int maxBroj)
        {
            // Namena: Vraća poslednje aktivnosti do zadatog maksimuma.
            if (maxBroj <= 0)
            {
                return new DataTable();
            }

            return this.istorijaDB.DajPoslednjeAktivnosti(maxBroj);
        }

        public bool DaLiJeSastanakOtkazan(int idSastanak)
        {
            // Namena: Proverava da li je sastanak ranije evidentiran kao otkazan.
            if (idSastanak <= 0)
            {
                return false;
            }

            return this.istorijaDB.DaLiJeSastanakOtkazan(idSastanak);
        }
    }
}
