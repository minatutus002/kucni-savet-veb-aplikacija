using System.Collections.Generic;
using System.Data;
using KlasePodataka;
using PoslovnaLogika;

namespace PrezentacionaLogika
{
    public class FormaKorisniciKlasa
    {
        public List<SifarnikStavkaKlasa> DajUloge(string stringKonekcije)
        {
            return new KorisnikLogika(stringKonekcije).DajUlogeKorisnika();
        }

        public DataTable DajStanove(string stringKonekcije)
        {
            return new StanLogika(stringKonekcije).DajSveStanove();
        }

        public DataTable DajKorisnikeZaPrikaz(string stringKonekcije, string filter)
        {
            KorisnikLogika korisnikLogika = new KorisnikLogika(stringKonekcije);
            DataTable tabela = korisnikLogika.DajSveKorisnikeSaStanovima();

            if (string.IsNullOrWhiteSpace(filter) == false)
            {
                string bezbedanFilter = filter.Replace("'", "''");
                DataView pogled = tabela.DefaultView;
                pogled.RowFilter = "Ime LIKE '%" + bezbedanFilter + "%' " +
                                   "OR Prezime LIKE '%" + bezbedanFilter + "%' " +
                                   "OR KorisnickoIme LIKE '%" + bezbedanFilter + "%' " +
                                   "OR Convert(BrojStana, 'System.String') LIKE '%" + bezbedanFilter + "%'";
                return pogled.ToTable();
            }
            else
            {
                return tabela;
            }
        }

        public KorisnikKlasa DajKorisnika(string stringKonekcije, int idKorisnik)
        {
            return new KorisnikLogika(stringKonekcije).DajKorisnikaPoIdKaoObjekat(idKorisnik);
        }
    }
}
