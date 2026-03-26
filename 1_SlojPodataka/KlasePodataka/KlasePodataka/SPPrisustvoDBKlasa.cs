using System;
using System.Data;
using System.Data.SqlClient;
using DBUtils;

namespace KlasePodataka
{
    public class SPPrisustvoDBKlasa : IPrisustvoRepozitorijum
    {
        // CRC: Pristup podacima za prisustva; Saradjuje sa: KonekcijaKlasa.
        private readonly string stringKonekcije;

        public SPPrisustvoDBKlasa(string stringKonekcije)
        {
            this.stringKonekcije = stringKonekcije;
        }

        public DataTable DajPrisustvaZaSastanak(int idSastanak)
        {
            DataTable tabela = new DataTable();
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand(
                        "SELECT p.IDPrisustvo, p.DatumEvidencije, p.Prisutan, p.IDSastanak, p.IDKorisnik, k.Ime, k.Prezime, s.BrojStana " +
                        "FROM Prisustvo p INNER JOIN Korisnik k ON k.IDKorisnik = p.IDKorisnik " +
                        "LEFT JOIN Stan s ON s.IDStan = k.IDStan WHERE p.IDSastanak = @IDSastanak " +
                        "ORDER BY s.BrojStana, k.Prezime, k.Ime",
                        konekcijaObjekat.DajKonekciju());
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

            return tabela;
        }

        public bool SacuvajPrisustvo(PrisustvoKlasa prisustvo)
        {
            bool uspeh = false;
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand(
                        "IF EXISTS (SELECT 1 FROM Prisustvo WHERE IDSastanak = @IDSastanak AND IDKorisnik = @IDKorisnik) " +
                        "BEGIN UPDATE Prisustvo SET Prisutan = @Prisutan, DatumEvidencije = @DatumEvidencije WHERE IDSastanak = @IDSastanak AND IDKorisnik = @IDKorisnik END " +
                        "ELSE BEGIN INSERT INTO Prisustvo (DatumEvidencije, Prisutan, IDSastanak, IDKorisnik) VALUES (@DatumEvidencije, @Prisutan, @IDSastanak, @IDKorisnik) END",
                        konekcijaObjekat.DajKonekciju());
                    komanda.Parameters.AddWithValue("@DatumEvidencije", prisustvo.DatumEvidencije);
                    komanda.Parameters.AddWithValue("@Prisutan", prisustvo.Prisutan);
                    komanda.Parameters.AddWithValue("@IDSastanak", prisustvo.IDSastanak);
                    komanda.Parameters.AddWithValue("@IDKorisnik", prisustvo.IDKorisnik);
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

            return uspeh;
        }

        public bool ObrisiPrisustvo(int idPrisustvo)
        {
            bool uspeh = false;
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("DELETE FROM Prisustvo WHERE IDPrisustvo = @IDPrisustvo", konekcijaObjekat.DajKonekciju());
                    komanda.Parameters.AddWithValue("@IDPrisustvo", idPrisustvo);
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

            return uspeh;
        }

        public int DajBrojPrisutnihZaSastanak(int idSastanak)
        {
            int brojPrisutnih = 0;
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("SELECT COUNT(*) FROM Prisustvo WHERE IDSastanak = @IDSastanak AND Prisutan = 1", konekcijaObjekat.DajKonekciju());
                    komanda.Parameters.AddWithValue("@IDSastanak", idSastanak);
                    object rezultat = komanda.ExecuteScalar();

                    if (rezultat != null && rezultat != DBNull.Value)
                    {
                        brojPrisutnih = Convert.ToInt32(rezultat);
                    }
                }
                catch (System.Exception ex)
                {
                    System.Diagnostics.Trace.WriteLine(ex.ToString());
                    brojPrisutnih = 0;
                }
                finally
                {
                    konekcijaObjekat.ZatvoriKonekciju();
                }
            }

            return brojPrisutnih;
        }

        public int DajUkupanBrojEvidentiranihPrisustava()
        {
            int brojPrisustava = 0;
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand("SELECT COUNT(*) FROM Prisustvo", konekcijaObjekat.DajKonekciju());
                    object rezultat = komanda.ExecuteScalar();

                    if (rezultat != null && rezultat != DBNull.Value)
                    {
                        brojPrisustava = Convert.ToInt32(rezultat);
                    }
                }
                catch (System.Exception ex)
                {
                    System.Diagnostics.Trace.WriteLine(ex.ToString());
                    brojPrisustava = 0;
                }
                finally
                {
                    konekcijaObjekat.ZatvoriKonekciju();
                }
            }

            return brojPrisustava;
        }
    }
}
