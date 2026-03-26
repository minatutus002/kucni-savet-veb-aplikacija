using System.Collections.Generic;
using System.Data;
using KlasePodataka;

namespace KlaseMapiranja
{
    public static class OdlukaMapiranjeKlasa
    {
        // CRC: Mapiranje podataka odluke; Saradjuje sa: OdlukaKlasa, DataTable rezultatima iz baze.

        public static OdlukaKlasa MapirajRed(DataRow red)
        {
            if (red == null)
            {
                return null;
            }

            OdlukaKlasa odluka = new OdlukaKlasa();
            odluka.IDOdluka = MapiranjePomocnikKlasa.DajInt(red, "IDOdluka");
            odluka.TekstOdluke = MapiranjePomocnikKlasa.DajString(red, "TekstOdluke");
            odluka.DatumDonosenja = MapiranjePomocnikKlasa.DajDatumVreme(red, "DatumDonosenja");
            odluka.IDTacka = MapiranjePomocnikKlasa.DajInt(red, "IDTacka");

            return odluka;
        }

        public static List<OdlukaKlasa> MapirajTabelu(DataTable tabela)
        {
            List<OdlukaKlasa> odluke = new List<OdlukaKlasa>();

            if (tabela == null)
            {
                return odluke;
            }

            foreach (DataRow red in tabela.Rows)
            {
                odluke.Add(MapirajRed(red));
            }

            return odluke;
        }
    }
}
