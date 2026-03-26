using System;
using System.Collections.Generic;
using System.Data;
using KlaseMapiranja;
using KlasePodataka;

namespace PoslovnaLogika
{
    public class SastanakLogika
    {
        // CRC: Poslovna pravila za sastanke; Saradjuje sa: SPSastanakDBKlasa, SastanakMapiranjeKlasa.
        private readonly ISastanakRepozitorijum sastanakDB;
        private readonly string stringKonekcije;

        public SastanakLogika(string stringKonekcije)
            : this(stringKonekcije, null)
        {
            // Delegira inicijalizaciju na konstruktor sa opcionalnim repozitorijumom.
        }

        public SastanakLogika(string stringKonekcije, ISastanakRepozitorijum sastanakRepozitorijum)
        {
            // Namena: Inicijalizacija poslovne logike sastanaka.
            this.stringKonekcije = stringKonekcije;
            this.sastanakDB = sastanakRepozitorijum ?? new SPSastanakDBKlasa(stringKonekcije);
        }

        public DataTable DajSveSastanke()
        {
            // Namena: Vraća sve sastanke.
            return this.sastanakDB.DajSveSastanke();
        }

        public DataTable DajSveSastankeSaStatistikom()
        {
            // Namena: Vraća sastanke preko pogleda sa statistikom.
            return this.sastanakDB.DajSveSastankeSaStatistikom();
        }

        public List<SastanakKlasa> DajSveSastankeKaoListu()
        {
            // Namena: Vraća sve sastanke kao listu objekata.
            SastanakListaKlasa listaSastanaka = new SastanakListaKlasa();

            foreach (SastanakKlasa sastanak in SastanakMapiranjeKlasa.MapirajTabelu(this.sastanakDB.DajSveSastanke()))
            {
                listaSastanaka.DodajElement(sastanak);
            }

            return listaSastanaka.ListaSastanaka;
        }

        public DataTable DajSastanakPoId(int idSastanak)
        {
            // Namena: Vraća sastanak po ID-u.
            if (idSastanak <= 0)
            {
                return new DataTable();
            }

            return this.sastanakDB.DajSastanakPoId(idSastanak);
        }

        public SastanakKlasa DajSastanakPoIdKaoObjekat(int idSastanak)
        {
            // Namena: Vraća sastanak po ID-u kao objekat.
            DataTable tabela = this.DajSastanakPoId(idSastanak);
            return SastanakMapiranjeKlasa.MapirajRed(MapiranjePomocnikKlasa.DajPrviRedIliNull(tabela));
        }

        public bool DodajNoviSastanak(SastanakKlasa sastanak)
        {
            // Namena: Dodaje novi sastanak uz validaciju.
            if (this.ValidirajSastanak(sastanak) == false)
            {
                return false;
            }

            return this.sastanakDB.DodajNoviSastanak(sastanak);
        }

        public bool IzmeniSastanak(SastanakKlasa sastanak)
        {
            // Namena: Izmena sastanka uz validaciju.
            if (this.ValidirajSastanak(sastanak) == false)
            {
                return false;
            }

            if (sastanak.IDSastanak <= 0)
            {
                return false;
            }

            return this.sastanakDB.IzmeniSastanak(sastanak);
        }

        public bool ObrisiSastanak(int idSastanak)
        {
            // Namena: Brisanje sastanka.
            if (idSastanak <= 0)
            {
                return false;
            }

            return this.sastanakDB.ObrisiSastanak(idSastanak);
        }

