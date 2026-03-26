using System.Data;
using System.Data.SqlClient;
using DBUtils;

namespace KlasePodataka
{
    public class SPOdlukaDBKlasa : IOdlukaRepozitorijum
    {
        // CRC: Pristup podacima za odluke; Saradjuje sa: KonekcijaKlasa.
        private readonly string stringKonekcije;

        public SPOdlukaDBKlasa(string stringKonekcije)
        {
            // Namena: Inicijalizacija klase sa stringom konekcije.
            this.stringKonekcije = stringKonekcije;
        }

        public DataTable DajSveOdluke()
        {
            // Namena: Vraća sve odluke.
            DataTable tabela = new DataTable();
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("DajSveOdluke", konekcijaObjekat.DajKonekciju());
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

        public DataTable DajOdlukeSaTackamaISastancimaZaTacku(int idTacka)
        {
            // Namena: Vraća odluke preko pogleda sa tačkom dnevnog reda i sastankom.
            DataTable tabela = new DataTable();
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand(
                        "SELECT * FROM dbo.vw_OdlukeSaTackamaISastancima WHERE IDTacka = @IDTacka ORDER BY DatumDonosenja DESC",
                        konekcijaObjekat.DajKonekciju());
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

        public DataTable DajOdlukuPoId(int idOdluka)
        {
            // Namena: Vraća odluku po ID-u.
            DataTable tabela = new DataTable();
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("DajOdlukuPoId", konekcijaObjekat.DajKonekciju());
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

        public bool DodajNovuOdluku(OdlukaKlasa odluka)
        {
            // Namena: Dodaje novu odluku.
            bool uspeh = false;
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("DodajNovuOdluku", konekcijaObjekat.DajKonekciju());
                    komanda.CommandType = CommandType.StoredProcedure;

                    komanda.Parameters.AddWithValue("@TekstOdluke", odluka.TekstOdluke);
                    komanda.Parameters.AddWithValue("@DatumDonosenja", odluka.DatumDonosenja);
                    komanda.Parameters.AddWithValue("@IDTacka", odluka.IDTacka);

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

        public bool IzmeniOdluku(OdlukaKlasa odluka)
        {
            // Namena: Izmena odluke.
            bool uspeh = false;
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("IzmeniOdluku", konekcijaObjekat.DajKonekciju());
                    komanda.CommandType = CommandType.StoredProcedure;

                    komanda.Parameters.AddWithValue("@IDOdluka", odluka.IDOdluka);
                    komanda.Parameters.AddWithValue("@TekstOdluke", odluka.TekstOdluke);
                    komanda.Parameters.AddWithValue("@DatumDonosenja", odluka.DatumDonosenja);
                    komanda.Parameters.AddWithValue("@IDTacka", odluka.IDTacka);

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

        public bool ObrisiOdluku(int idOdluka)
        {
            // Namena: Brisanje odluke.
            bool uspeh = false;
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("ObrisiOdluku", konekcijaObjekat.DajKonekciju());
                    komanda.CommandType = CommandType.StoredProcedure;
                    komanda.Parameters.AddWithValue("@IDOdluka", idOdluka);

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

        public DataTable DajOdlukeZaTacku(int idTacka)
        {
            // Namena: Vraća odluke za datu tačku dnevnog reda.
            DataTable tabela = new DataTable();
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("DajOdlukeZaTacku", konekcijaObjekat.DajKonekciju());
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

        public DataTable DajSveOdlukeZaGlasanje()
        {
            // Namena: Vraća odluke koje su dostupne za glasanje.
            DataTable tabela = new DataTable();
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("DajSveOdlukeZaGlasanje", konekcijaObjekat.DajKonekciju());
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

        public DataTable DajDetaljeOdlukePoId(int idOdluka)
        {
            // Namena: Vraća proširene podatke o odluci preko pogleda.
            DataTable tabela = new DataTable();
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand(
                        "SELECT * FROM dbo.vw_OdlukeSaTackamaISastancima WHERE IDOdluka = @IDOdluka",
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
    }
}



