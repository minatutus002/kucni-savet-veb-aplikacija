using System;
using System.Data;

namespace KlaseMapiranja
{
    public static class MapiranjePomocnikKlasa
    {
        // CRC: Pomocna klasa za bezbedno čitanje vrednosti iz DataRow; Saradjuje sa: svim klasama mapiranja.

        public static int DajInt(DataRow red, string nazivKolone)
        {
            object vrednost = DajVrednost(red, nazivKolone);

            if (vrednost == DBNull.Value)
            {
                return 0;
            }
            else
            {
                return Convert.ToInt32(vrednost);
            }
        }

        public static string DajString(DataRow red, string nazivKolone)
        {
            object vrednost = DajVrednost(red, nazivKolone);

            if (vrednost == DBNull.Value)
            {
                return string.Empty;
            }
            else
            {
                return vrednost.ToString();
            }
        }

        public static DateTime DajDatumVreme(DataRow red, string nazivKolone)
        {
            object vrednost = DajVrednost(red, nazivKolone);

            if (vrednost == DBNull.Value)
            {
                return DateTime.MinValue;
            }
            else
            {
                return Convert.ToDateTime(vrednost);
            }
        }

        public static DateTime DajDateTime(DataRow red, string nazivKolone)
        {
            return DajDatumVreme(red, nazivKolone);
        }

        public static bool DajBool(DataRow red, string nazivKolone)
        {
            object vrednost = DajVrednost(red, nazivKolone);

            if (vrednost == DBNull.Value)
            {
                return false;
            }
            else
            {
                return Convert.ToBoolean(vrednost);
            }
        }

        public static bool PostojiKolona(DataRow red, string nazivKolone)
        {
            if (red == null || red.Table == null)
            {
                return false;
            }
            else
            {
                return red.Table.Columns.Contains(nazivKolone);
            }
        }

        public static DataRow DajPrviRedIliNull(DataTable tabela)
        {
            if (tabela == null || tabela.Rows.Count == 0)
            {
                return null;
            }
            else
            {
                return tabela.Rows[0];
            }
        }

        private static object DajVrednost(DataRow red, string nazivKolone)
        {
            if (red == null)
            {
                throw new ArgumentNullException(nameof(red));
            }

            if (string.IsNullOrWhiteSpace(nazivKolone))
            {
                throw new ArgumentException("Naziv kolone je obavezan.", nameof(nazivKolone));
            }

            if (PostojiKolona(red, nazivKolone) == false)
            {
                return DBNull.Value;
            }
            else
            {
                return red[nazivKolone];
            }
        }
    }
}