        private bool ValidirajSastanak(SastanakKlasa sastanak)
        {
            // Namena: Poslovna validacija sastanka.
            if (sastanak == null)
            {
                return false;
            }

            if (sastanak.DatumVreme == DateTime.MinValue)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(this.DajPorukuNeispravnogDatumaSastanka(sastanak.DatumVreme)) == false)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(sastanak.Mesto))
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(sastanak.Tema))
            {
                return false;
            }

            if (sastanak.IDZgrada <= 0)
            {
                return false;
            }

            return this.PostojiDupliTermin(sastanak) == false;
        }

        public string DajPorukuNeispravnogDatumaSastanka(DateTime datumVreme)
        {
            // Namena: Vraća poruku ako datum sastanka nije dozvoljen za zakazivanje.
            if (datumVreme == DateTime.MinValue)
            {
                return string.Empty;
            }

            if (datumVreme < DateTime.Now)
            {
                return "Sastanak nije moguće zakazati za datum i vreme u prošlosti.";
            }

            return string.Empty;
        }

        public bool DodajNoviSastanak(DateTime datumVreme, string mesto, string tema, string opis, int idZgrada)
        {
            // Namena: Kreira sastanak iz parametara i dodaje ga.
            SastanakKlasa sastanak = new SastanakKlasa();
            sastanak.DatumVreme = datumVreme;
            sastanak.Mesto = mesto;
            sastanak.Tema = tema;
            sastanak.Opis = opis;
            sastanak.IDZgrada = idZgrada;

            return this.DodajNoviSastanak(sastanak);
        }

        public bool IzmeniSastanak(int idSastanak, DateTime datumVreme, string mesto, string tema, string opis, int idZgrada)
        {
            // Namena: Kreira sastanak iz parametara i menja ga.
            SastanakKlasa sastanak = new SastanakKlasa();
            sastanak.IDSastanak = idSastanak;
            sastanak.DatumVreme = datumVreme;
            sastanak.Mesto = mesto;
            sastanak.Tema = tema;
            sastanak.Opis = opis;
            sastanak.IDZgrada = idZgrada;

            return this.IzmeniSastanak(sastanak);
        }

        public DataTable DajIzvestajSastanka(int idSastanak)
        {
            // Namena: Vraća izveštaj sastanka.
            if (idSastanak <= 0)
            {
                return new DataTable();
            }

            return this.sastanakDB.DajIzvestajSastanka(idSastanak);
        }

        public string DajStatusSastanka(int idSastanak)
        {
            // Namena: Vraća status sastanka na osnovu termina i eventualnog otkazivanja.
            SastanakKlasa sastanak = this.DajSastanakPoIdKaoObjekat(idSastanak);

            if (sastanak == null)
            {
                return string.Empty;
            }

            IstorijaAktivnostiLogika istorijaLogika = new IstorijaAktivnostiLogika(this.stringKonekcije);
            bool otkazan = istorijaLogika.DaLiJeSastanakOtkazan(idSastanak);
            return StatusPomocnikKlasa.DajStatusSastanka(sastanak.DatumVreme, otkazan);
        }

        public bool DaLiJeSastanakOtkazan(int idSastanak)
        {
            // Namena: Provera da li je sastanak označen kao otkazan.
            IstorijaAktivnostiLogika istorijaLogika = new IstorijaAktivnostiLogika(this.stringKonekcije);
            return istorijaLogika.DaLiJeSastanakOtkazan(idSastanak);
        }

        public bool DaLiPostojiDupliTermin(DateTime datumVreme, string mesto, int idSastanak)
        {
            // Namena: Javna provera zauzetosti termina radi prikaza precizne poruke korisniku.
            SastanakKlasa sastanak = new SastanakKlasa();
            sastanak.IDSastanak = idSastanak;
            sastanak.DatumVreme = datumVreme;
            sastanak.Mesto = mesto;
            return this.PostojiDupliTermin(sastanak);
        }

        private bool PostojiDupliTermin(SastanakKlasa sastanak)
        {
            // Namena: Provera da li već postoji sastanak u istom terminu i na istom mestu.
            foreach (SastanakKlasa postojeciSastanak in this.DajSveSastankeKaoListu())
            {
                if (postojeciSastanak.IDSastanak != sastanak.IDSastanak)
                {
                    if (postojeciSastanak.DatumVreme == sastanak.DatumVreme)
                    {
                        if (string.Equals(postojeciSastanak.Mesto?.Trim(), sastanak.Mesto?.Trim(), StringComparison.OrdinalIgnoreCase))
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }
    }
}
