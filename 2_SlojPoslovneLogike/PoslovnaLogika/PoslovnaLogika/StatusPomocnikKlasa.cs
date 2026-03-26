using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using KlasePodataka;

namespace PoslovnaLogika
{
    public static class StatusPomocnikKlasa
    {
        // CRC: Pomoćne metode za statuse sastanaka i odluka; Saradjuje sa: DashboardLogika, Sastanci, Odluke, Glasanje.
        public static string DajStatusSastanka(DateTime datumVreme, bool otkazan)
        {
            DateTime sada = DateTime.Now;

            if (otkazan)
            {
                return "Otkazan";
            }
            else
            {
                if (datumVreme > sada)
                {
                    return "Zakazan";
                }
                else
                {
                    if (datumVreme.AddHours(2) > sada)
                    {
                        return "U toku";
                    }
                    else
                    {
                        return "Završen";
                    }
                }
            }
        }

        public static bool DaLiJeGlasanjeZakljucano(DateTime datumVreme, bool otkazan)
        {
            return otkazan || datumVreme.AddHours(2) <= DateTime.Now;
        }

        public static string DajStatusOdluke(bool glasanjeZakljucano, bool ispunjenMinimalniBroj, int brojZa, int brojProtiv)
        {
            if (glasanjeZakljucano == false)
            {
                return "U razmatranju";
            }
            else
            {
                if (ispunjenMinimalniBroj == false)
                {
                    return "Nema dovoljno glasova";
                }
                else
                {
                    if (brojZa > brojProtiv)
                    {
                        return "Usvojena";
                    }
                    else
                    {
                        if (brojProtiv > brojZa)
                        {
                            return "Odbijena";
                        }
                        else
                        {
                            return "Nerešena";
                        }
                    }
                }
            }
        }

        public static int DajCelobrojnuVrednost(DataRow red, string nazivKolone)
        {
            object vrednost = red[nazivKolone];

            if (vrednost == null || vrednost == DBNull.Value)
            {
                return 0;
            }
            else
            {
                return Convert.ToInt32(vrednost);
            }
        }
    }
}
