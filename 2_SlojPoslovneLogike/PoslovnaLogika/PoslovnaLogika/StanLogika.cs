using System.Collections.Generic;
using System.Data;
using KlaseMapiranja;
using KlasePodataka;

namespace PoslovnaLogika
{
    public class StanLogika
    {
        // CRC: Poslovna pravila za stanove; Saradjuje sa: SPStanDBKlasa, SPKorisnikDBKlasa, StanMapiranjeKlasa.
        private readonly SPStanDBKlasa stanDB;
        private readonly StanTabelaDBKlasa stanTabelaDB;
        private readonly string stringKonekcije;

        public string PoslednjaGreska => this.stanDB.PoslednjaGreska;

        public StanLogika(string stringKonekcije)
        {
            // Namena: Inicijalizacija poslovne logike stanova.
            this.stringKonekcije = stringKonekcije;
            this.stanDB = new SPStanDBKlasa(stringKonekcije);
            this.stanTabelaDB = new StanTabelaDBKlasa(stringKonekcije);
        }

        public DataTable DajSveStanove()
        {
            // Namena: Vraća sve stanove.
            return this.stanTabelaDB.DajSveStanove();
        }

        public List<StanKlasa> DajSveStanoveKaoListu()
        {
            // Namena: Vraća sve stanove kao listu objekata.
            StanListaKlasa listaStanova = new StanListaKlasa();

            foreach (StanKlasa stan in StanMapiranjeKlasa.MapirajTabelu(this.DajSveStanove()))
            {
                listaStanova.DodajElement(stan);
            }

            return listaStanova.ListaStanova;
        }

        public DataTable DajStanPoId(int idStan)
        {
            // Namena: Vraća stan po ID-u.
            if (idStan <= 0)
            {
                return new DataTable();
            }

            return this.stanDB.DajStanPoId(idStan);
        }

        public StanKlasa DajStanPoIdKaoObjekat(int idStan)
        {
            // Namena: Vraća stan po ID-u kao objekat.
            DataTable tabela = this.DajStanPoId(idStan);
            return StanMapiranjeKlasa.MapirajRed(MapiranjePomocnikKlasa.DajPrviRedIliNull(tabela));
        }

        public bool DodajNoviStan(StanKlasa stan)
        {
            // Namena: Dodaje novi stan uz validaciju.
            if (this.ValidirajStan(stan) == false)
            {
                return false;
            }

            return this.stanDB.DodajNoviStan(stan);
        }

        public bool IzmeniStan(StanKlasa stan)
        {
            // Namena: Izmena stana uz validaciju.
            if (this.ValidirajStan(stan) == false)
            {
                return false;
            }

            if (stan.IDStan <= 0)
            {
                return false;
            }

            return this.stanDB.IzmeniStan(stan);
        }

        public bool ObrisiStan(int idStan)
        {
            // Namena: Brisanje stana.
            if (idStan <= 0)
            {
                return false;
            }

            return this.stanDB.ObrisiStan(idStan);
        }

        private bool ValidirajStan(StanKlasa stan)
        {
            // Namena: Poslovna validacija stana.
            if (stan == null)
            {
                return false;
            }

            if (stan.BrojStana <= 0)
            {
                return false;
            }

            if (stan.Sprat < 0)
            {
                return false;
            }

            return stan.IDZgrada > 0;
        }

        public bool DodajNoviStan(int brojStana, int sprat, int idZgrada)
        {
            // Namena: Kreira stan iz parametara i dodaje ga.
            StanKlasa stan = new StanKlasa();
            stan.BrojStana = brojStana;
            stan.Sprat = sprat;
            stan.IDZgrada = idZgrada;

            return this.DodajNoviStan(stan);
        }

        public bool IzmeniStan(int idStan, int brojStana, int sprat, int idZgrada)
        {
            // Namena: Kreira stan iz parametara i menja ga.
            StanKlasa stan = new StanKlasa();
            stan.IDStan = idStan;
            stan.BrojStana = brojStana;
            stan.Sprat = sprat;
            stan.IDZgrada = idZgrada;

            return this.IzmeniStan(stan);
        }

        public bool StanImaKorisnike(int idStan)
        {
            // Namena: Provera da li stan ima povezane korisnike.
            if (idStan <= 0)
            {
                return false;
            }

            KorisnikLogika korisnikLogika = new KorisnikLogika(this.stringKonekcije);
            List<KorisnikKlasa> korisnici = korisnikLogika.DajSveKorisnikeKaoListu();

            foreach (KorisnikKlasa korisnik in korisnici)
            {
                if (korisnik.IDStan == idStan)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
