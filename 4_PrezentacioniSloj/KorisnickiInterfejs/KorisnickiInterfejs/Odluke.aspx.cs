using System;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Web.UI;
using System.Web.UI.WebControls;
using KlasePodataka;
using PoslovnaLogika;
using PrezentacionaLogika;

namespace KorisnickiInterfejs
{
    public partial class Odluke : Page
    {
        // CRC: Ekran za evidenciju odluka; Saradjuje sa: OdlukaLogika, TackaDnevnogRedaLogika, GlasLogika, IstorijaAktivnostiLogika.

        protected void Page_Load(object sender, EventArgs e)
        {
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
            if (this.IsPostBack == false)
            {
                this.txtDatum.Text = DateTime.Now.ToString("yyyy-MM-dd");
                this.UcitajTacke();
                this.PrikaziOdluke();
                this.PostaviStatusOdluke(string.Empty);
            }
        }

        private string DajStringKonekcije()
        {
            return ConfigurationManager.ConnectionStrings["KucniSavetDB"].ConnectionString;
        }

        private FormaOdlukeKlasa DajFormu()
        {
            return new FormaOdlukeKlasa();
        }

        private void UcitajTacke()
        {
            this.ddlTacka.DataSource = this.DajFormu().DajSveTacke(this.DajStringKonekcije());
            this.ddlTacka.DataTextField = "Naziv";
            this.ddlTacka.DataValueField = "IDTacka";
            this.ddlTacka.DataBind();
            this.ddlTacka.Items.Insert(0, new ListItem("-- Izaberite tačku --", string.Empty));
        }

        private void PrikaziOdluke()
        {
            if (string.IsNullOrWhiteSpace(this.ddlTacka.SelectedValue))
            {
                this.gvOdluke.DataSource = null;
                this.gvOdluke.DataBind();
                this.PostaviStatusOdluke(string.Empty);
            }
            else
            {
                int idTacka = Convert.ToInt32(this.ddlTacka.SelectedValue);
                this.gvOdluke.DataSource = this.DajFormu().DajOdlukeZaPrikaz(this.DajStringKonekcije(), idTacka);
                this.gvOdluke.DataBind();
            }
        }

        protected void DdlTacka_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.PrikaziOdluke();
            this.OcistiDetaljeBezResetovanjaTacke();
        }

