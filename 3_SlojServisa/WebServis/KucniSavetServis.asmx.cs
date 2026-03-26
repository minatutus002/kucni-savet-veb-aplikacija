using System.Configuration;
using System.Data;
using System.Web.Services;
using KlasePodataka;
using PoslovnaLogika;

namespace WebServis
{
    [WebService(
        Namespace = "http://kucnisavet.rs/webservis/",
        Description = "SOAP servis za evidenciju sastanaka, odluka, glasanja i pratecih podataka kucnog saveta.")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class KucniSavetServis : WebService
    {
        // CRC: SOAP servis za pristup podacima; Saradjuje sa: poslovnom logikom.

        private string DajStringKonekcije()
        {
            return ConfigurationManager.ConnectionStrings["KucniSavetDB"].ConnectionString;
        }

        private DataTable PripremiTabeluZaSoap(DataTable tabela, string nazivTabele)
        {
            if (tabela == null)
            {
                DataTable praznaTabela = new DataTable(nazivTabele);
                return praznaTabela;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(tabela.TableName))
                {
                    tabela.TableName = nazivTabele;
                }

                return tabela;
            }
        }

        [WebMethod(Description = "Vraca tabelarni prikaz svih sastanaka.")]
        public DataTable DajSveSastanke()
        {
            SastanakLogika sastanakLogika = new SastanakLogika(this.DajStringKonekcije());
            return this.PripremiTabeluZaSoap(sastanakLogika.DajSveSastanke(), "Sastanci");
        }

        [WebMethod(Description = "Vraca sve sastanke kao niz objekata.")]
        public SastanakKlasa[] DajSveSastankeKaoObjekte()
        {
            SastanakLogika sastanakLogika = new SastanakLogika(this.DajStringKonekcije());
            return sastanakLogika.DajSveSastankeKaoListu().ToArray();
        }

        [WebMethod(Description = "Vraca tacke dnevnog reda za izabrani sastanak.")]
        public DataTable DajTackeZaSastanak(int idSastanak)
        {
            TackaDnevnogRedaLogika tackaLogika = new TackaDnevnogRedaLogika(this.DajStringKonekcije());
            return this.PripremiTabeluZaSoap(tackaLogika.DajTackeZaSastanak(idSastanak), "TackeDnevnogReda");
        }

        [WebMethod(Description = "Vraca tacke dnevnog reda za izabrani sastanak kao niz objekata.")]
        public TackaDnevnogRedaKlasa[] DajTackeZaSastanakKaoObjekte(int idSastanak)
        {
            TackaDnevnogRedaLogika tackaLogika = new TackaDnevnogRedaLogika(this.DajStringKonekcije());
            return tackaLogika.DajTackeZaSastanakKaoListu(idSastanak).ToArray();
        }

        [WebMethod(Description = "Vraca odluke za izabranu tacku dnevnog reda.")]
        public DataTable DajOdlukeZaTacku(int idTacka)
        {
            OdlukaLogika odlukaLogika = new OdlukaLogika(this.DajStringKonekcije());
            return this.PripremiTabeluZaSoap(odlukaLogika.DajOdlukeZaTacku(idTacka), "Odluke");
        }

        [WebMethod(Description = "Vraca odluke za izabranu tacku dnevnog reda kao niz objekata.")]
        public OdlukaKlasa[] DajOdlukeZaTackuKaoObjekte(int idTacka)
        {
            OdlukaLogika odlukaLogika = new OdlukaLogika(this.DajStringKonekcije());
            return odlukaLogika.DajOdlukeZaTackuKaoListu(idTacka).ToArray();
        }

        [WebMethod(Description = "Vraca izvestaj za izabrani sastanak.")]
        public DataTable DajIzvestajSastanka(int idSastanak)
        {
            SastanakLogika sastanakLogika = new SastanakLogika(this.DajStringKonekcije());
            return this.PripremiTabeluZaSoap(sastanakLogika.DajIzvestajSastanka(idSastanak), "IzvestajSastanka");
        }

        [WebMethod(Description = "Vraca izvedeni status izabranog sastanka.")]
        public string DajStatusSastanka(int idSastanak)
        {
            SastanakLogika sastanakLogika = new SastanakLogika(this.DajStringKonekcije());
            return sastanakLogika.DajStatusSastanka(idSastanak);
        }

        [WebMethod(Description = "Vraca izvedeni status izabrane odluke.")]
        public string DajStatusOdluke(int idOdluka)
        {
            OdlukaLogika odlukaLogika = new OdlukaLogika(this.DajStringKonekcije());
            return odlukaLogika.DajStatusOdluke(idOdluka);
        }

        [WebMethod(Description = "Vraca evidenciju prisustva za izabrani sastanak.")]
        public DataTable DajPrisustvaZaSastanak(int idSastanak)
        {
            PrisustvoLogika prisustvoLogika = new PrisustvoLogika(this.DajStringKonekcije());
            return this.PripremiTabeluZaSoap(prisustvoLogika.DajPrisustvaZaSastanak(idSastanak), "Prisustva");
        }

        [WebMethod(Description = "Cuva ili azurira podatak o prisustvu korisnika na sastanku.")]
        public bool SacuvajPrisustvo(int idSastanak, int idKorisnik, bool prisutan)
        {
            PrisustvoLogika prisustvoLogika = new PrisustvoLogika(this.DajStringKonekcije());
            return prisustvoLogika.SacuvajPrisustvo(idSastanak, idKorisnik, prisutan);
        }

        [WebMethod(Description = "Vraca zbirnu statistiku za administratorski dashboard.")]
        public AdminStatistikaKlasa DajAdminStatistiku()
        {
            DashboardLogika dashboardLogika = new DashboardLogika(this.DajStringKonekcije());
            return dashboardLogika.DajAdminStatistiku();
        }

        [WebMethod(Description = "Vraca sistemska upozorenja za administratora.")]
        public ObavestenjeKlasa[] DajAdminObavestenja()
        {
            DashboardLogika dashboardLogika = new DashboardLogika(this.DajStringKonekcije());
            return dashboardLogika.DajAdminObavestenja().ToArray();
        }

        [WebMethod(Description = "Vraca obavestenja za izabranog stanara.")]
        public ObavestenjeKlasa[] DajObavestenjaZaStanara(int idKorisnik)
        {
            DashboardLogika dashboardLogika = new DashboardLogika(this.DajStringKonekcije());
            return dashboardLogika.DajObavestenjaZaStanara(idKorisnik).ToArray();
        }

        [WebMethod(Description = "Vraca poslednje evidentirane aktivnosti u sistemu.")]
        public DataTable DajPoslednjeAktivnosti(int maxBroj)
        {
            DashboardLogika dashboardLogika = new DashboardLogika(this.DajStringKonekcije());
            return this.PripremiTabeluZaSoap(dashboardLogika.DajPoslednjeAktivnosti(maxBroj), "PoslednjeAktivnosti");
        }
    }
}
