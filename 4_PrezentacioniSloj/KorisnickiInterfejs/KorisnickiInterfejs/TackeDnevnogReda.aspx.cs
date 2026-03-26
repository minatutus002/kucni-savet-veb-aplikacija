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
    public partial class TackeDnevnogReda : Page
    {
        // CRC: Ekran za evidenciju tačaka dnevnog reda; Saradjuje sa: TackaDnevnogRedaLogika, SastanakLogika, OdlukaLogika.

        protected void Page_Load(object sender, EventArgs e)
        {
            // Namena: Provera sesije i inicijalno učitavanje podataka.
            ValidationSettings.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;

            if (SesijaKorisnikaPomocnik.JeAdministrator(this) == false)
            {
                this.Response.Redirect("Login.aspx");
            }
            else
            {
                this.InicijalizujStranicu();
            }
        }

        private void InicijalizujStranicu()
        {
            // Namena: Učitavanje podataka prilikom prikaza stranice.
            if (this.IsPostBack == false)
            {
                this.UcitajSastanke();
                this.PrikaziTacke();
                this.PostaviSledeciRedniBroj();
            }
        }

        private string DajStringKonekcije()
        {
            // Namena: Čitanje stringa konekcije iz konfiguracije.
            return ConfigurationManager.ConnectionStrings["KucniSavetDB"].ConnectionString;
        }

        private FormaTackeDnevnogRedaKlasa DajFormu()
        {
            return new FormaTackeDnevnogRedaKlasa();
        }

        private void UcitajSastanke(string izabraniIDSastanak = "")
        {
            // Namena: Učitavanje sastanaka u padajuću listu.
            this.ddlSastanak.DataSource = this.DajFormu().DajSastanke(this.DajStringKonekcije());
            this.ddlSastanak.DataTextField = "Tema";
            this.ddlSastanak.DataValueField = "IDSastanak";
            this.ddlSastanak.DataBind();

            this.ddlSastanak.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Izaberite sastanak --", ""));

            if (string.IsNullOrWhiteSpace(izabraniIDSastanak) == false)
            {
                if (this.ddlSastanak.Items.FindByValue(izabraniIDSastanak) != null)
                {
                    this.ddlSastanak.SelectedValue = izabraniIDSastanak;
                }
            }
        }

        private void PostaviSledeciRedniBroj()
        {
            // Namena: Postavljanje sledećeg rednog broja za izabrani sastanak.
            if (string.IsNullOrWhiteSpace(this.ddlSastanak.SelectedValue))
            {
                this.txtRedniBroj.Text = string.Empty;
            }
            else
            {
                bool uspesnoParsiranjeId = int.TryParse(this.ddlSastanak.SelectedValue, out int idSastanak);

                if (uspesnoParsiranjeId == true)
                {
                    this.txtRedniBroj.Text = this.DajFormu().DajSledeciRedniBroj(this.DajStringKonekcije(), idSastanak).ToString();
                }
                else
                {
                    this.txtRedniBroj.Text = string.Empty;
                }
            }
        }

        private void PrikaziTacke()
        {
            // Namena: Prikaz tačaka dnevnog reda za izabrani sastanak.
            if (string.IsNullOrWhiteSpace(this.ddlSastanak.SelectedValue))
            {
                this.gvTacke.DataSource = null;
                this.gvTacke.DataBind();
            }
            else
            {
                bool uspesnoParsiranjeId = int.TryParse(this.ddlSastanak.SelectedValue, out int idSastanak);

                if (uspesnoParsiranjeId == true)
                {
                    this.gvTacke.DataSource = this.DajFormu().DajTackeZaPrikaz(this.DajStringKonekcije(), idSastanak);
                    this.gvTacke.DataBind();
                }
                else
                {
                    this.gvTacke.DataSource = null;
                    this.gvTacke.DataBind();
                }
            }
        }

        protected void BtnDodaj_Click(object sender, EventArgs e)
        {
            // Namena: Dodavanje nove tačke dnevnog reda.
            if (string.IsNullOrWhiteSpace(this.ddlSastanak.SelectedValue))
            {
                this.PrikaziPoruku("Morate izabrati sastanak.", false);
            }
            else
            {
                bool uspesnoParsiranjeId = int.TryParse(this.ddlSastanak.SelectedValue, out int idSastanak);

                if (uspesnoParsiranjeId == true)
                {
                    TackaDnevnogRedaLogika tackaLogika = new TackaDnevnogRedaLogika(this.DajStringKonekcije());
                    int redniBroj = tackaLogika.DajSledeciRedniBrojZaSastanak(idSastanak);
                    bool uspeh = tackaLogika.DodajNovuTackuDnevnogReda(
                        this.txtNaziv.Text.Trim(),
                        this.txtOpis.Text.Trim(),
                        redniBroj,
                        idSastanak
                    );

                    if (uspeh == true)
                    {
                        this.PrikaziPoruku("Tačka dnevnog reda je uspešno dodata.", true);
                        this.OcistiPolja();
                        this.UcitajSastanke(idSastanak.ToString());
                        this.PrikaziTacke();
                        this.PostaviSledeciRedniBroj();
                    }
                    else
                    {
                        this.PrikaziPoruku("Dodavanje tačke dnevnog reda nije uspelo.", false);
                    }
                }
                else
                {
                    this.PrikaziPoruku("Izabrani sastanak nije ispravan.", false);
                }
            }
        }

        protected void BtnIzmeni_Click(object sender, EventArgs e)
        {
            // Namena: Izmena selektovane tačke dnevnog reda.
            if (string.IsNullOrWhiteSpace(this.hfIDTacka.Value))
            {
                this.PrikaziPoruku("Morate selektovati tačku za izmenu.", false);
            }
            else
            {
                bool uspesnoParsiranjeId = int.TryParse(this.hfIDTacka.Value, out int idTacka);

                if (uspesnoParsiranjeId == true)
                {
                    bool uspesnoParsiranjeSastanka = int.TryParse(this.ddlSastanak.SelectedValue, out int idSastanak);
                    bool uspesnoParsiranjeRednogBroja = int.TryParse(this.hfRedniBroj.Value, out int redniBroj);

                    if (uspesnoParsiranjeSastanka == true && uspesnoParsiranjeRednogBroja == true)
                    {
                        TackaDnevnogRedaLogika tackaLogika = new TackaDnevnogRedaLogika(this.DajStringKonekcije());
                        bool uspeh = tackaLogika.IzmeniTackuDnevnogReda(
                            idTacka,
                            this.txtNaziv.Text.Trim(),
                            this.txtOpis.Text.Trim(),
                            redniBroj,
                            idSastanak
                        );

                        if (uspeh == true)
                        {
                            this.PrikaziPoruku("Tačka dnevnog reda je uspešno izmenjena.", true);
                            this.OcistiPolja();
                            this.UcitajSastanke(idSastanak.ToString());
                            this.PrikaziTacke();
                            this.PostaviSledeciRedniBroj();
                        }
                        else
                        {
                            this.PrikaziPoruku("Izmena tačke dnevnog reda nije uspela.", false);
                        }
                    }
                    else
                    {
                        this.PrikaziPoruku("Selektovana tačka nije ispravna.", false);
                    }
                }
                else
                {
                    this.PrikaziPoruku("Selektovana tačka nije ispravna.", false);
                }
            }
        }

        protected void BtnObrisi_Click(object sender, EventArgs e)
        {
            // Namena: Brisanje selektovane tačke dnevnog reda.
            if (this.gvTacke.SelectedDataKey == null)
            {
                this.PrikaziPoruku("Morate selektovati tačku za brisanje.", false);
            }
            else
            {
                bool uspesnoParsiranjeId = int.TryParse(this.gvTacke.SelectedDataKey.Value.ToString(), out int idTacka);

                if (uspesnoParsiranjeId == true)
                {
                    OdlukaLogika odlukaLogika = new OdlukaLogika(this.DajStringKonekcije());

                    if (odlukaLogika.TackaVecImaOdluku(idTacka))
                    {
                        this.PrikaziPoruku("Tačku nije moguće obrisati jer ima odluku.", false);
                    }
                    else
                    {
                        TackaDnevnogRedaLogika tackaLogika = new TackaDnevnogRedaLogika(this.DajStringKonekcije());
                        bool uspeh = tackaLogika.ObrisiTackuDnevnogReda(idTacka);

                        if (uspeh == true)
                        {
                            this.PrikaziPoruku("Tačka dnevnog reda je uspešno obrisana.", true);
                            this.PrikaziTacke();
                            this.PostaviSledeciRedniBroj();
                        }
                        else
                        {
                            this.PrikaziPoruku("Brisanje tačke dnevnog reda nije uspelo.", false);
                        }
                    }
                }
                else
                {
                    this.PrikaziPoruku("Selektovana tačka nije ispravna.", false);
                }
            }
        }

        protected void BtnOcisti_Click(object sender, EventArgs e)
        {
            // Namena: Čišćenje polja za unos.
            this.OcistiPolja();
            this.PostaviSledeciRedniBroj();
        }

        protected void DdlSastanak_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Namena: Osvetljavanje liste tačaka kada se promeni sastanak.
            this.PrikaziTacke();

            if (string.IsNullOrWhiteSpace(this.hfIDTacka.Value))
            {
                this.PostaviSledeciRedniBroj();
            }
            else
            {
                this.txtRedniBroj.Text = this.hfRedniBroj.Value;
            }
        }

        protected void GvTacke_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Namena: Učitavanje selektovane tačke u formu.
            if (this.gvTacke.SelectedDataKey == null)
            {
                this.PrikaziPoruku("Morate selektovati tačku.", false);
            }
            else
            {
                bool uspesnoParsiranjeId = int.TryParse(this.gvTacke.SelectedDataKey.Value.ToString(), out int idTacka);

                if (uspesnoParsiranjeId == true)
                {
                    this.UcitajTacku(idTacka);
                }
                else
                {
                    this.PrikaziPoruku("Selektovana tačka nije ispravna.", false);
                }
            }
        }

        protected void GvTacke_RowDataBound(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            // Namena: Omogućava selekciju reda klikom.
            if (e.Row.RowType == System.Web.UI.WebControls.DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = "javascript:__doPostBack('" + this.gvTacke.UniqueID + "','Select$" + e.Row.RowIndex + "')";
                e.Row.Style["cursor"] = "pointer";
            }
        }

        private void UcitajTacku(int idTacka)
        {
            // Namena: Popunjavanje forme podacima o tački dnevnog reda.
            TackaDnevnogRedaKlasa tacka = this.DajFormu().DajTacku(this.DajStringKonekcije(), idTacka);

            if (tacka != null)
            {
                this.hfIDTacka.Value = tacka.IDTacka.ToString();
                this.hfRedniBroj.Value = tacka.RedniBroj.ToString();
                this.txtRedniBroj.Text = tacka.RedniBroj.ToString();
                this.txtNaziv.Text = tacka.Naziv;
                this.txtOpis.Text = tacka.Opis;
                this.ddlSastanak.SelectedValue = tacka.IDSastanak.ToString();
                this.ddlSastanak.Enabled = false;
            }
            else
            {
                this.PrikaziPoruku("Tačka dnevnog reda nije pronađena.", false);
            }
        }

        private void OcistiPolja()
        {
            // Namena: Vraćanje forme u pocetno stanje.
            this.hfIDTacka.Value = string.Empty;
            this.hfRedniBroj.Value = string.Empty;
            this.txtRedniBroj.Text = string.Empty;
            this.txtNaziv.Text = string.Empty;
            this.txtOpis.Text = string.Empty;
            this.ddlSastanak.Enabled = true;
            this.gvTacke.SelectedIndex = -1;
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








