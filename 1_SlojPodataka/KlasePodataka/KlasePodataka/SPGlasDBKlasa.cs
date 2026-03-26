using System.Data;
using System.Data.SqlClient;
using DBUtils;

namespace KlasePodataka
{
    public class SPGlasDBKlasa : IGlasRepozitorijum
    {
        // CRC: Pristup podacima za glasove; Saradjuje sa: KonekcijaKlasa.
        private readonly string stringKonekcije;

        public SPGlasDBKlasa(string stringKonekcije)
        {
            // Namena: Inicijalizacija klase sa stringom konekcije.
            this.stringKonekcije = stringKonekcije;
        }

        public DataTable DajSveGlasove()
        {
            // Namena: Vraća sve glasove.
            DataTable tabela = new DataTable();
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("DajSveGlasove", konekcijaObjekat.DajKonekciju());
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

        public DataTable DajGlasoveZaOdluku(int idOdluka)
        {
            // Namena: Vraća glasove za odluku.
            DataTable tabela = new DataTable();
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("DajGlasoveZaOdluku", konekcijaObjekat.DajKonekciju());
                    komanda.CommandType = CommandType.StoredProcedure;
                    komanda.Parameters.AddWithValue("@IDOdluka", idOdluka);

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

        public DataTable DajRezimeGlasanjaPoOdluci(int idOdluka)
        {
            // Namena: Vraća rezime glasanja preko pogleda.
            DataTable tabela = new DataTable();
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand(
                        "SELECT * FROM dbo.vw_RezimeGlasanjaPoOdluci WHERE IDOdluka = @IDOdluka",
                        konekcijaObjekat.DajKonekciju());
                    komanda.Parameters.AddWithValue("@IDOdluka", idOdluka);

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

        public bool DaLiKorisnikImaGlasove(int idKorisnik)
        {
            // Namena: Efikasna provera da li korisnik ima bar jedan glas u bazi.
            bool postoji = false;
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand(
                        "SELECT TOP 1 1 FROM Glas WHERE IDKorisnik = @IDKorisnik",
                        konekcijaObjekat.DajKonekciju());
                    komanda.Parameters.AddWithValue("@IDKorisnik", idKorisnik);

                    object rezultat = komanda.ExecuteScalar();
                    postoji = rezultat != null;
                }
                 catch (System.Exception ex)
                 {
                     System.Diagnostics.Trace.WriteLine(ex.ToString());
                    postoji = false;
                }
                finally
                {
                    konekcijaObjekat.ZatvoriKonekciju();
                }
            }
            else
            {
                postoji = false;
            }

            return postoji;
        }

        public bool DodajNoviGlas(GlasKlasa glas)
        {
            // Namena: Dodaje novi glas.
            bool uspeh = false;
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("DodajNoviGlas", konekcijaObjekat.DajKonekciju());
                    komanda.CommandType = CommandType.StoredProcedure;

                    komanda.Parameters.AddWithValue("@TipGlasa", glas.TipGlasa);
                    komanda.Parameters.AddWithValue("@DatumGlasanja", glas.DatumGlasanja);
                    komanda.Parameters.AddWithValue("@IDOdluka", glas.IDOdluka);
                    komanda.Parameters.AddWithValue("@IDKorisnik", glas.IDKorisnik);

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

        public bool IzmeniGlas(GlasKlasa glas)
        {
            // Namena: Izmena glasa.
            bool uspeh = false;
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("IzmeniGlas", konekcijaObjekat.DajKonekciju());
                    komanda.CommandType = CommandType.StoredProcedure;

                    komanda.Parameters.AddWithValue("@IDGlas", glas.IDGlas);
                    komanda.Parameters.AddWithValue("@TipGlasa", glas.TipGlasa);
                    komanda.Parameters.AddWithValue("@DatumGlasanja", glas.DatumGlasanja);
                    komanda.Parameters.AddWithValue("@IDOdluka", glas.IDOdluka);
                    komanda.Parameters.AddWithValue("@IDKorisnik", glas.IDKorisnik);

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

        public bool ObrisiGlas(int idGlas)
        {
            // Namena: Brisanje glasa.
            bool uspeh = false;
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("ObrisiGlas", konekcijaObjekat.DajKonekciju());
                    komanda.CommandType = CommandType.StoredProcedure;
                    komanda.Parameters.AddWithValue("@IDGlas", idGlas);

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

        public bool KorisnikJeVecGlasaoZaOdluku(int idOdluka, int idKorisnik)
        {
            // Namena: Provera postojanja glasa preko postojeće stored procedure za odluku.
            DataTable tabela = this.DajGlasoveZaOdluku(idOdluka);

            foreach (DataRow red in tabela.Rows)
            {
                object vrednostIdKorisnik = red["IDKorisnik"];

                if (vrednostIdKorisnik != System.DBNull.Value)
                {
                    if (int.TryParse(vrednostIdKorisnik.ToString(), out int procitanIdKorisnik))
                    {
                        if (procitanIdKorisnik == idKorisnik)
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }
    }
}



