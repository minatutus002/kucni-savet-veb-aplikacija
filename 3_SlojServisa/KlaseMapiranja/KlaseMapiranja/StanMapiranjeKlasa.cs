using System.Collections.Generic;
using System.Data;
using KlasePodataka;

namespace KlaseMapiranja
{
    public static class StanMapiranjeKlasa
    {
        // CRC: Mapiranje podataka stana; Saradjuje sa: StanKlasa, DataTable rezultatima iz baze.

        public static StanKlasa MapirajRed(DataRow red)
        {
            if (red == null)
            {
                return null;
            }

            StanKlasa stan = new StanKlasa();
            stan.IDStan = MapiranjePomocnikKlasa.DajInt(red, "IDStan");
            stan.BrojStana = MapiranjePomocnikKlasa.DajInt(red, "BrojStana");
            stan.Sprat = MapiranjePomocnikKlasa.DajInt(red, "Sprat");
            stan.IDZgrada = MapiranjePomocnikKlasa.DajInt(red, "IDZgrada");

            return stan;
        }

        public static List<StanKlasa> MapirajTabelu(DataTable tabela)
        {
            List<StanKlasa> stanovi = new List<StanKlasa>();

            if (tabela == null)
            {
                return stanovi;
            }

            foreach (DataRow red in tabela.Rows)
            {
                stanovi.Add(MapirajRed(red));
            }

            return stanovi;
        }
    }
}