        protected void BtnDodaj_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(this.ddlTacka.SelectedValue))
            {
                this.PrikaziPoruku("Morate izabrati tačku dnevnog reda.", false);
            }
            else
            {
                bool uspesnoParsiranjeId = int.TryParse(this.ddlTacka.SelectedValue, out int idTacka);
                bool uspesnoParsiranjeDatuma = DateTime.TryParse(this.txtDatum.Text, out DateTime datumDonosenja);

                if (uspesnoParsiranjeId == false || uspesnoParsiranjeDatuma == false)
                {
                    this.PrikaziPoruku("Uneti podaci nisu ispravni.", false);
                }
                else
                {
                    OdlukaLogika odlukaLogika = new OdlukaLogika(this.DajStringKonekcije());
                    string porukaDatuma = odlukaLogika.DajPorukuNeispravnogDatumaOdluke(idTacka, datumDonosenja);

                    if (string.IsNullOrWhiteSpace(porukaDatuma) == false)
                    {
                        this.PrikaziPoruku(porukaDatuma, false);
                    }
                    else
                    {
                        if (odlukaLogika.TackaVecImaOdluku(idTacka))
                        {
                            this.PrikaziPoruku("Izabrana tačka već ima odluku.", false);
                        }
                        else
                        {
                            bool uspeh = odlukaLogika.DodajNovuOdluku(this.txtTekstOdluke.Text.Trim(), datumDonosenja, idTacka);

                            if (uspeh == true)
                            {
                                this.EvidentirajAktivnost("Odluka", 0, "Dodata", "Dodato je novo usvajanje odluke.");
                                this.PrikaziPoruku("Odluka je uspešno dodata.", true);
                                this.OcistiPolja();
                                this.ddlTacka.SelectedValue = idTacka.ToString();
                                this.PrikaziOdluke();
                            }
                            else
                            {
                                this.PrikaziPoruku("Dodavanje odluke nije uspelo.", false);
                            }
                        }
                    }
                }
            }
        }

        protected void BtnIzmeni_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(this.hfIDOdluka.Value))
            {
                this.PrikaziPoruku("Morate selektovati odluku za izmenu.", false);
            }
            else
            {
                bool uspesnoParsiranjeId = int.TryParse(this.hfIDOdluka.Value, out int idOdluka);
                bool uspesnoParsiranjeTacke = int.TryParse(this.ddlTacka.SelectedValue, out int idTacka);
                bool uspesnoParsiranjeDatuma = DateTime.TryParse(this.txtDatum.Text, out DateTime datumDonosenja);

                if (uspesnoParsiranjeId == false || uspesnoParsiranjeTacke == false || uspesnoParsiranjeDatuma == false)
                {
                    this.PrikaziPoruku("Uneti podaci nisu ispravni.", false);
                }
                else
                {
                    OdlukaLogika odlukaLogika = new OdlukaLogika(this.DajStringKonekcije());
                    string porukaDatuma = odlukaLogika.DajPorukuNeispravnogDatumaOdluke(idTacka, datumDonosenja);

                    if (string.IsNullOrWhiteSpace(porukaDatuma) == false)
                    {
                        this.PrikaziPoruku(porukaDatuma, false);
                    }
                    else
                    {
                        bool uspeh = odlukaLogika.IzmeniOdluku(idOdluka, this.txtTekstOdluke.Text.Trim(), datumDonosenja, idTacka);

                        if (uspeh == true)
                        {
                            this.EvidentirajAktivnost("Odluka", idOdluka, "Izmenjena", "Izmenjena je odluka.");
                            this.PrikaziPoruku("Odluka je uspešno izmenjena.", true);
                            this.PrikaziOdluke();
                            this.UcitajOdluku(idOdluka);
                        }
                        else
                        {
                            this.PrikaziPoruku("Izmena odluke nije uspela.", false);
                        }
                    }
                }
            }
        }

        protected void BtnObrisi_Click(object sender, EventArgs e)
        {
            if (this.gvOdluke.SelectedDataKey == null)
            {
                this.PrikaziPoruku("Morate selektovati odluku za brisanje.", false);
            }
            else
            {
                int idOdluka = Convert.ToInt32(this.gvOdluke.SelectedDataKey.Value);
                GlasLogika glasLogika = new GlasLogika(this.DajStringKonekcije());

                if (glasLogika.DajGlasoveZaOdlukuKaoListu(idOdluka).Count > 0)
                {
                    this.PrikaziPoruku("Odluku nije moguće obrisati jer ima glasove.", false);
                }
                else
                {
                    OdlukaLogika odlukaLogika = new OdlukaLogika(this.DajStringKonekcije());
                    bool uspeh = odlukaLogika.ObrisiOdluku(idOdluka);

                    if (uspeh == true)
                    {
                        this.EvidentirajAktivnost("Odluka", idOdluka, "Obrisana", "Obrisana je odluka.");
                        this.PrikaziPoruku("Odluka je uspešno obrisana.", true);
                        this.OcistiPolja();
                        this.PrikaziOdluke();
                    }
                    else
                    {
                        this.PrikaziPoruku("Brisanje odluke nije uspelo.", false);
                    }
                }
            }
        }

        protected void BtnOcisti_Click(object sender, EventArgs e)
        {
            this.OcistiPolja();
        }

        protected void GvOdluke_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.gvOdluke.SelectedDataKey == null)
            {
                this.PrikaziPoruku("Morate selektovati odluku.", false);
            }
            else
            {
                this.UcitajOdluku(Convert.ToInt32(this.gvOdluke.SelectedDataKey.Value));
            }
        }

        protected void GvOdluke_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = "javascript:__doPostBack('" + this.gvOdluke.UniqueID + "','Select$" + e.Row.RowIndex + "')";
                e.Row.Style["cursor"] = "pointer";
            }
        }

        private void UcitajOdluku(int idOdluka)
        {
            OdlukaLogika odlukaLogika = new OdlukaLogika(this.DajStringKonekcije());
            OdlukaKlasa odluka = this.DajFormu().DajOdluku(this.DajStringKonekcije(), idOdluka);

            if (odluka == null)
            {
                this.PrikaziPoruku("Odluka nije pronađena.", false);
            }
            else
            {
                this.hfIDOdluka.Value = odluka.IDOdluka.ToString();
                this.txtDatum.Text = odluka.DatumDonosenja.ToString("yyyy-MM-dd");
                this.txtTekstOdluke.Text = odluka.TekstOdluke;
                this.ddlTacka.SelectedValue = odluka.IDTacka.ToString();
                this.ddlTacka.Enabled = false;
                this.PostaviStatusOdluke(odlukaLogika.DajStatusOdluke(idOdluka));
            }
        }

        private void PostaviStatusOdluke(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                this.lblStatusOdluke.Text = "Nije izabrana";
                this.lblStatusOdluke.CssClass = "status-chip status-chip-neutral";
            }
            else
            {
                this.lblStatusOdluke.Text = status;

                if (status == "Usvojena")
                {
                    this.lblStatusOdluke.CssClass = "status-chip status-chip-ok";
                }
                else
                {
                    if (status == "U razmatranju")
                    {
                        this.lblStatusOdluke.CssClass = "status-chip status-chip-warning";
                    }
                    else
                    {
                        this.lblStatusOdluke.CssClass = "status-chip status-chip-danger";
                    }
                }
            }
        }

        private void OcistiPolja()
        {
            this.hfIDOdluka.Value = string.Empty;
            this.txtDatum.Text = DateTime.Now.ToString("yyyy-MM-dd");
            this.txtTekstOdluke.Text = string.Empty;
            this.ddlTacka.Enabled = true;
            this.ddlTacka.SelectedIndex = 0;
            this.gvOdluke.SelectedIndex = -1;
            this.PostaviStatusOdluke(string.Empty);
        }

        private void OcistiDetaljeBezResetovanjaTacke()
        {
            this.hfIDOdluka.Value = string.Empty;
            this.txtDatum.Text = DateTime.Now.ToString("yyyy-MM-dd");
            this.txtTekstOdluke.Text = string.Empty;
            this.ddlTacka.Enabled = true;
            this.gvOdluke.SelectedIndex = -1;
            this.PostaviStatusOdluke(string.Empty);
        }

        private bool EvidentirajAktivnost(string entitet, int entitetId, string akcija, string opis)
        {
            IstorijaAktivnostiLogika istorijaLogika = new IstorijaAktivnostiLogika(this.DajStringKonekcije());
            return istorijaLogika.EvidentirajAktivnost(entitet, entitetId, akcija, opis, this.DajPrikazKorisnika());
        }

        private string DajPrikazKorisnika()
        {
            return SesijaKorisnikaPomocnik.DajPunoIme(this);
        }

        private void PrikaziPoruku(string poruka, bool uspeh)
        {
            this.lblPoruka.ForeColor = uspeh ? Color.Green : Color.Red;
            this.lblPoruka.Text = poruka;
        }
    }
}


