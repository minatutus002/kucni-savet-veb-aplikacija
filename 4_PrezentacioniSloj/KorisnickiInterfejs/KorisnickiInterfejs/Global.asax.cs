using System;
using System.Configuration;
using System.Globalization;
using System.Data.SqlClient;

namespace KorisnickiInterfejs
{
    public class Global : System.Web.HttpApplication
    {
        // CRC: Globalne postavke aplikacije; Saradjuje sa: ASP.NET pipeline.

        protected void Application_Start(object sender, EventArgs e)
        {
            // Namena: Inicijalizacija aplikacije.
            CultureInfo kultura = new CultureInfo("sr-Latn-RS");
            CultureInfo.DefaultThreadCurrentCulture = kultura;
            CultureInfo.DefaultThreadCurrentUICulture = kultura;
        }

        public static bool ProveriKonekcijuDoBaze()
        {
            string stringKonekcije = ConfigurationManager.ConnectionStrings["KucniSavetDB"].ConnectionString;

            using (SqlConnection konekcija = new SqlConnection(stringKonekcije))
            {
                try
                {
                    konekcija.Open();
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }
    }
}
