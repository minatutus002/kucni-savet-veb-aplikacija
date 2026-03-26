using System.Data;
using KlasePodataka;
using PoslovnaLogika;

namespace PrezentacionaLogika
{
    public class FormaTackeDnevnogRedaKlasa
    {
        public DataTable DajSastanke(string stringKonekcije)
        {
            return new SastanakLogika(stringKonekcije).DajSveSastanke();
        }

        public int DajSledeciRedniBroj(string stringKonekcije, int idSastanak)
        {
            return new TackaDnevnogRedaLogika(stringKonekcije).DajSledeciRedniBrojZaSastanak(idSastanak);
        }

        public DataTable DajTackeZaPrikaz(string stringKonekcije, int idSastanak)
        {
            DataTable tabela = new TackaDnevnogRedaLogika(stringKonekcije).DajTackeZaSastanak(idSastanak);
            DataView pogled = tabela.DefaultView;
            pogled.Sort = "RedniBroj ASC";
            return pogled.ToTable();
        }

        public TackaDnevnogRedaKlasa DajTacku(string stringKonekcije, int idTacka)
        {
            return new TackaDnevnogRedaLogika(stringKonekcije).DajTackuDnevnogRedaPoIdKaoObjekat(idTacka);
        }
    }
}
