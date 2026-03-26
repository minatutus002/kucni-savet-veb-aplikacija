using System;
using System.Data;
using System.Data.SqlClient;
using DBUtils;

namespace KlasePodataka
{
    public class SPStanDBKlasa
    {
        // CRC: Pristup podacima za stanove; Saradjuje sa: KonekcijaKlasa.
        private readonly string stringKonekcije;
        public string PoslednjaGreska { get; private set; }

        public SPStanDBKlasa(string stringKonekcije)
        {
            // Namena: Inicijalizacija klase sa stringom konekcije.
            this.stringKonekcije = stringKonekcije;
            this.PoslednjaGreska = string.Empty;
        }

        public DataTable DajSveStanove()
        {
            // Namena: Vraća sve stanove.
            DataTable tabela = new DataTable();
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("DajSveStanove", konekcijaObjekat.DajKonekciju());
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

        public DataTable DajStanPoId(int idStan)
        {
            // Namena: Vraća stan po ID-u.
            DataTable tabela = new DataTable();
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("DajStanPoId", konekcijaObjekat.DajKonekciju());
                    komanda.CommandType = CommandType.StoredProcedure;
                    komanda.Parameters.AddWithValue("@IDStan", idStan);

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

        public bool DodajNoviStan(StanKlasa stan)
        {
            // Namena: Dodaje novi stan.
            bool uspeh = false;
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("DodajNoviStan", konekcijaObjekat.DajKonekciju());
                    komanda.CommandType = CommandType.StoredProcedure;

                    komanda.Parameters.AddWithValue("@BrojStana", stan.BrojStana);
                    komanda.Parameters.AddWithValue("@Sprat", stan.Sprat);
                    komanda.Parameters.AddWithValue("@IDZgrada", stan.IDZgrada);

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
                this.PoslednjaGreska = "Nije moguće otvoriti konekciju ka bazi.";
                uspeh = false;
            }

            return uspeh;
        }

        public bool IzmeniStan(StanKlasa stan)
        {
            // Namena: Izmena stana.
            this.PoslednjaGreska = string.Empty;
            bool uspeh = false;
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("IzmeniStan", konekcijaObjekat.DajKonekciju());
                    komanda.CommandType = CommandType.StoredProcedure;

                    komanda.Parameters.AddWithValue("@IDStan", stan.IDStan);
                    komanda.Parameters.AddWithValue("@BrojStana", stan.BrojStana);
                    komanda.Parameters.AddWithValue("@Sprat", stan.Sprat);
                    komanda.Parameters.AddWithValue("@IDZgrada", stan.IDZgrada);

                    komanda.ExecuteNonQuery();
                    uspeh = true;
                }
                catch (SqlException ex)
                {
                    this.PoslednjaGreska = ex.Message;
                    uspeh = false;
                }
                catch (Exception ex)
                {
                    this.PoslednjaGreska = ex.Message;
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

        public bool ObrisiStan(int idStan)
        {
            // Namena: Brisanje stana.
            bool uspeh = false;
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("ObrisiStan", konekcijaObjekat.DajKonekciju());
                    komanda.CommandType = CommandType.StoredProcedure;
                    komanda.Parameters.AddWithValue("@IDStan", idStan);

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
    }
}




