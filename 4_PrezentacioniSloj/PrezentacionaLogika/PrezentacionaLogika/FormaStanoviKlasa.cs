using System.Data;
using KlasePodataka;
using PoslovnaLogika;

namespace PrezentacionaLogika
{
    public class FormaStanoviKlasa
    {
        public DataTable DajStanoveZaPrikaz(string stringKonekcije, string filter)
        {
            StanLogika stanLogika = new StanLogika(stringKonekcije);
            DataTable tabela = stanLogika.DajSveStanove();

            if (string.IsNullOrWhiteSpace(filter) == false)
            {
                string bezbedanFilter = filter.Replace("'", "''");
                DataView pogled = tabela.DefaultView;
                pogled.RowFilter = "Convert(BrojStana, 'System.String') LIKE '%" + bezbedanFilter + "%' OR Convert(Sprat, 'System.String') LIKE '%" + bezbedanFilter + "%'";
                return pogled.ToTable();
            }
            else
            {
                return tabela;
            }
        }

        public StanKlasa DajStan(string stringKonekcije, int idStan)
        {
            return new StanLogika(stringKonekcije).DajStanPoIdKaoObjekat(idStan);
        }
    }
}
