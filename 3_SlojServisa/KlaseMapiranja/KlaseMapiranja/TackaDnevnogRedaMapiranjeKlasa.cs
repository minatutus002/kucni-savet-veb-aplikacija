using System.Collections.Generic;
using System.Data;
using KlasePodataka;

namespace KlaseMapiranja
{
    public static class TackaDnevnogRedaMapiranjeKlasa
    {
        // CRC: Mapiranje podataka tacke dnevnog reda; Saradjuje sa: TackaDnevnogRedaKlasa, DataTable rezultatima iz baze.

        public static TackaDnevnogRedaKlasa MapirajRed(DataRow red)
        {
            if (red == null)
            {
                return null;
            }

            TackaDnevnogRedaKlasa tacka = new TackaDnevnogRedaKlasa();
            tacka.IDTacka = MapiranjePomocnikKlasa.DajInt(red, "IDTacka");
            tacka.Naziv = MapiranjePomocnikKlasa.DajString(red, "Naziv");
            tacka.Opis = MapiranjePomocnikKlasa.DajString(red, "Opis");
            tacka.RedniBroj = MapiranjePomocnikKlasa.DajInt(red, "RedniBroj");
            tacka.IDSastanak = MapiranjePomocnikKlasa.DajInt(red, "IDSastanak");

            return tacka;
        }

        public static List<TackaDnevnogRedaKlasa> MapirajTabelu(DataTable tabela)
        {
            List<TackaDnevnogRedaKlasa> tacke = new List<TackaDnevnogRedaKlasa>();

            if (tabela == null)
            {
                return tacke;
            }

            foreach (DataRow red in tabela.Rows)
            {
                tacke.Add(MapirajRed(red));
            }

            return tacke;
        }
    }
}
