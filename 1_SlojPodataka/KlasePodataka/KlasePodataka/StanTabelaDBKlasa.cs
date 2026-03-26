using System;
using System.Data;
using DBUtils;

namespace KlasePodataka
{
    public class StanTabelaDBKlasa : TabelaKlasa
    {
        private readonly KonekcijaKlasa konekcija;

        public StanTabelaDBKlasa(string stringKonekcije)
            : this(new KonekcijaKlasa(stringKonekcije))
        {
            // Delegira inicijalizaciju na konstruktor koji prima objekat konekcije.
        }

        public StanTabelaDBKlasa(KonekcijaKlasa konekcija)
            : base(konekcija, "Stan")
        {
            this.konekcija = konekcija;
        }

        public DataTable DajSveStanove()
        {
            // Namena: Vraća sve stanove preko bazne klase TabelaKlasa.
            DataTable tabela = new DataTable("Stan");

            if (this.konekcija.OtvoriKonekciju() == false)
            {
                return tabela;
            }

            try
            {
                DataSet podaci = this.DajPodatke("SELECT IDStan, BrojStana, Sprat, IDZgrada FROM Stan");

                if (podaci.Tables.Count > 0)
                {
                    return podaci.Tables[0].Copy();
                }

                return tabela;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine(ex.ToString());
                return tabela;
            }
            finally
            {
                this.konekcija.ZatvoriKonekciju();
            }
        }
    }
}
