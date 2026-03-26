using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Web.UI;
using KlasePodataka;
using PoslovnaLogika;
using PrezentacionaLogika;

namespace KorisnickiInterfejs
{
    public partial class Stanovi : Page
    {
        // CRC: Ekran za evidenciju stanova; Saradjuje sa: StanLogika, konfiguracijom sistema.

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
                this.PrikaziStanove(string.Empty);
            }
        }

        private string DajStringKonekcije()
        {
            // Namena: Čitanje stringa konekcije iz konfiguracije.
            return ConfigurationManager.ConnectionStrings["KucniSavetDB"].ConnectionString;
        }

        private FormaStanoviKlasa DajFormu()
        {
            return new FormaStanoviKlasa();
        }

        private void PrikaziStanove(string filter)
        {
            // Namena: Prikaz liste stanova uz opciono filtriranje.
            this.gvStanovi.DataSource = this.DajFormu().DajStanoveZaPrikaz(this.DajStringKonekcije(), filter);
            this.gvStanovi.DataBind();
        }

        protected void BtnDodaj_Click(object sender, EventArgs e)
        {
            // Namena: Dodavanje novog stana.
            bool uspesnoParsiranjeBroja = int.TryParse(this.txtBrojStana.Text.Trim(), out int brojStana);

            if (uspesnoParsiranjeBroja == true)
            {
                bool uspesnoParsiranjeSprata = int.TryParse(this.txtSprat.Text.Trim(), out int sprat);

                if (uspesnoParsiranjeSprata == true)
                {
                    int idZgrada = this.DajPodrazumevaniIdZgrade();

                    if (idZgrada <= 0)
                    {
                        this.PrikaziPoruku("Ne postoji nijedna zgrada u bazi. Dodajte zgradu pre dodavanja stanova.", false);
                    }
                    else
                    {
                        if (this.PostojiStanSaBrojemISpratom(brojStana, sprat, 0))
                        {
                            this.PrikaziPoruku("Već postoji stan sa istim brojem i spratom.", false);
                        }
                        else
                        {
                            StanLogika stanLogika = new StanLogika(this.DajStringKonekcije());
                            bool uspeh = stanLogika.DodajNoviStan(brojStana, sprat, idZgrada);

                            if (uspeh == true)
                            {
                                this.PrikaziPoruku("Stan je uspešno dodat.", true);
                                this.OcistiPolja();
                                this.PrikaziStanove(this.txtFilter.Text.Trim());
                            }
                            else
                            {
                                this.PrikaziPoruku("Dodavanje stana nije uspelo.", false);
                            }
                        }
                    }
                }
                else
                {
                    this.PrikaziPoruku("Sprat nije u ispravnom formatu.", false);
                }
            }
            else
            {
                this.PrikaziPoruku("Broj stana nije u ispravnom formatu.", false);
            }
        }

        protected void BtnIzmeni_Click(object sender, EventArgs e)
        {
            // Namena: Izmena selektovanog stana.
            if (string.IsNullOrWhiteSpace(this.hfIDStan.Value))
            {
                this.PrikaziPoruku("Morate selektovati stan za izmenu.", false);
            }
            else
            {
                bool uspesnoParsiranjeId = int.TryParse(this.hfIDStan.Value, out int idStan);

                if (uspesnoParsiranjeId == true)
                {
                    bool uspesnoParsiranjeBroja = int.TryParse(this.txtBrojStana.Text.Trim(), out int brojStana);

                    if (uspesnoParsiranjeBroja == true)
                    {
                        bool uspesnoParsiranjeSprata = int.TryParse(this.txtSprat.Text.Trim(), out int sprat);

                        if (uspesnoParsiranjeSprata == true)
                        {
                            int idZgrada = this.DajIdZgradeZaStan(idStan);

                            if (idZgrada <= 0)
                            {
                                this.PrikaziPoruku("Nije pronađena zgrada za selektovani stan.", false);
                            }
                            else
                            {
                                if (this.PostojiStanSaBrojemISpratom(brojStana, sprat, idStan))
                                {
                                    this.PrikaziPoruku("Već postoji stan sa istim brojem i spratom.", false);
                                }
                                else
                                {
                                    StanLogika stanLogika = new StanLogika(this.DajStringKonekcije());
                                    bool uspeh = stanLogika.IzmeniStan(idStan, brojStana, sprat, idZgrada);

                                    if (uspeh == true)
                                    {
                                        this.PrikaziPoruku("Stan je uspešno izmenjen.", true);
                                        this.OcistiPolja();
                                        this.PrikaziStanove(this.txtFilter.Text.Trim());
                                    }
                                    else
                                    {
                                        string dodatnaPoruka = string.IsNullOrWhiteSpace(stanLogika.PoslednjaGreska) ? string.Empty : " (" + stanLogika.PoslednjaGreska + ")";
                                        this.PrikaziPoruku("Izmena stana nije uspela." + dodatnaPoruka, false);
                                    }
                                }
                            }
                        }
                        else
                        {
                            this.PrikaziPoruku("Sprat nije u ispravnom formatu.", false);
                        }
                    }
                    else
                    {
                        this.PrikaziPoruku("Broj stana nije u ispravnom formatu.", false);
                    }
                }
                else
                {
                    this.PrikaziPoruku("Selektovani stan nije ispravan.", false);
                }
            }
        }

        protected void BtnObrisi_Click(object sender, EventArgs e)
        {
            // Namena: Brisanje selektovanog stana.
            if (this.gvStanovi.SelectedDataKey == null)
            {
                this.PrikaziPoruku("Morate selektovati stan za brisanje.", false);
            }
            else
            {
                bool uspesnoParsiranjeId = int.TryParse(this.gvStanovi.SelectedDataKey.Value.ToString(), out int idStan);

                if (uspesnoParsiranjeId == true)
                {
                    StanLogika stanLogika = new StanLogika(this.DajStringKonekcije());

                    if (stanLogika.StanImaKorisnike(idStan))
                    {
                        this.PrikaziPoruku("Stan nije moguće obrisati jer ima povezane korisnike.", false);
                    }
                    else
                    {
                        bool uspeh = stanLogika.ObrisiStan(idStan);

                        if (uspeh == true)
                        {
                            this.PrikaziPoruku("Stan je uspešno obrisan.", true);
                            this.PrikaziStanove(this.txtFilter.Text.Trim());
                        }
                        else
                        {
                            this.PrikaziPoruku("Brisanje stana nije uspelo.", false);
                        }
                    }
                }
                else
                {
                    this.PrikaziPoruku("Selektovani stan nije ispravan.", false);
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
            // Namena: Filtriranje liste stanova.
            this.PrikaziStanove(this.txtFilter.Text.Trim());
        }

        protected void BtnPrikaziSve_Click(object sender, EventArgs e)
        {
            // Namena: Prikaz cele liste stanova.
            this.txtFilter.Text = string.Empty;
            this.PrikaziStanove(string.Empty);
        }

        protected void GvStanovi_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Namena: Učitavanje selektovanog stana u formu.
            if (this.gvStanovi.SelectedDataKey == null)
            {
                this.PrikaziPoruku("Morate selektovati stan.", false);
            }
            else
            {
                bool uspesnoParsiranjeId = int.TryParse(this.gvStanovi.SelectedDataKey.Value.ToString(), out int idStan);

                if (uspesnoParsiranjeId == true)
                {
                    this.UcitajStan(idStan);
                }
                else
                {
                    this.PrikaziPoruku("Selektovani stan nije ispravan.", false);
                }
            }
        }

        protected void GvStanovi_RowDataBound(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            // Namena: Omogućava selekciju reda klikom.
            if (e.Row.RowType == System.Web.UI.WebControls.DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = "javascript:__doPostBack('" + this.gvStanovi.UniqueID + "','Select$" + e.Row.RowIndex + "')";
                e.Row.Style["cursor"] = "pointer";
            }
        }

        private void UcitajStan(int idStan)
        {
            // Namena: Popunjavanje forme podacima o stanu.
            StanKlasa stan = this.DajFormu().DajStan(this.DajStringKonekcije(), idStan);

            if (stan != null)
            {
                this.hfIDStan.Value = stan.IDStan.ToString();
                this.txtBrojStana.Text = stan.BrojStana.ToString();
                this.txtSprat.Text = stan.Sprat.ToString();
            }
            else
            {
                this.PrikaziPoruku("Stan nije pronađen.", false);
            }
        }

        private int DajPodrazumevaniIdZgrade()
        {
            // Namena: Određivanje podrazumevane zgrade iz baze.
            ZgradaLogika zgradaLogika = new ZgradaLogika(this.DajStringKonekcije());
            List<ZgradaKlasa> zgrade = zgradaLogika.DajSveZgradeKaoListu();

            if (zgrade.Count > 0)
            {
                return zgrade[0].IDZgrada;
            }
            else
            {
                return 0;
            }
        }

        private int DajIdZgradeZaStan(int idStan)
        {
            // Namena: Čitanje zgrade za selektovani stan.
            StanLogika stanLogika = new StanLogika(this.DajStringKonekcije());
            StanKlasa stan = stanLogika.DajStanPoIdKaoObjekat(idStan);

            if (stan != null && stan.IDZgrada > 0)
            {
                return stan.IDZgrada;
            }
            else
            {
                return this.DajPodrazumevaniIdZgrade();
            }
        }

        private bool PostojiStanSaBrojemISpratom(int brojStana, int sprat, int idStanIgnorisati)
        {
            // Namena: Provera da li vec postoji stan sa istim brojem i spratom.
            StanLogika stanLogika = new StanLogika(this.DajStringKonekcije());
            List<StanKlasa> stanovi = stanLogika.DajSveStanoveKaoListu();

            if (stanovi.Count == 0)
            {
                return false;
            }
            else
            {
                foreach (StanKlasa stan in stanovi)
                {
                    if (stan.BrojStana == brojStana && stan.Sprat == sprat)
                    {
                        if (idStanIgnorisati > 0 && stan.IDStan == idStanIgnorisati)
                        {
                            continue;
                        }

                        return true;
                    }
                }

                return false;
            }
        }

        private void OcistiPolja()
        {
            // Namena: Vraćanje forme u pocetno stanje.
            this.hfIDStan.Value = string.Empty;
            this.txtBrojStana.Text = string.Empty;
            this.txtSprat.Text = string.Empty;
            this.gvStanovi.SelectedIndex = -1;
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





