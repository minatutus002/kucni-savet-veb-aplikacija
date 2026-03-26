using System;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Web.UI;
using KlasePodataka;
using PoslovnaLogika;
using PrezentacionaLogika;

namespace KorisnickiInterfejs
{
    public partial class StampanjeSastanka : Page
    {
        // CRC: Stranica za parametarsku stampu sastanka; Saradjuje sa: SastanakLogika, konfiguracijom sistema.

        protected void Page_Load(object sender, EventArgs e)
        {
            // Namena: Učitavanje izveštaja na osnovu parametra.
            if (SesijaKorisnikaPomocnik.JeAdministrator(this) == false)
            {
                this.Response.Redirect("Login.aspx");
            }
            else
            {
                if (this.IsPostBack == false)
                {
                    this.UcitajIzvestaj();
                }
            }
        }

        private string DajStringKonekcije()
        {
            // Namena: Čitanje stringa konekcije iz konfiguracije.
            return ConfigurationManager.ConnectionStrings["KucniSavetDB"].ConnectionString;
        }

        private FormaStampanjeSastankaKlasa DajFormu()
        {
            return new FormaStampanjeSastankaKlasa();
        }

        private void UcitajIzvestaj()
        {
            // Namena: Učitavanje podataka o sastanku i njegovim tackama.
            if (string.IsNullOrWhiteSpace(this.Request.QueryString["idSastanak"]))
            {
                this.PrikaziPoruku("Nije prosleđen ID sastanka.", false);
                this.gvIzvestaj.DataSource = null;
                this.gvIzvestaj.DataBind();
            }
            else
            {
                bool uspesnoParsiranjeId = int.TryParse(this.Request.QueryString["idSastanak"], out int idSastanak);

                if (uspesnoParsiranjeId == true)
                {
                    SastanakKlasa sastanak = this.DajFormu().DajSastanak(this.DajStringKonekcije(), idSastanak);
                    DataTable tabela = this.DajFormu().DajIzvestaj(this.DajStringKonekcije(), idSastanak);

                    if (sastanak != null && tabela.Rows.Count > 0)
                    {
                        this.PopuniZaglavlje(sastanak);
                        this.gvIzvestaj.DataSource = tabela;
                        this.gvIzvestaj.DataBind();
                    }
                    else
                    {
                        this.PrikaziPoruku("Nema podataka za izabrani sastanak.", false);
                        this.gvIzvestaj.DataSource = null;
                        this.gvIzvestaj.DataBind();
                    }
                }
                else
                {
                    this.PrikaziPoruku("Neispravan ID sastanka.", false);
                    this.gvIzvestaj.DataSource = null;
                    this.gvIzvestaj.DataBind();
                }
            }
        }

        private void PopuniZaglavlje(SastanakKlasa sastanak)
        {
            // Namena: Prikaz osnovnih informacija o sastanku.
            this.lblTema.Text = "Tema: " + sastanak.Tema;
            this.lblDatumVreme.Text = "Datum i vreme: " + sastanak.DatumVreme.ToString("dd.MM.yyyy HH:mm");
            this.lblMesto.Text = "Mesto: " + sastanak.Mesto;
            this.lblOpis.Text = "Opis: " + sastanak.Opis;
        }

        protected void BtnNazad_Click(object sender, EventArgs e)
        {
            // Namena: Povratak na listu sastanaka.
            this.Response.Redirect("Sastanci.aspx");
        }

        private void PrikaziPoruku(string poruka, bool uspeh)
        {
            // Namena: Centralizovan prikaz poruke korisniku.
            if (uspeh == true)
            {
                this.lblPoruka.ForeColor = Color.Green;
            }
            else
            {
                this.lblPoruka.ForeColor = Color.Red;
            }

            this.lblPoruka.Text = poruka;
        }
    }
}





