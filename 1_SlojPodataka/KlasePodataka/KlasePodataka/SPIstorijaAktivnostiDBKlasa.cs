using System;
using System.Data;
using System.Data.SqlClient;
using DBUtils;

namespace KlasePodataka
{
    public class SPIstorijaAktivnostiDBKlasa : IIstorijaAktivnostiRepozitorijum
    {
        // CRC: Pristup podacima za istoriju aktivnosti; Saradjuje sa: KonekcijaKlasa.
        private readonly string stringKonekcije;

        public SPIstorijaAktivnostiDBKlasa(string stringKonekcije)
        {
            this.stringKonekcije = stringKonekcije;
        }

        public bool DodajAktivnost(AktivnostKlasa aktivnost)
        {
            bool uspeh = false;
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand(
                        "INSERT INTO IstorijaAktivnosti (Entitet, EntitetId, Akcija, Opis, DatumVreme, KorisnikPrikaz) VALUES (@Entitet, @EntitetId, @Akcija, @Opis, @DatumVreme, @KorisnikPrikaz)",
                        konekcijaObjekat.DajKonekciju());
                    komanda.Parameters.AddWithValue("@Entitet", aktivnost.Entitet);
                    komanda.Parameters.AddWithValue("@EntitetId", aktivnost.EntitetId);
                    komanda.Parameters.AddWithValue("@Akcija", aktivnost.Akcija);
                    komanda.Parameters.AddWithValue("@Opis", aktivnost.Opis);
                    komanda.Parameters.AddWithValue("@DatumVreme", aktivnost.DatumVreme);
                    komanda.Parameters.AddWithValue("@KorisnikPrikaz", aktivnost.KorisnikPrikaz);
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

        public DataTable DajPoslednjeAktivnosti(int maxBroj)
        {
            DataTable tabela = new DataTable();
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand(
                        "SELECT TOP (@MaxBroj) IDAktivnost, Entitet, EntitetId, Akcija, Opis, DatumVreme, KorisnikPrikaz FROM IstorijaAktivnosti ORDER BY DatumVreme DESC, IDAktivnost DESC",
                        konekcijaObjekat.DajKonekciju());
                    komanda.Parameters.AddWithValue("@MaxBroj", maxBroj);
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

        public bool DaLiJeSastanakOtkazan(int idSastanak)
        {
            bool otkazan = false;
            KonekcijaKlasa konekcijaObjekat = new KonekcijaKlasa(this.stringKonekcije);

            if (konekcijaObjekat.OtvoriKonekciju())
            {
                try
                {
                    SqlCommand komanda = new SqlCommand(
                        "SELECT TOP 1 1 FROM IstorijaAktivnosti WHERE Entitet = @Entitet AND EntitetId = @EntitetId AND Akcija = @Akcija ORDER BY DatumVreme DESC",
                        konekcijaObjekat.DajKonekciju());
                    komanda.Parameters.AddWithValue("@Entitet", "Sastanak");
                    komanda.Parameters.AddWithValue("@EntitetId", idSastanak);
                    komanda.Parameters.AddWithValue("@Akcija", "Otkazan");
                    object rezultat = komanda.ExecuteScalar();
                    otkazan = rezultat != null;
                }
                catch (System.Exception ex)
                {
                    System.Diagnostics.Trace.WriteLine(ex.ToString());
                    otkazan = false;
                }
                finally
                {
                    konekcijaObjekat.ZatvoriKonekciju();
                }
            }

            return otkazan;
        }
    }
}
