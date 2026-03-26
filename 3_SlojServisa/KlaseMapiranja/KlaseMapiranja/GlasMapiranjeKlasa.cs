using System.Collections.Generic;
using System.Data;
using KlasePodataka;

namespace KlaseMapiranja
{
    public static class GlasMapiranjeKlasa
    {
        // CRC: Mapiranje podataka glasa; Saradjuje sa: GlasKlasa, DataTable rezultatima iz baze.

        public static GlasKlasa MapirajRed(DataRow red)
        {
            if (red == null)
            {
                return null;
            }

            GlasKlasa glas = new GlasKlasa();
            glas.IDGlas = MapiranjePomocnikKlasa.DajInt(red, "IDGlas");
            glas.TipGlasa = MapiranjePomocnikKlasa.DajString(red, "TipGlasa");
            glas.DatumGlasanja = MapiranjePomocnikKlasa.DajDatumVreme(red, "DatumGlasanja");
            glas.IDOdluka = MapiranjePomocnikKlasa.DajInt(red, "IDOdluka");
            glas.IDKorisnik = MapiranjePomocnikKlasa.DajInt(red, "IDKorisnik");

            return glas;
        }

        public static List<GlasKlasa> MapirajTabelu(DataTable tabela)
        {
            List<GlasKlasa> glasovi = new List<GlasKlasa>();

            if (tabela == null)
            {
                return glasovi;
            }

            foreach (DataRow red in tabela.Rows)
            {
                glasovi.Add(MapirajRed(red));
            }

            return glasovi;
        }
    }
}
