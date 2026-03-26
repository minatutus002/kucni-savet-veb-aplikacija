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
    public partial class Korisnici : Page
    {
        // CRC: Ekran za evidenciju korisnika; Saradjuje sa: KorisnikLogika, StanLogika, konfiguracijom sistema.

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
                this.UcitajUloge();
                this.UcitajStanove();
                this.PrikaziKorisnike(string.Empty);
            }
            else
            {
                // Namena: Na postback-u kontrole zadržavaju stanje preko ViewState-a.
            }
        }

        private string DajStringKonekcije()
        {
            // Namena: Čitanje stringa konekcije iz konfiguracije.
            return ConfigurationManager.ConnectionStrings["KucniSavetDB"].ConnectionString;
        }

        private FormaKorisniciKlasa DajFormu()
        {
            return new FormaKorisniciKlasa();
        }

        private void UcitajUloge()
        {
            // Namena: Učitavanje uloga korisnika iz XML šifarnika.
            this.ddlUloga.DataSource = this.DajFormu().DajUloge(this.DajStringKonekcije());
            this.ddlUloga.DataTextField = "Tekst";
            this.ddlUloga.DataValueField = "Vrednost";
            this.ddlUloga.DataBind();
        }

        private void UcitajStanove()
        {
            // Namena: Učitavanje stanova u padajuću listu.
            this.ddlStan.DataSource = this.DajFormu().DajStanove(this.DajStringKonekcije());
            this.ddlStan.DataTextField = "BrojStana";
            this.ddlStan.DataValueField = "IDStan";
            this.ddlStan.DataBind();
            this.ddlStan.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Izaberite stan --", string.Empty));
        }

        private void PrikaziKorisnike(string filter)
        {
            // Namena: Prikaz liste korisnika uz opciono filtriranje.
            this.gvKorisnici.DataSource = this.DajFormu().DajKorisnikeZaPrikaz(this.DajStringKonekcije(), filter);
            this.gvKorisnici.DataBind();
        }

        protected void BtnDodaj_Click(object sender, EventArgs e)
        {
            // Namena: Dodavanje novog korisnika.
            if (string.IsNullOrWhiteSpace(this.ddlStan.SelectedValue))
            {
                this.PrikaziPoruku("Morate izabrati stan.", false);
            }
            else
            {
                bool uspesnoParsiranjeStana = int.TryParse(this.ddlStan.SelectedValue, out int idStan);

                if (uspesnoParsiranjeStana == true)
                {
                    KorisnikLogika korisnikLogika = new KorisnikLogika(this.DajStringKonekcije());

                    if (korisnikLogika.KorisnickoImePostoji(this.txtKorisnickoIme.Text.Trim(), 0))
                    {
                        this.PrikaziPoruku("Korisničko ime već postoji.", false);
                    }
                    else
                    {
                        bool uspeh = korisnikLogika.DodajNovogKorisnika(
                            this.txtIme.Text.Trim(),
                            this.txtPrezime.Text.Trim(),
                            this.txtKorisnickoIme.Text.Trim(),
                            this.txtSifra.Text.Trim(),
                            this.txtTelefon.Text.Trim(),
                            this.txtEmail.Text.Trim(),
                            this.ddlUloga.SelectedValue,
                            idStan);

                        if (uspeh == true)
                        {
                            this.PrikaziPoruku("Korisnik je uspešno dodat.", true);
                            this.OcistiPolja();
                            this.UcitajStanove();
                            this.PrikaziKorisnike(this.txtFilter.Text.Trim());
                        }
                        else
                        {
                            this.PrikaziPoruku("Dodavanje korisnika nije uspelo.", false);
                        }
                    }
                }
                else
                {
                    this.PrikaziPoruku("Izabrani stan nije ispravan.", false);
                }
            }
        }

        protected void BtnIzmeni_Click(object sender, EventArgs e)
        {
            // Namena: Izmena selektovanog korisnika.
            if (string.IsNullOrWhiteSpace(this.hfIDKorisnik.Value))
            {
                this.PrikaziPoruku("Morate selektovati korisnika za izmenu.", false);
            }
            else
            {
                bool uspesnoParsiranjeId = int.TryParse(this.hfIDKorisnik.Value, out int idKorisnik);

                if (uspesnoParsiranjeId == true)
                {
                    if (string.IsNullOrWhiteSpace(this.ddlStan.SelectedValue))
                    {
                        this.PrikaziPoruku("Morate izabrati stan.", false);
                    }
                    else
                    {
                        bool uspesnoParsiranjeStana = int.TryParse(this.ddlStan.SelectedValue, out int idStan);

                        if (uspesnoParsiranjeStana == true)
                        {
                            KorisnikLogika korisnikLogika = new KorisnikLogika(this.DajStringKonekcije());

                            if (korisnikLogika.KorisnickoImePostoji(this.txtKorisnickoIme.Text.Trim(), idKorisnik))
                            {
                                this.PrikaziPoruku("Korisničko ime već postoji.", false);
                            }
                            else
                            {
                                bool uspeh = korisnikLogika.IzmeniKorisnika(
                                    idKorisnik,
                                    this.txtIme.Text.Trim(),
                                    this.txtPrezime.Text.Trim(),
                                    this.txtKorisnickoIme.Text.Trim(),
                                    this.txtSifra.Text.Trim(),
                                    this.txtTelefon.Text.Trim(),
                                    this.txtEmail.Text.Trim(),
                                    this.ddlUloga.SelectedValue,
                                    idStan);

                                if (uspeh == true)
                                {
                                    this.PrikaziPoruku("Korisnik je uspešno izmenjen.", true);
                                    this.OcistiPolja();
                                    this.UcitajStanove();
                                    this.PrikaziKorisnike(this.txtFilter.Text.Trim());
                                }
                                else
                                {
                                    this.PrikaziPoruku("Izmena korisnika nije uspela.", false);
                                }
                            }
                        }
                        else
                        {
                            this.PrikaziPoruku("Izabrani stan nije ispravan.", false);
                        }
                    }
                }
                else
                {
                    this.PrikaziPoruku("Selektovani korisnik nije ispravan.", false);
                }
            }
        }

        protected void BtnObrisi_Click(object sender, EventArgs e)
        {
            // Namena: Brisanje selektovanog korisnika.
            if (this.gvKorisnici.SelectedDataKey == null)
            {
                this.PrikaziPoruku("Morate selektovati korisnika za brisanje.", false);
            }
            else
            {
                bool uspesnoParsiranjeId = int.TryParse(this.gvKorisnici.SelectedDataKey.Value.ToString(), out int idKorisnik);

                if (uspesnoParsiranjeId == true)
                {
                    KorisnikLogika korisnikLogika = new KorisnikLogika(this.DajStringKonekcije());

                    if (korisnikLogika.KorisnikImaGlasove(idKorisnik))
                    {
                        this.PrikaziPoruku("Korisnika nije moguće obrisati jer ima glasove.", false);
                    }
                    else
                    {
                        bool uspeh = korisnikLogika.ObrisiKorisnika(idKorisnik);

                        if (uspeh == true)
                        {
                            this.PrikaziPoruku("Korisnik je uspešno obrisan.", true);
                            this.PrikaziKorisnike(this.txtFilter.Text.Trim());
                        }
                        else
                        {
                            this.PrikaziPoruku("Brisanje korisnika nije uspelo.", false);
                        }
                    }
                }
                else
                {
                    this.PrikaziPoruku("Selektovani korisnik nije ispravan.", false);
                }
            }
        }

        protected void BtnOcisti_Click(object sender, EventArgs e)
        {
            // Namena: Čišćenje polja za unos.
            this.OcistiPolja();
        }

        protected void BtnFiltriraj_Click(object sender, EventArgs e)
        {
            // Namena: Filtriranje liste korisnika.
            this.PrikaziKorisnike(this.txtFilter.Text.Trim());
        }

        protected void BtnPrikaziSve_Click(object sender, EventArgs e)
        {
            // Namena: Prikaz cele liste korisnika.
            this.txtFilter.Text = string.Empty;
            this.PrikaziKorisnike(string.Empty);
        }

        protected void GvKorisnici_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Namena: Učitavanje selektovanog korisnika u formu.
            if (this.gvKorisnici.SelectedDataKey == null)
            {
                this.PrikaziPoruku("Morate selektovati korisnika.", false);
            }
            else
            {
                bool uspesnoParsiranjeId = int.TryParse(this.gvKorisnici.SelectedDataKey.Value.ToString(), out int idKorisnik);

                if (uspesnoParsiranjeId == true)
                {
                    this.UcitajKorisnika(idKorisnik);
                }
                else
                {
                    this.PrikaziPoruku("Selektovani korisnik nije ispravan.", false);
                }
            }
        }

        protected void GvKorisnici_RowDataBound(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            // Namena: Omogućava selekciju reda klikom.
            if (e.Row.RowType == System.Web.UI.WebControls.DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = "javascript:__doPostBack('" + this.gvKorisnici.UniqueID + "','Select$" + e.Row.RowIndex + "')";
                e.Row.Style["cursor"] = "pointer";
            }
            else
            {
                // Namena: Stil selekcije se primenjuje samo na podatkovne redove.
            }
        }

        private void UcitajKorisnika(int idKorisnik)
        {
            // Namena: Popunjavanje forme podacima o korisniku.
            KorisnikKlasa korisnik = this.DajFormu().DajKorisnika(this.DajStringKonekcije(), idKorisnik);

            if (korisnik != null)
            {
                this.hfIDKorisnik.Value = korisnik.IDKorisnik.ToString();
                this.txtIme.Text = korisnik.Ime;
                this.txtPrezime.Text = korisnik.Prezime;
                this.txtKorisnickoIme.Text = korisnik.KorisnickoIme;
                this.txtSifra.Text = korisnik.Sifra;
                this.txtTelefon.Text = korisnik.Telefon;
                this.txtEmail.Text = korisnik.Email;

                if (this.ddlUloga.Items.FindByValue(korisnik.Uloga) != null)
                {
                    this.ddlUloga.SelectedValue = korisnik.Uloga;
                }
                else
                {
                    if (this.ddlUloga.Items.Count > 0)
                    {
                        this.ddlUloga.SelectedIndex = 0;
                    }
                    else
                    {
                        this.ddlUloga.ClearSelection();
                    }
                }

                if (this.ddlStan.Items.FindByValue(korisnik.IDStan.ToString()) != null)
                {
                    this.ddlStan.SelectedValue = korisnik.IDStan.ToString();
                }
                else
                {
                    if (this.ddlStan.Items.Count > 0)
                    {
                        this.ddlStan.SelectedIndex = 0;
                    }
                    else
                    {
                        this.ddlStan.ClearSelection();
                    }
                }
            }
            else
            {
                this.PrikaziPoruku("Korisnik nije pronađen.", false);
            }
        }

        private void OcistiPolja()
        {
            // Namena: Vraćanje forme u početno stanje.
            this.hfIDKorisnik.Value = string.Empty;
            this.txtIme.Text = string.Empty;
            this.txtPrezime.Text = string.Empty;
            this.txtKorisnickoIme.Text = string.Empty;
            this.txtSifra.Text = string.Empty;
            this.txtTelefon.Text = string.Empty;
            this.txtEmail.Text = string.Empty;

            if (this.ddlUloga.Items.Count > 0)
            {
                this.ddlUloga.SelectedIndex = 0;
            }
            else
            {
                this.ddlUloga.ClearSelection();
            }

            if (this.ddlStan.Items.Count > 0)
            {
                this.ddlStan.SelectedIndex = 0;
            }
            else
            {
                this.ddlStan.ClearSelection();
            }

            this.gvKorisnici.SelectedIndex = -1;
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
