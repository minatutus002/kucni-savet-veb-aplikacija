using System;
using System.Data;
using System.Linq;
using KlasePodataka;
using PoslovnaLogika;

namespace PrezentacionaLogika
{
    public class FormaSastanciKlasa
    {
        public DateTime? DajDatum(string tekstDatuma)
        {
            if (string.IsNullOrWhiteSpace(tekstDatuma))
            {
                return null;
            }
            else
            {
                bool uspesno = DateTime.TryParse(tekstDatuma, out DateTime datum);
                return uspesno ? datum.Date : (DateTime?)null;
            }
        }

        public DataTable DajStanareZaPrisustvo(string stringKonekcije)
        {
            KorisnikLogika korisnikLogika = new KorisnikLogika(stringKonekcije);
            DataTable tabela = korisnikLogika.DajStanareSaStanovima();

            if (tabela.Columns.Contains("Prikaz") == false)
            {
                tabela.Columns.Add("Prikaz", typeof(string));
            }

            foreach (DataRow red in tabela.Rows)
            {
                string ime = red["Ime"].ToString();
                string prezime = red["Prezime"].ToString();
                string brojStana = red.Table.Columns.Contains("BrojStana") ? red["BrojStana"].ToString() : string.Empty;
                red["Prikaz"] = ime + " " + prezime + " (stan " + brojStana + ")";
            }

            return tabela;
        }

        public DataTable DajSastankeZaPrikaz(string stringKonekcije, string filter, DateTime? datumOd, DateTime? datumDo)
        {
            SastanakLogika sastanakLogika = new SastanakLogika(stringKonekcije);
            DataTable tabela = sastanakLogika.DajSveSastankeSaStatistikom();
            this.DodajStatusSastankaUTabelu(stringKonekcije, tabela);

            bool primenjenFilter = false;
            var query = tabela.Rows.Count > 0 ? tabela.AsEnumerable() : Enumerable.Empty<DataRow>();

            if (string.IsNullOrWhiteSpace(filter) == false)
            {
                string tekst = filter.Trim();
                query = query.Where(red =>
                    red["Tema"].ToString().IndexOf(tekst, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    red["Mesto"].ToString().IndexOf(tekst, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    red["Opis"].ToString().IndexOf(tekst, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    red["StatusSastanka"].ToString().IndexOf(tekst, StringComparison.OrdinalIgnoreCase) >= 0);
                primenjenFilter = true;
            }

            if (datumOd.HasValue)
            {
                query = query.Where(red => red.Field<DateTime>("DatumVreme") >= datumOd.Value);
                primenjenFilter = true;
            }

            if (datumDo.HasValue)
            {
                query = query.Where(red => red.Field<DateTime>("DatumVreme") <= datumDo.Value.AddDays(1).AddSeconds(-1));
                primenjenFilter = true;
            }

            if (primenjenFilter)
            {
                return query.Any() ? query.CopyToDataTable() : tabela.Clone();
            }
            else
            {
                return tabela;
            }
        }

        public DataTable DajPrisustvaZaPrikaz(string stringKonekcije, int idSastanak)
        {
            PrisustvoLogika prisustvoLogika = new PrisustvoLogika(stringKonekcije);
            DataTable tabela = prisustvoLogika.DajPrisustvaZaSastanak(idSastanak);

            if (tabela.Columns.Contains("KorisnikPrikaz") == false)
            {
                tabela.Columns.Add("KorisnikPrikaz", typeof(string));
            }

            if (tabela.Columns.Contains("PrisutanTekst") == false)
            {
                tabela.Columns.Add("PrisutanTekst", typeof(string));
            }

            foreach (DataRow red in tabela.Rows)
            {
                string ime = red.Table.Columns.Contains("Ime") ? red["Ime"].ToString() : string.Empty;
                string prezime = red.Table.Columns.Contains("Prezime") ? red["Prezime"].ToString() : string.Empty;
                string brojStana = red.Table.Columns.Contains("BrojStana") ? red["BrojStana"].ToString() : string.Empty;
                bool prisutan = red.Table.Columns.Contains("Prisutan") && red["Prisutan"] != DBNull.Value && Convert.ToBoolean(red["Prisutan"]);
                red["KorisnikPrikaz"] = ime + " " + prezime + " (stan " + brojStana + ")";
                red["PrisutanTekst"] = prisutan ? "Prisutan" : "Odsutan";
            }

            return tabela;
        }

        public string DajPrikazSelektovanogSastanka(SastanakKlasa sastanak)
        {
            if (sastanak == null)
            {
                return string.Empty;
            }
            else
            {
                return "Selektovan sastanak: " + sastanak.Tema + " (" + sastanak.DatumVreme.ToString("dd.MM.yyyy. HH:mm") + ")";
            }
        }

        private void DodajStatusSastankaUTabelu(string stringKonekcije, DataTable tabela)
        {
            if (tabela.Columns.Contains("StatusSastanka") == false)
            {
                tabela.Columns.Add("StatusSastanka", typeof(string));
            }

            SastanakLogika sastanakLogika = new SastanakLogika(stringKonekcije);

            foreach (DataRow red in tabela.Rows)
            {
                int idSastanak = Convert.ToInt32(red["IDSastanak"]);
                red["StatusSastanka"] = sastanakLogika.DajStatusSastanka(idSastanak);
            }
        }
    }
}
