using System.Collections.Generic;
using System.Data;
using KlaseMapiranja;
using KlasePodataka;

namespace PoslovnaLogika
{
    public class ZgradaLogika
    {
        // CRC: Poslovna pravila za zgrade; Saradjuje sa: SPZgradaDBKlasa, ZgradaMapiranjeKlasa.
        private readonly SPZgradaDBKlasa zgradaDB;

        public ZgradaLogika(string stringKonekcije)
        {
            // Namena: Inicijalizacija poslovne logike zgrada.
            this.zgradaDB = new SPZgradaDBKlasa(stringKonekcije);
        }

        public DataTable DajSveZgrade()
        {
            // Namena: Vraća sve zgrade.
            return this.zgradaDB.DajSveZgrade();
        }

        public List<ZgradaKlasa> DajSveZgradeKaoListu()
        {
            // Namena: Vraća sve zgrade kao listu objekata.
            ZgradaListaKlasa listaZgrada = new ZgradaListaKlasa();

            foreach (ZgradaKlasa zgrada in ZgradaMapiranjeKlasa.MapirajTabelu(this.zgradaDB.DajSveZgrade()))
            {
                listaZgrada.DodajElement(zgrada);
            }

            return listaZgrada.ListaZgrada;
        }

        public DataTable DajZgraduPoId(int idZgrada)
        {
            // Namena: Vraća zgradu po ID-u.
            if (idZgrada <= 0)
            {
                return new DataTable();
            }

            return this.zgradaDB.DajZgraduPoId(idZgrada);
        }

        public ZgradaKlasa DajZgraduPoIdKaoObjekat(int idZgrada)
        {
            // Namena: Vraća zgradu po ID-u kao objekat.
            DataTable tabela = this.DajZgraduPoId(idZgrada);
            return ZgradaMapiranjeKlasa.MapirajRed(MapiranjePomocnikKlasa.DajPrviRedIliNull(tabela));
        }

        public bool DodajNovuZgradu(ZgradaKlasa zgrada)
        {
            // Namena: Dodaje novu zgradu uz validaciju.
            if (this.ValidirajZgradu(zgrada) == false)
            {
                return false;
            }

            return this.zgradaDB.DodajNovuZgradu(zgrada);
        }

        public bool IzmeniZgradu(ZgradaKlasa zgrada)
        {
            // Namena: Izmena zgrade uz validaciju.
            if (this.ValidirajZgradu(zgrada) == false)
            {
                return false;
            }

            if (zgrada.IDZgrada <= 0)
            {
                return false;
            }

            return this.zgradaDB.IzmeniZgradu(zgrada);
        }

        public bool ObrisiZgradu(int idZgrada)
        {
            // Namena: Brisanje zgrade.
            if (idZgrada <= 0)
            {
                return false;
            }

            return this.zgradaDB.ObrisiZgradu(idZgrada);
        }

        private bool ValidirajZgradu(ZgradaKlasa zgrada)
        {
            // Namena: Poslovna validacija zgrade.
            if (zgrada == null)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(zgrada.Naziv))
            {
                return false;
            }

            return string.IsNullOrWhiteSpace(zgrada.Adresa) == false;
        }
    }
}
