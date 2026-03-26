using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DBUtils
{
    public class TabelaKlasa
    {
        // CRC: Pomocna klasa za rad sa tabelama; Saradjuje sa: KonekcijaKlasa, SqlDataAdapter.
        private string nazivTabele;
        private KonekcijaKlasa konekcijaObjekat;
        private SqlDataAdapter adapterObjekat;
        private DataSet dataSetObjekat;

        public TabelaKlasa(KonekcijaKlasa novaKonekcija, string noviNazivTabele)
        {
            // Namena: Inicijalizacija objekta tabele.
            this.konekcijaObjekat = novaKonekcija;
            this.nazivTabele = noviNazivTabele;
            this.adapterObjekat = null;
            this.dataSetObjekat = null;
        }

        private void KreirajAdapter(string selectUpit, string insertUpit, string deleteUpit, string updateUpit)
        {
            // Namena: Kreiranje adaptera sa potrebnim komandama.
            SqlCommand selektKomanda = new SqlCommand();
            selektKomanda.CommandText = selectUpit;
            selektKomanda.Connection = this.konekcijaObjekat.DajKonekciju();

            SqlCommand insertKomanda = new SqlCommand();
            insertKomanda.CommandText = insertUpit;
            insertKomanda.Connection = this.konekcijaObjekat.DajKonekciju();

            SqlCommand deleteKomanda = new SqlCommand();
            deleteKomanda.CommandText = deleteUpit;
            deleteKomanda.Connection = this.konekcijaObjekat.DajKonekciju();

            SqlCommand updateKomanda = new SqlCommand();
            updateKomanda.CommandText = updateUpit;
            updateKomanda.Connection = this.konekcijaObjekat.DajKonekciju();

            this.adapterObjekat = new SqlDataAdapter();
            this.adapterObjekat.SelectCommand = selektKomanda;
            this.adapterObjekat.InsertCommand = insertKomanda;
            this.adapterObjekat.UpdateCommand = updateKomanda;
            this.adapterObjekat.DeleteCommand = deleteKomanda;
        }

        private void KreirajDataset()
        {
            // Namena: Kreiranje dataset-a i punjenje podacima.
            this.dataSetObjekat = new DataSet();
            this.adapterObjekat.Fill(this.dataSetObjekat, this.nazivTabele);
        }

        public DataSet DajPodatke(string selectUpit)
        {
            // Namena: Vraća dataset na osnovu select upita.
            this.KreirajAdapter(selectUpit, string.Empty, string.Empty, string.Empty);
            this.KreirajDataset();
            return this.dataSetObjekat;
        }

        public int DajBrojSlogova()
        {
            // Namena: Vraća broj slogova u datasetu.
            return this.dataSetObjekat.Tables[0].Rows.Count;
        }

        public bool IzvrsiAzuriranje(string upit)
        {
            // Namena: Izvrsavanje jednog upita u transakciji.
            bool uspeh = false;
            SqlTransaction pomocnaTransakcija = null;

            try
            {
                SqlConnection pomocnaKonekcija = this.konekcijaObjekat.DajKonekciju();
                SqlCommand pomocnaKomanda = pomocnaKonekcija.CreateCommand();

                pomocnaTransakcija = pomocnaKonekcija.BeginTransaction();
                pomocnaKomanda.Transaction = pomocnaTransakcija;
                pomocnaKomanda.CommandText = upit;
                pomocnaKomanda.ExecuteNonQuery();

                pomocnaTransakcija.Commit();
                uspeh = true;
            }
            catch
            {
                if (pomocnaTransakcija != null)
                {
                    pomocnaTransakcija.Rollback();
                }
                else
                {
                    pomocnaTransakcija = null;
                }

                uspeh = false;
            }

            return uspeh;
        }

        public bool IzvrsiAzuriranje(List<string> listaUpita)
        {
            // Namena: Izvrsavanje vise upita u transakciji.
            bool uspeh = false;
            SqlTransaction pomocnaTransakcija = null;

            try
            {
                SqlConnection pomocnaKonekcija = this.konekcijaObjekat.DajKonekciju();
                SqlCommand pomocnaKomanda = pomocnaKonekcija.CreateCommand();

                pomocnaTransakcija = pomocnaKonekcija.BeginTransaction();
                pomocnaKomanda.Transaction = pomocnaTransakcija;

                for (int i = 0; i < listaUpita.Count; i++)
                {
                    pomocnaKomanda.CommandText = listaUpita[i];
                    pomocnaKomanda.ExecuteNonQuery();
                }

                pomocnaTransakcija.Commit();
                uspeh = true;
            }
            catch
            {
                if (pomocnaTransakcija != null)
                {
                    pomocnaTransakcija.Rollback();
                }
                else
                {
                    pomocnaTransakcija = null;
                }

                uspeh = false;
            }

            return uspeh;
        }
    }
}


