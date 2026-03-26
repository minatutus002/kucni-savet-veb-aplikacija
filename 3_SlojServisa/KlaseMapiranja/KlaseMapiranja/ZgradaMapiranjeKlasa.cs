using System.Collections.Generic;
using System.Data;
using KlasePodataka;

namespace KlaseMapiranja
{
    public static class ZgradaMapiranjeKlasa
    {
        // CRC: Mapiranje podataka zgrade; Saradjuje sa: ZgradaKlasa, DataTable rezultatima iz baze.

        public static ZgradaKlasa MapirajRed(DataRow red)
        {
            if (red == null)
            {
                return null;
            }

            ZgradaKlasa zgrada = new ZgradaKlasa();
            zgrada.IDZgrada = MapiranjePomocnikKlasa.DajInt(red, "IDZgrada");
            zgrada.Naziv = MapiranjePomocnikKlasa.DajString(red, "Naziv");
            zgrada.Adresa = MapiranjePomocnikKlasa.DajString(red, "Adresa");

            return zgrada;
        }

        public static List<ZgradaKlasa> MapirajTabelu(DataTable tabela)
        {
            List<ZgradaKlasa> zgrade = new List<ZgradaKlasa>();

            if (tabela == null)
            {
                return zgrade;
            }

            foreach (DataRow red in tabela.Rows)
            {
                zgrade.Add(MapirajRed(red));
            }

            return zgrade;
        }
    }
}
