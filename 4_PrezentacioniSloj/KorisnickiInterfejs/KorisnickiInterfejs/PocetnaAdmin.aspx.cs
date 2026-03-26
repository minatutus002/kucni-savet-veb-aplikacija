using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using KlasePodataka;
using PoslovnaLogika;
using PrezentacionaLogika;

namespace KorisnickiInterfejs
{
    public partial class PocetnaAdmin : System.Web.UI.Page
    {
        // CRC: Početna stranica administratora; Saradjuje sa: DashboardLogika, sesijom aplikacije.

        protected void Page_Load(object sender, EventArgs e)
        {
            if (SesijaKorisnikaPomocnik.JeAdministrator(this) == false)
            {
                this.Response.Redirect("Login.aspx");
            }
            else
            {
                this.lblAdmin.Text = "Dobrodošli, " + SesijaKorisnikaPomocnik.DajPunoIme(this);
                this.UcitajDashboard();
            }
        }

        private void UcitajDashboard()
        {
            AdminStatistikaKlasa statistika;
            List<ObavestenjeKlasa> obavestenja;
            DataTable aktivnosti;

            if (this.PokusajUcitajDashboardIzServisa(out statistika, out obavestenja, out aktivnosti))
            {
                this.lblIzvorDashboarda.Text = "Pregled je učitan preko SOAP servisa.";
            }
            else
            {
                DashboardLogika dashboardLogika = new DashboardLogika(ConfigurationManager.ConnectionStrings["KucniSavetDB"].ConnectionString);
                statistika = dashboardLogika.DajAdminStatistiku();
                obavestenja = dashboardLogika.DajAdminObavestenja();
                aktivnosti = dashboardLogika.DajPoslednjeAktivnosti(8);
                this.lblIzvorDashboarda.Text = "Pregled je učitan direktno iz poslovne logike.";
            }

            this.lblBrojStanova.Text = statistika.BrojStanova.ToString();
            this.lblBrojKorisnika.Text = statistika.BrojKorisnika.ToString();
            this.lblBrojSastanaka.Text = statistika.BrojSastanaka.ToString();
            this.lblBrojOdluka.Text = statistika.BrojOdluka.ToString();
            this.lblBrojAktivnihGlasanja.Text = statistika.BrojAktivnihGlasanja.ToString();
            this.lblBrojPrisustava.Text = statistika.BrojPrisustava.ToString();

            this.rptAdminObavestenja.DataSource = obavestenja;
            this.rptAdminObavestenja.DataBind();
            this.lblPraznaAdminObavestenja.Text = obavestenja.Count == 0 ? "Trenutno nema sistemskih upozorenja." : string.Empty;
            this.gvAktivnosti.DataSource = aktivnosti;
            this.gvAktivnosti.DataBind();
        }

        private bool PokusajUcitajDashboardIzServisa(out AdminStatistikaKlasa statistika, out List<ObavestenjeKlasa> obavestenja, out DataTable aktivnosti)
        {
            statistika = null;
            obavestenja = new List<ObavestenjeKlasa>();
            aktivnosti = new DataTable();

            try
            {
                string urlServisa = ConfigurationManager.AppSettings["KucniSavetServisUrl"];

                if (string.IsNullOrWhiteSpace(urlServisa))
                {
                    return false;
                }
                else
                {
                    KucniSavetServisKlijent servisKlijent = new KucniSavetServisKlijent(urlServisa);
                    statistika = servisKlijent.DajAdminStatistiku();
                    ObavestenjeKlasa[] nizObavestenja = servisKlijent.DajAdminObavestenja();
                    aktivnosti = servisKlijent.DajPoslednjeAktivnosti(8);
                    obavestenja = nizObavestenja == null ? new List<ObavestenjeKlasa>() : new List<ObavestenjeKlasa>(nizObavestenja);
                    return statistika != null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine(ex.ToString());
                statistika = null;
                obavestenja = new List<ObavestenjeKlasa>();
                aktivnosti = new DataTable();
                return false;
            }
        }
    }
}

