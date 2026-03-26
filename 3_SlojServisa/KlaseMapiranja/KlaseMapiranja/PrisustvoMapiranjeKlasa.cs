using System.Data;
using KlasePodataka;

namespace KlaseMapiranja
{
    public static class PrisustvoMapiranjeKlasa
    {
        // CRC: Mapiranje podataka prisustva; Saradjuje sa: PrisustvoKlasa, MapiranjePomocnikKlasa.
        public static PrisustvoKlasa MapirajRed(DataRow red)
        {
            if (red == null)
            {
                return null;
            }
            else
            {
                PrisustvoKlasa prisustvo = new PrisustvoKlasa();
                prisustvo.IDPrisustvo = MapiranjePomocnikKlasa.DajInt(red, "IDPrisustvo");
                prisustvo.DatumEvidencije = MapiranjePomocnikKlasa.DajDateTime(red, "DatumEvidencije");
                prisustvo.Prisutan = MapiranjePomocnikKlasa.DajBool(red, "Prisutan");
                prisustvo.IDSastanak = MapiranjePomocnikKlasa.DajInt(red, "IDSastanak");
                prisustvo.IDKorisnik = MapiranjePomocnikKlasa.DajInt(red, "IDKorisnik");
                return prisustvo;
            }
        }

        public static System.Collections.Generic.List<PrisustvoKlasa> MapirajTabelu(DataTable tabela)
        {
            System.Collections.Generic.List<PrisustvoKlasa> lista = new System.Collections.Generic.List<PrisustvoKlasa>();

            if (tabela != null)
            {
                foreach (DataRow red in tabela.Rows)
                {
                    PrisustvoKlasa prisustvo = MapirajRed(red);

                    if (prisustvo != null)
                    {
                        lista.Add(prisustvo);
                    }
                }
            }

            return lista;
        }
    }
}
