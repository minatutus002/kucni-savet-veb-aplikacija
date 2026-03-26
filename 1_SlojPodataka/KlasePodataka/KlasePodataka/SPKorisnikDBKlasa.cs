using System.Data;
using System.Data.SqlClient;
using DBUtils;

namespace KlasePodataka
{
    public class SPKorisnikDBKlasa : IKorisnikRepozitorijum
    {
        // CRC: Pristup podacima za korisnike; Saradjuje sa: KonekcijaKlasa.
        private readonly string stringKonekcije;

        public SPKorisnikDBKlasa(string stringKonekcije)
        {
            // Namena: Inicijalizacija klase sa stringom konekcije.
            this.stringKonekcije = stringKonekcije;
        }

        public DataTable DajSveKorisnike()
        {
            // Namena: Vraća sve korisnike.
            DataTable tabela = new DataTable();
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("DajSveKorisnike", konekcijaObjekat.DajKonekciju());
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

        public DataTable DajSveKorisnikeSaStanovima()
        {
            // Namena: Vraća korisnike preko pogleda sa podacima o stanu i zgradi.
            DataTable tabela = new DataTable();
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("SELECT * FROM dbo.vw_KorisniciSaStanovima", konekcijaObjekat.DajKonekciju());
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

        public DataTable DajKorisnikaPoId(int idKorisnik)
        {
            // Namena: Vraća korisnika po ID-u.
            DataTable tabela = new DataTable();
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("DajKorisnikaPoId", konekcijaObjekat.DajKonekciju());
                    komanda.CommandType = CommandType.StoredProcedure;
                    komanda.Parameters.AddWithValue("@IDKorisnik", idKorisnik);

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

        public DataTable DajKorisnikaPoKorisnickomImenuISifri(string korisnickoIme, string sifra)
        {
            // Namena: Vraća korisnika po korisničkom imenu i šifri.
            DataTable tabela = new DataTable();
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("DajKorisnikaPoKorisnickomImenuISifri", konekcijaObjekat.DajKonekciju());
                    komanda.CommandType = CommandType.StoredProcedure;
                    komanda.Parameters.AddWithValue("@KorisnickoIme", korisnickoIme);
                    komanda.Parameters.AddWithValue("@Sifra", sifra);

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

        public bool DodajNovogKorisnika(KorisnikKlasa korisnik)
        {
            // Namena: Dodaje novog korisnika.
            bool uspeh = false;
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("DodajNovogKorisnika", konekcijaObjekat.DajKonekciju());
                    komanda.CommandType = CommandType.StoredProcedure;

                    komanda.Parameters.AddWithValue("@Ime", korisnik.Ime);
                    komanda.Parameters.AddWithValue("@Prezime", korisnik.Prezime);
                    komanda.Parameters.AddWithValue("@KorisnickoIme", korisnik.KorisnickoIme);
                    komanda.Parameters.AddWithValue("@Sifra", korisnik.Sifra);
                    komanda.Parameters.AddWithValue("@Telefon", korisnik.Telefon);
                    komanda.Parameters.AddWithValue("@Email", korisnik.Email);
                    komanda.Parameters.AddWithValue("@Uloga", korisnik.Uloga);
                    komanda.Parameters.AddWithValue("@IDStan", korisnik.IDStan);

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

        public bool IzmeniKorisnika(KorisnikKlasa korisnik)
        {
            // Namena: Izmena korisnika.
            bool uspeh = false;
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("IzmeniKorisnika", konekcijaObjekat.DajKonekciju());
                    komanda.CommandType = CommandType.StoredProcedure;

                    komanda.Parameters.AddWithValue("@IDKorisnik", korisnik.IDKorisnik);
                    komanda.Parameters.AddWithValue("@Ime", korisnik.Ime);
                    komanda.Parameters.AddWithValue("@Prezime", korisnik.Prezime);
                    komanda.Parameters.AddWithValue("@KorisnickoIme", korisnik.KorisnickoIme);
                    komanda.Parameters.AddWithValue("@Sifra", korisnik.Sifra);
                    komanda.Parameters.AddWithValue("@Telefon", korisnik.Telefon);
                    komanda.Parameters.AddWithValue("@Email", korisnik.Email);
                    komanda.Parameters.AddWithValue("@Uloga", korisnik.Uloga);
                    komanda.Parameters.AddWithValue("@IDStan", korisnik.IDStan);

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

        public bool ObrisiKorisnika(int idKorisnik)
        {
            // Namena: Brisanje korisnika.
            bool uspeh = false;
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("ObrisiKorisnika", konekcijaObjekat.DajKonekciju());
                    komanda.CommandType = CommandType.StoredProcedure;
                    komanda.Parameters.AddWithValue("@IDKorisnik", idKorisnik);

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

        public bool KorisnickoImePostoji(string korisnickoIme, int idKorisnik)
        {
            // Namena: Provera postojanja korisnickog imena.
            bool postoji;
            object rezultat;

            postoji = false;
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("DaLiKorisnickoImePostoji", konekcijaObjekat.DajKonekciju());
                    komanda.CommandType = CommandType.StoredProcedure;
                    komanda.Parameters.AddWithValue("@KorisnickoIme", korisnickoIme);
                    komanda.Parameters.AddWithValue("@IDKorisnik", idKorisnik);

                    rezultat = komanda.ExecuteScalar();

                    if (rezultat != null && (int)rezultat > 0)
                    {
                        postoji = true;
                    }
                    else
                    {
                        postoji = false;
                    }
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

        public int DajBrojKorisnikaPoUlozi(string uloga)
        {
            // Namena: Efikasno vraća broj korisnika za zadatu ulogu.
            int brojKorisnika = 0;
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand(
                        "SELECT COUNT(*) FROM Korisnik WHERE Uloga = @Uloga",
                        konekcijaObjekat.DajKonekciju());
                    komanda.Parameters.AddWithValue("@Uloga", uloga);

                    object rezultat = komanda.ExecuteScalar();

                    if (rezultat != null && rezultat != System.DBNull.Value)
                    {
                        brojKorisnika = (int)rezultat;
                    }
                }
                 catch (System.Exception ex)
                 {
                     System.Diagnostics.Trace.WriteLine(ex.ToString());
                    brojKorisnika = 0;
                }
                finally
                {
                    konekcijaObjekat.ZatvoriKonekciju();
                }
            }
            else
            {
                brojKorisnika = 0;
            }

            return brojKorisnika;
        }
    }
}



