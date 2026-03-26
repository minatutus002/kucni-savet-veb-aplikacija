using System.Data;
using System.Data.SqlClient;
using DBUtils;

namespace KlasePodataka
{
    public class SPTackaDnevnogRedaDBKlasa
    {
        // CRC: Pristup podacima za tacke dnevnog reda; Saradjuje sa: KonekcijaKlasa.
        private readonly string stringKonekcije;

        public SPTackaDnevnogRedaDBKlasa(string stringKonekcije)
        {
            // Namena: Inicijalizacija klase sa stringom konekcije.
            this.stringKonekcije = stringKonekcije;
        }

        public DataTable DajSveTackeDnevnogReda()
        {
            // Namena: Vraća sve tačke dnevnog reda.
            DataTable tabela = new DataTable();
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("DajSveTackeDnevnogReda", konekcijaObjekat.DajKonekciju());
                    komanda.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter adapter = new SqlDataAdapter(komanda);
                    adapter.Fill(tabela);
                }
                 catch (System.Exception ex)
                 {
                     System.Diagnostics.Trace.WriteLine(ex.ToString());
                    tabela = new DataTable();
                }
                finally
                {
                    konekcijaObjekat.ZatvoriKonekciju();
                }
            }
            else
            {
                tabela = new DataTable();
            }

            return tabela;
        }

        public DataTable DajTackuDnevnogRedaPoId(int idTacka)
        {
            // Namena: Vraća tačku dnevnog reda po ID-u.
            DataTable tabela = new DataTable();
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("DajTackuDnevnogRedaPoId", konekcijaObjekat.DajKonekciju());
                    komanda.CommandType = CommandType.StoredProcedure;
                    komanda.Parameters.AddWithValue("@IDTacka", idTacka);

                    SqlDataAdapter adapter = new SqlDataAdapter(komanda);
                    adapter.Fill(tabela);
                }
                 catch (System.Exception ex)
                 {
                     System.Diagnostics.Trace.WriteLine(ex.ToString());
                    tabela = new DataTable();
                }
                finally
                {
                    konekcijaObjekat.ZatvoriKonekciju();
                }
            }
            else
            {
                tabela = new DataTable();
            }

            return tabela;
        }

        public bool DodajNovuTackuDnevnogReda(TackaDnevnogRedaKlasa tacka)
        {
            // Namena: Dodaje novu tačku dnevnog reda.
            bool uspeh = false;
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("DodajNovuTackuDnevnogReda", konekcijaObjekat.DajKonekciju());
                    komanda.CommandType = CommandType.StoredProcedure;

                    komanda.Parameters.AddWithValue("@Naziv", tacka.Naziv);
                    komanda.Parameters.AddWithValue("@Opis", tacka.Opis);
                    komanda.Parameters.AddWithValue("@RedniBroj", tacka.RedniBroj);
                    komanda.Parameters.AddWithValue("@IDSastanak", tacka.IDSastanak);

                    komanda.ExecuteNonQuery();
                    uspeh = true;
                }
                 catch (System.Exception ex)
                 {
                     System.Diagnostics.Trace.WriteLine(ex.ToString());
                    uspeh = false;
                }
                finally
                {
                    konekcijaObjekat.ZatvoriKonekciju();
                }
            }
            else
            {
                uspeh = false;
            }

            return uspeh;
        }

        public bool IzmeniTackuDnevnogReda(TackaDnevnogRedaKlasa tacka)
        {
            // Namena: Izmena tačke dnevnog reda.
            bool uspeh = false;
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("IzmeniTackuDnevnogReda", konekcijaObjekat.DajKonekciju());
                    komanda.CommandType = CommandType.StoredProcedure;

                    komanda.Parameters.AddWithValue("@IDTacka", tacka.IDTacka);
                    komanda.Parameters.AddWithValue("@Naziv", tacka.Naziv);
                    komanda.Parameters.AddWithValue("@Opis", tacka.Opis);
                    komanda.Parameters.AddWithValue("@RedniBroj", tacka.RedniBroj);
                    komanda.Parameters.AddWithValue("@IDSastanak", tacka.IDSastanak);

                    komanda.ExecuteNonQuery();
                    uspeh = true;
                }
                 catch (System.Exception ex)
                 {
                     System.Diagnostics.Trace.WriteLine(ex.ToString());
                    uspeh = false;
                }
                finally
                {
                    konekcijaObjekat.ZatvoriKonekciju();
                }
            }
            else
            {
                uspeh = false;
            }

            return uspeh;
        }

        public bool ObrisiTackuDnevnogReda(int idTacka)
        {
            // Namena: Brisanje tačke dnevnog reda.
            bool uspeh = false;
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("ObrisiTackuDnevnogReda", konekcijaObjekat.DajKonekciju());
                    komanda.CommandType = CommandType.StoredProcedure;
                    komanda.Parameters.AddWithValue("@IDTacka", idTacka);

                    komanda.ExecuteNonQuery();
                    uspeh = true;
                }
                 catch (System.Exception ex)
                 {
                     System.Diagnostics.Trace.WriteLine(ex.ToString());
                    uspeh = false;
                }
                finally
                {
                    konekcijaObjekat.ZatvoriKonekciju();
                }
            }
            else
            {
                uspeh = false;
            }

            return uspeh;
        }

        public DataTable DajTackeDnevnogRedaZaSastanak(int idSastanak)
        {
            // Namena: Vraća tačke dnevnog reda za sastanak.
            DataTable tabela = new DataTable();
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("DajTackeDnevnogRedaZaSastanak", konekcijaObjekat.DajKonekciju());
                    komanda.CommandType = CommandType.StoredProcedure;
                    komanda.Parameters.AddWithValue("@IDSastanak", idSastanak);

                    SqlDataAdapter adapter = new SqlDataAdapter(komanda);
                    adapter.Fill(tabela);
                }
                 catch (System.Exception ex)
                 {
                     System.Diagnostics.Trace.WriteLine(ex.ToString());
                    tabela = new DataTable();
                }
                finally
                {
                    konekcijaObjekat.ZatvoriKonekciju();
                }
            }
            else
            {
                tabela = new DataTable();
            }

            return tabela;
        }
    }
}



