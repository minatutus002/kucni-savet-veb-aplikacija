using System;
using System.Data;
using KlasePodataka;
using PoslovnaLogika;

namespace PrezentacionaLogika
{
    public class FormaOdlukeKlasa
    {
        public DataTable DajSveTacke(string stringKonekcije)
        {
            return new TackaDnevnogRedaLogika(stringKonekcije).DajSveTackeDnevnogReda();
        }

        public DataTable DajOdlukeZaPrikaz(string stringKonekcije, int idTacka)
        {
            OdlukaLogika odlukaLogika = new OdlukaLogika(stringKonekcije);
            DataTable tabela = odlukaLogika.DajOdlukeSaTackamaISastancimaZaTacku(idTacka);

            if (tabela.Columns.Contains("StatusOdluke") == false)
            {
                tabela.Columns.Add("StatusOdluke", typeof(string));
            }

            foreach (DataRow red in tabela.Rows)
            {
                int idOdluka = Convert.ToInt32(red["IDOdluka"]);
                red["StatusOdluke"] = odlukaLogika.DajStatusOdluke(idOdluka);
            }

            return tabela;
        }

        public OdlukaKlasa DajOdluku(string stringKonekcije, int idOdluka)
        {
            return new OdlukaLogika(stringKonekcije).DajOdlukuPoIdKaoObjekat(idOdluka);
        }
    }
}
