using System.Collections.Generic;
using System.Data;
using KlasePodataka;

namespace KlaseMapiranja
{
    public static class SastanakMapiranjeKlasa
    {
        // CRC: Mapiranje podataka sastanka; Saradjuje sa: SastanakKlasa, DataTable rezultatima iz baze.

        public static SastanakKlasa MapirajRed(DataRow red)
        {
            if (red == null)
            {
                return null;
            }

            SastanakKlasa sastanak = new SastanakKlasa();
            sastanak.IDSastanak = MapiranjePomocnikKlasa.DajInt(red, "IDSastanak");
            sastanak.DatumVreme = MapiranjePomocnikKlasa.DajDatumVreme(red, "DatumVreme");
            sastanak.Mesto = MapiranjePomocnikKlasa.DajString(red, "Mesto");
            sastanak.Tema = MapiranjePomocnikKlasa.DajString(red, "Tema");
            sastanak.Opis = MapiranjePomocnikKlasa.DajString(red, "Opis");
            sastanak.IDZgrada = MapiranjePomocnikKlasa.DajInt(red, "IDZgrada");

            return sastanak;
        }

        public static List<SastanakKlasa> MapirajTabelu(DataTable tabela)
        {
            List<SastanakKlasa> sastanci = new List<SastanakKlasa>();

            if (tabela == null)
            {
                return sastanci;
            }

            foreach (DataRow red in tabela.Rows)
            {
                sastanci.Add(MapirajRed(red));
            }

            return sastanci;
        }
    }
}
