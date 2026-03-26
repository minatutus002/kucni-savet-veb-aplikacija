using System;
using System.Collections.Generic;
using KlasePodataka;
using PoslovnaLogika;
using PrezentacionaLogika;

namespace KorisnickiInterfejs
{
    public partial class PocetnaStanar : System.Web.UI.Page
    {
        // CRC: Početna stranica stanara; Saradjuje sa: DashboardLogika, sesijom aplikacije.

        protected void Page_Load(object sender, EventArgs e)
        {
            if (SesijaKorisnikaPomocnik.JeStanar(this) == false)
            {
                this.Response.Redirect("Login.aspx");
            }
            else
            {
                this.lblStanar.Text = "Dobrodošli, " + SesijaKorisnikaPomocnik.DajPunoIme(this);
                this.UcitajObavestenjaStanara();
            }
        }

        private void UcitajObavestenjaStanara()
        {
            int idKorisnik = SesijaKorisnikaPomocnik.DajIdKorisnika(this);
            DashboardLogika dashboardLogika = new DashboardLogika(System.Configuration.ConfigurationManager.ConnectionStrings["KucniSavetDB"].ConnectionString);
            List<ObavestenjeKlasa> obavestenja = dashboardLogika.DajObavestenjaZaStanara(idKorisnik);
            this.rptStanarObavestenja.DataSource = obavestenja;
            this.rptStanarObavestenja.DataBind();
            this.lblPraznaStanarObavestenja.Text = obavestenja.Count == 0 ? "Trenutno nema novih obaveštenja za vas." : string.Empty;
        }
    }
}

