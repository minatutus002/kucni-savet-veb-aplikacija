using System.Data.SqlClient;

namespace DBUtils
{
    public class KonekcijaKlasa
    {
        // CRC: Upravljanje konekcijom ka bazi; Saradjuje sa: SqlConnection.
        private SqlConnection konekcija;
        private string putanjaBaze;
        private string nazivBaze;
        private string nazivDbmsInstance;
        private string stringKonekcije;

        public KonekcijaKlasa(string nazivDbmsInstance, string putanjaBaze, string nazivBaze)
        {
            // Namena: Konstruktor sa komponentama stringa konekcije.
            this.putanjaBaze = putanjaBaze;
            this.nazivBaze = nazivBaze;
            this.nazivDbmsInstance = nazivDbmsInstance;
            this.stringKonekcije = string.Empty;
            this.konekcija = null;
        }

        public KonekcijaKlasa(string noviStringKonekcije)
        {
            // Namena: Konstruktor sa kompletnim stringom konekcije.
            this.putanjaBaze = string.Empty;
            this.nazivBaze = string.Empty;
            this.nazivDbmsInstance = string.Empty;
            this.stringKonekcije = noviStringKonekcije;
            this.konekcija = null;
        }

        private string DajStringKonekcije()
        {
            // Namena: Formiranje stringa konekcije.
            string pomocniStringKonekcije;

            if (string.IsNullOrEmpty(this.stringKonekcije))
            {
                if (string.IsNullOrEmpty(this.putanjaBaze))
                {
                    pomocniStringKonekcije = "Data Source=" + this.nazivDbmsInstance +
                                             ";Initial Catalog=" + this.nazivBaze +
                                             ";Integrated Security=True";
                }
                else
                {
                    pomocniStringKonekcije = "Data Source=.\\" + this.nazivDbmsInstance +
                                             ";AttachDbFilename=" + this.putanjaBaze +
                                             "\\" + this.nazivBaze +
                                             ";Integrated Security=True;Connect Timeout=30;User Instance=True";
                }
            }
            else
            {
                pomocniStringKonekcije = this.stringKonekcije;
            }

            return pomocniStringKonekcije;
        }

        public bool OtvoriKonekciju()
        {
            // Namena: Otvaranje konekcije ka bazi.
            bool uspeh = false;
            this.konekcija = new SqlConnection();
            this.konekcija.ConnectionString = this.DajStringKonekcije();

            try
            {
                this.konekcija.Open();
                uspeh = true;
            }
            catch
            {
                uspeh = false;
            }

            return uspeh;
        }

        public SqlConnection DajKonekciju()
        {
            // Namena: Vraća instancu otvorene konekcije.
            return this.konekcija;
        }

        public void ZatvoriKonekciju()
        {
            // Namena: Zatvaranje i oslobađanje konekcije.
            if (this.konekcija != null)
            {
                this.konekcija.Close();
                this.konekcija.Dispose();
            }
            else
            {
                this.konekcija = null;
            }
        }
    }
}



