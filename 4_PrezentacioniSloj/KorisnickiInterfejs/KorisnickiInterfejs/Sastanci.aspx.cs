using System;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using KlasePodataka;
using PoslovnaLogika;
using PrezentacionaLogika;

namespace KorisnickiInterfejs
{
    public partial class Sastanci : Page
    {
        // CRC: Ekran za evidenciju sastanaka i prisustava; Saradjuje sa: SastanakLogika, TackaDnevnogRedaLogika, PrisustvoLogika, KorisnikLogika, konfiguracijom sistema.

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
                this.txtDatumVreme.Text = DateTime.Now.ToString("yyyy-MM-ddTHH:mm");
                this.UcitajStanareZaPrisustvo();
                this.PrikaziSastanke(string.Empty, null, null);
                this.PrikaziPrazanPrikazPrisustva();
                this.PostaviStatusSastanka(string.Empty);
            }
        }

        private string DajStringKonekcije()
        {
            return ConfigurationManager.ConnectionStrings["KucniSavetDB"].ConnectionString;
        }

        private FormaSastanciKlasa DajFormu()
        {
            return new FormaSastanciKlasa();
        }

        private DateTime? DajDatum(string tekstDatuma)
        {
            return this.DajFormu().DajDatum(tekstDatuma);
        }

        private void UcitajStanareZaPrisustvo()
        {
            DataTable tabela = this.DajFormu().DajStanareZaPrisustvo(this.DajStringKonekcije());
            this.ddlKorisnikPrisustvo.DataSource = tabela;
            this.ddlKorisnikPrisustvo.DataTextField = "Prikaz";
            this.ddlKorisnikPrisustvo.DataValueField = "IDKorisnik";
            this.ddlKorisnikPrisustvo.DataBind();
            this.ddlKorisnikPrisustvo.Items.Insert(0, new ListItem("-- Izaberite stanara --", string.Empty));
        }

        private void PrikaziSastanke(string filter, DateTime? datumOd, DateTime? datumDo)
        {
            DataTable tabela = this.DajFormu().DajSastankeZaPrikaz(this.DajStringKonekcije(), filter, datumOd, datumDo);
            this.gvSastanci.DataSource = tabela.Rows.Count > 0 ? tabela : null;
            this.gvSastanci.DataBind();
        }

        protected void BtnDodaj_Click(object sender, EventArgs e)
        {
            bool uspesnoParsiranjeDatuma = DateTime.TryParse(this.txtDatumVreme.Text.Trim(), out DateTime datumVreme);

            if (uspesnoParsiranjeDatuma == false)
            {
                this.PrikaziPoruku("Datum i vreme nisu u ispravnom formatu.", false);
            }
            else
            {
                SastanakLogika sastanakLogika = new SastanakLogika(this.DajStringKonekcije());
                string porukaDatuma = sastanakLogika.DajPorukuNeispravnogDatumaSastanka(datumVreme);

                if (string.IsNullOrWhiteSpace(porukaDatuma) == false)
                {
                    this.PrikaziPoruku(porukaDatuma, false);
                }
                else
                {
                    if (sastanakLogika.DaLiPostojiDupliTermin(datumVreme, this.txtMesto.Text.Trim(), 0))
                    {
                        this.PrikaziPoruku("Već postoji sastanak u istom terminu i na istom mestu.", false);
                    }
                    else
                    {
                        bool uspeh = sastanakLogika.DodajNoviSastanak(
                            datumVreme,
                            this.txtMesto.Text.Trim(),
                            this.txtTema.Text.Trim(),
                            this.txtOpis.Text.Trim(),
                            1);

                        if (uspeh == true)
                        {
                            this.EvidentirajAktivnost("Sastanak", 0, "Dodat", "Dodat je novi sastanak: " + this.txtTema.Text.Trim());
                            this.PrikaziPoruku("Sastanak je uspešno dodat.", true);
                            this.OcistiPolja();
                            this.PrikaziSastanke(this.txtFilter.Text.Trim(), this.DajDatum(this.txtDatumOd.Text), this.DajDatum(this.txtDatumDo.Text));
                        }
                        else
                        {
                            this.PrikaziPoruku("Dodavanje sastanka nije uspelo.", false);
                        }
                    }
                }
            }
        }

        protected void BtnIzmeni_Click(object sender, EventArgs e)
        {
            if (this.PokusajDajIdSelektovanogSastanka(out int idSastanak) == false)
            {
                this.PrikaziPoruku("Morate selektovati sastanak za izmenu.", false);
            }
            else
            {
                bool uspesnoParsiranjeDatuma = DateTime.TryParse(this.txtDatumVreme.Text.Trim(), out DateTime datumVreme);

                if (uspesnoParsiranjeDatuma == false)
                {
                    this.PrikaziPoruku("Datum i vreme nisu u ispravnom formatu.", false);
                }
                else
                {
                    SastanakLogika sastanakLogika = new SastanakLogika(this.DajStringKonekcije());
                    string porukaDatuma = sastanakLogika.DajPorukuNeispravnogDatumaSastanka(datumVreme);

                    if (string.IsNullOrWhiteSpace(porukaDatuma) == false)
                    {
                        this.PrikaziPoruku(porukaDatuma, false);
                    }
                    else
                    {
                        if (sastanakLogika.DaLiPostojiDupliTermin(datumVreme, this.txtMesto.Text.Trim(), idSastanak))
                        {
                            this.PrikaziPoruku("Već postoji drugi sastanak u istom terminu i na istom mestu.", false);
                        }
                        else
                        {
                            bool uspeh = sastanakLogika.IzmeniSastanak(
                                idSastanak,
                                datumVreme,
                                this.txtMesto.Text.Trim(),
                                this.txtTema.Text.Trim(),
                                this.txtOpis.Text.Trim(),
                                1);

                            if (uspeh == true)
                            {
                                this.EvidentirajAktivnost("Sastanak", idSastanak, "Izmenjen", "Izmenjen je sastanak: " + this.txtTema.Text.Trim());
                                this.PrikaziPoruku("Sastanak je uspešno izmenjen.", true);
                                this.OcistiPolja();
                                this.PrikaziSastanke(this.txtFilter.Text.Trim(), this.DajDatum(this.txtDatumOd.Text), this.DajDatum(this.txtDatumDo.Text));
                            }
                            else
                            {
                                this.PrikaziPoruku("Izmena sastanka nije uspela.", false);
                            }
                        }
                    }
                }
            }
        }

        protected void BtnObrisi_Click(object sender, EventArgs e)
        {
            if (this.PokusajDajIdSelektovanogSastanka(out int idSastanak) == false)
            {
                this.PrikaziPoruku("Morate selektovati sastanak za brisanje.", false);
            }
            else
            {
                TackaDnevnogRedaLogika tackaLogika = new TackaDnevnogRedaLogika(this.DajStringKonekcije());
                PrisustvoLogika prisustvoLogika = new PrisustvoLogika(this.DajStringKonekcije());

                if (tackaLogika.DajTackeZaSastanakKaoListu(idSastanak).Count > 0)
                {
                    this.PrikaziPoruku("Sastanak nije moguće obrisati jer ima tačke dnevnog reda.", false);
                }
                else
                {
                    if (prisustvoLogika.DajPrisustvaZaSastanak(idSastanak).Rows.Count > 0)
                    {
                        this.PrikaziPoruku("Sastanak nije moguće obrisati jer ima evidentirana prisustva.", false);
                    }
                    else
                    {
                        SastanakLogika sastanakLogika = new SastanakLogika(this.DajStringKonekcije());
                        bool uspeh = sastanakLogika.ObrisiSastanak(idSastanak);

                        if (uspeh == true)
                        {
                            this.EvidentirajAktivnost("Sastanak", idSastanak, "Obrisan", "Obrisan je sastanak.");
                            this.PrikaziPoruku("Sastanak je uspešno obrisan.", true);
                            this.OcistiPolja();
                            this.PrikaziSastanke(this.txtFilter.Text.Trim(), this.DajDatum(this.txtDatumOd.Text), this.DajDatum(this.txtDatumDo.Text));
                        }
                        else
                        {
                            this.PrikaziPoruku("Brisanje sastanka nije uspelo.", false);
                        }
                    }
                }
            }
        }

        protected void BtnOtkazi_Click(object sender, EventArgs e)
        {
            if (this.PokusajDajIdSelektovanogSastanka(out int idSastanak) == false)
            {
                this.PrikaziPoruku("Morate selektovati sastanak za otkazivanje.", false);
            }
            else
            {
                SastanakLogika sastanakLogika = new SastanakLogika(this.DajStringKonekcije());

                if (sastanakLogika.DaLiJeSastanakOtkazan(idSastanak))
                {
                    this.PrikaziPoruku("Selektovani sastanak je već otkazan.", false);
                }
                else
                {
                    bool uspeh = this.EvidentirajAktivnost("Sastanak", idSastanak, "Otkazan", "Sastanak je označen kao otkazan.");

                    if (uspeh == true)
                    {
                        this.PrikaziPoruku("Sastanak je označen kao otkazan.", true);
                        this.PrikaziSastanke(this.txtFilter.Text.Trim(), this.DajDatum(this.txtDatumOd.Text), this.DajDatum(this.txtDatumDo.Text));
                        this.UcitajSastanak(idSastanak);
                    }
                    else
                    {
                        this.PrikaziPoruku("Otkazivanje sastanka nije uspelo.", false);
                    }
                }
            }
        }

        protected void BtnOcisti_Click(object sender, EventArgs e)
        {
            this.OcistiPolja();
        }

        protected void BtnFiltriraj_Click(object sender, EventArgs e)
        {
            this.PrikaziSastanke(this.txtFilter.Text.Trim(), this.DajDatum(this.txtDatumOd.Text), this.DajDatum(this.txtDatumDo.Text));
        }

        protected void BtnPrikaziSve_Click(object sender, EventArgs e)
        {
            this.txtFilter.Text = string.Empty;
            this.txtDatumOd.Text = string.Empty;
            this.txtDatumDo.Text = string.Empty;
            this.PrikaziSastanke(string.Empty, null, null);
        }

        protected void BtnStampajSastanak_Click(object sender, EventArgs e)
        {
            if (this.PokusajDajIdSelektovanogSastanka(out int idSastanak) == false)
            {
                this.PrikaziPoruku("Morate selektovati sastanak za štampu.", false);
            }
            else
            {
                this.Response.Redirect("StampanjeSastanka.aspx?idSastanak=" + idSastanak);
            }
        }

        protected void BtnSacuvajPrisustvo_Click(object sender, EventArgs e)
        {
            if (this.PokusajDajIdSelektovanogSastanka(out int idSastanak) == false)
            {
                this.PrikaziPoruku("Za evidenciju prisustva prvo selektujte sastanak.", false);
            }
            else
            {
                bool uspesnoParsiranjeKorisnika = int.TryParse(this.ddlKorisnikPrisustvo.SelectedValue, out int idKorisnik);

                if (uspesnoParsiranjeKorisnika == false)
                {
                    this.PrikaziPoruku("Morate izabrati stanara za evidenciju prisustva.", false);
                }
                else
                {
                    PrisustvoLogika prisustvoLogika = new PrisustvoLogika(this.DajStringKonekcije());
                    bool uspeh = prisustvoLogika.SacuvajPrisustvo(idSastanak, idKorisnik, this.chkPrisutan.Checked);

                    if (uspeh == true)
                    {
                        string akcija = this.chkPrisutan.Checked ? "Prisutan" : "Odsutan";
                        this.EvidentirajAktivnost("Prisustvo", idSastanak, "Evidentirano", "Za sastanak je evidentirano prisustvo korisnika #" + idKorisnik + " (" + akcija + ").");
                        this.PrikaziPoruku("Prisustvo je uspešno sačuvano.", true);
                        this.PrikaziPrisustva(idSastanak);
                    }
                    else
                    {
                        this.PrikaziPoruku("Čuvanje prisustva nije uspelo.", false);
                    }
                }
            }
        }

        protected void GvSastanci_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.gvSastanci.SelectedDataKey == null)
            {
                this.PrikaziPoruku("Morate selektovati sastanak.", false);
            }
            else
            {
                int idSastanak = Convert.ToInt32(this.gvSastanci.SelectedDataKey.Value);
                this.UcitajSastanak(idSastanak);
            }
        }

        protected void GvSastanci_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = "javascript:__doPostBack('" + this.gvSastanci.UniqueID + "','Select$" + e.Row.RowIndex + "')";
                e.Row.Style["cursor"] = "pointer";
            }
        }

        private void UcitajSastanak(int idSastanak)
        {
            SastanakLogika sastanakLogika = new SastanakLogika(this.DajStringKonekcije());
            SastanakKlasa sastanak = sastanakLogika.DajSastanakPoIdKaoObjekat(idSastanak);

            if (sastanak == null)
            {
                this.PrikaziPoruku("Sastanak nije pronađen.", false);
            }
            else
            {
                this.hfIDSastanak.Value = sastanak.IDSastanak.ToString();
                this.txtDatumVreme.Text = sastanak.DatumVreme.ToString("yyyy-MM-ddTHH:mm");
                this.txtMesto.Text = sastanak.Mesto;
                this.txtTema.Text = sastanak.Tema;
                this.txtOpis.Text = sastanak.Opis;
                this.PostaviStatusSastanka(sastanakLogika.DajStatusSastanka(idSastanak));
                this.lblPrisustvoInfo.Text = this.DajFormu().DajPrikazSelektovanogSastanka(sastanak);
                this.PrikaziPrisustva(idSastanak);
            }
        }

        private void PrikaziPrisustva(int idSastanak)
        {
            DataTable tabela = this.DajFormu().DajPrisustvaZaPrikaz(this.DajStringKonekcije(), idSastanak);
            this.gvPrisustva.DataSource = tabela;
            this.gvPrisustva.DataBind();
            this.PostaviDostupnostPrisustva(true);
        }

        private void PrikaziPrazanPrikazPrisustva()
        {
            this.lblPrisustvoInfo.Text = "Izaberite sastanak iz tabele iznad da biste vodili evidenciju prisustva stanara.";
            this.gvPrisustva.DataSource = null;
            this.gvPrisustva.DataBind();
            this.PostaviDostupnostPrisustva(false);
        }

        private void PostaviDostupnostPrisustva(bool omoguceno)
        {
            this.ddlKorisnikPrisustvo.Enabled = omoguceno;
            this.chkPrisutan.Enabled = omoguceno;
            this.btnSacuvajPrisustvo.Enabled = omoguceno;

            if (omoguceno == false)
            {
                this.ddlKorisnikPrisustvo.SelectedIndex = 0;
                this.chkPrisutan.Checked = false;
            }
        }

        private bool PokusajDajIdSelektovanogSastanka(out int idSastanak)
        {
            idSastanak = 0;

            if (string.IsNullOrWhiteSpace(this.hfIDSastanak.Value) == false)
            {
                return int.TryParse(this.hfIDSastanak.Value, out idSastanak);
            }
            else
            {
                if (this.gvSastanci.SelectedDataKey == null)
                {
                    return false;
                }
                else
                {
                    return int.TryParse(this.gvSastanci.SelectedDataKey.Value.ToString(), out idSastanak);
                }
            }
        }

        private void PostaviStatusSastanka(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                this.lblStatusSastanka.Text = "Nije izabran";
                this.lblStatusSastanka.CssClass = "status-chip status-chip-neutral";
            }
            else
            {
                this.lblStatusSastanka.Text = status;

                if (status == "Otkazan")
                {
                    this.lblStatusSastanka.CssClass = "status-chip status-chip-danger";
                }
                else
                {
                    if (status == "Završen")
                    {
                        this.lblStatusSastanka.CssClass = "status-chip status-chip-muted";
                    }
                    else
                    {
                        if (status == "U toku")
                        {
                            this.lblStatusSastanka.CssClass = "status-chip status-chip-warning";
                        }
                        else
                        {
                            this.lblStatusSastanka.CssClass = "status-chip status-chip-ok";
                        }
                    }
                }
            }
        }

        private void OcistiPolja()
        {
            this.hfIDSastanak.Value = string.Empty;
            this.txtDatumVreme.Text = DateTime.Now.ToString("yyyy-MM-ddTHH:mm");
            this.txtMesto.Text = string.Empty;
            this.txtTema.Text = string.Empty;
            this.txtOpis.Text = string.Empty;
            this.gvSastanci.SelectedIndex = -1;
            this.ddlKorisnikPrisustvo.SelectedIndex = 0;
            this.chkPrisutan.Checked = false;
            this.PostaviStatusSastanka(string.Empty);
            this.PrikaziPrazanPrikazPrisustva();
        }

        private bool EvidentirajAktivnost(string entitet, int entitetId, string akcija, string opis)
        {
            IstorijaAktivnostiLogika istorijaLogika = new IstorijaAktivnostiLogika(this.DajStringKonekcije());
            return istorijaLogika.EvidentirajAktivnost(entitet, entitetId, akcija, opis, this.DajPrikazKorisnika());
        }

        private string DajPrikazKorisnika()
        {
            string punoIme = SesijaKorisnikaPomocnik.DajPunoIme(this);

            if (string.IsNullOrWhiteSpace(punoIme))
            {
                return "Administrator";
            }
            else
            {
                return punoIme;
            }
        }

        private void PrikaziPoruku(string poruka, bool uspeh)
        {
            this.lblPoruka.ForeColor = uspeh ? Color.Green : Color.Red;
            this.lblPoruka.Text = poruka;
        }
    }
}


