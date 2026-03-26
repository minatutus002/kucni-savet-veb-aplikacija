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
    public partial class Glasanje : Page
    {
        // CRC: Ekran za glasanje stanara; Saradjuje sa: OdlukaLogika, GlasLogika, IstorijaAktivnostiLogika.

        protected void Page_Load(object sender, EventArgs e)
        {
            ValidationSettings.UnobtrusiveValidationMode = UnobtrusiveValidationMode.None;

            if (SesijaKorisnikaPomocnik.JeStanar(this) == false)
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
                this.UcitajTipoveGlasova();
                this.UcitajOdluke();
                this.PrikaziGlasove();
            }
        }

        private string DajStringKonekcije()
        {
            return ConfigurationManager.ConnectionStrings["KucniSavetDB"].ConnectionString;
        }

        private FormaGlasanjeKlasa DajFormu()
        {
            return new FormaGlasanjeKlasa();
        }

        private void UcitajTipoveGlasova()
        {
            this.ddlTipGlasa.DataSource = this.DajFormu().DajTipoveGlasova(this.DajStringKonekcije());
            this.ddlTipGlasa.DataTextField = "Tekst";
            this.ddlTipGlasa.DataValueField = "Vrednost";
            this.ddlTipGlasa.DataBind();
        }

        private void UcitajOdluke()
        {
            this.ddlOdluka.DataSource = this.DajFormu().DajOdlukeZaGlasanje(this.DajStringKonekcije());
            this.ddlOdluka.DataTextField = "TekstOdluke";
            this.ddlOdluka.DataValueField = "IDOdluka";
            this.ddlOdluka.DataBind();
            this.ddlOdluka.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Izaberite odluku --", string.Empty));
        }

        private void PrikaziGlasove()
        {
            if (string.IsNullOrWhiteSpace(this.ddlOdluka.SelectedValue))
            {
                this.PrikaziPrazanPrikazGlasova();
            }
            else
            {
                bool uspesnoParsiranjeId = int.TryParse(this.ddlOdluka.SelectedValue, out int idOdluka);

                if (uspesnoParsiranjeId == false)
                {
                    this.PrikaziPrazanPrikazGlasova();
                }
                else
                {
                    GlasLogika glasLogika = new GlasLogika(this.DajStringKonekcije());
                    DataTable tabelaRezime = glasLogika.DajRezimeGlasanjaPoOdluci(idOdluka);
                    int idKorisnik = this.DajIdPrijavljenogKorisnika();
                    DataTable tabelaZaPrikaz = this.DajFormu().DajGlasoveZaPrikaz(this.DajStringKonekcije(), idOdluka, idKorisnik);
                    this.gvGlasovi.DataSource = tabelaZaPrikaz;
                    this.gvGlasovi.DataBind();
                    this.PostaviZaglavljeStampanja();
                    this.PrikaziRezime(tabelaRezime, idOdluka);
                    this.PrikaziMojGlas(glasLogika, idOdluka);
                    this.PostaviStanjeGlasanja(idOdluka);
                }
            }
        }

        private void PostaviZaglavljeStampanja()
        {
            this.lblOdlukaStampa.Text = this.ddlOdluka.SelectedItem == null ? string.Empty : this.ddlOdluka.SelectedItem.Text;
            string datumIzvestaja = DateTime.Now.ToString("dd.MM.yyyy. HH:mm");
            this.lblDatumStampanja.Text = datumIzvestaja;
            this.lblDatumStampanjaFooter.Text = datumIzvestaja;
        }

        private void PrikaziPrazanPrikazGlasova()
        {
            this.gvGlasovi.DataSource = null;
            this.gvGlasovi.DataBind();
            this.lblMojGlas.Text = string.Empty;
            this.lblMojGlas.Visible = false;
            this.lblNapomenaGlasanja.Text = string.Empty;
            this.hfIDGlas.Value = string.Empty;
            this.btnGlasaj.Text = "Glasaj";
            this.btnGlasaj.Enabled = false;
            this.ddlTipGlasa.Enabled = false;
            this.lblOdlukaStampa.Text = string.Empty;
            this.lblDatumStampanja.Text = string.Empty;
            this.lblDatumStampanjaFooter.Text = string.Empty;
            this.lblZakljucak.Text = string.Empty;
            this.PrikaziRezimePrazno();
        }

        private void PrikaziRezime(DataTable tabelaRezime, int idOdluka)
        {
            KorisnikLogika korisnikLogika = new KorisnikLogika(this.DajStringKonekcije());
            OdlukaLogika odlukaLogika = new OdlukaLogika(this.DajStringKonekcije());
            int brojStanara = korisnikLogika.DajBrojStanara();
            int minimalniBrojGlasova = (brojStanara / 2) + 1;
            int brojZa = 0;
            int brojProtiv = 0;
            int brojUzdrzan = 0;
            int brojGlasova = 0;

            if (tabelaRezime.Rows.Count > 0)
            {
                DataRow redRezimea = tabelaRezime.Rows[0];
                brojZa = this.DajCelobrojnuVrednost(redRezimea, "BrojZa");
                brojProtiv = this.DajCelobrojnuVrednost(redRezimea, "BrojProtiv");
                brojUzdrzan = this.DajCelobrojnuVrednost(redRezimea, "BrojUzdrzanih");
                brojGlasova = this.DajCelobrojnuVrednost(redRezimea, "UkupanBrojGlasova");
            }

            double procenat = brojStanara > 0 ? (double)brojGlasova * 100.0 / brojStanara : 0;
            string status = odlukaLogika.DajStatusOdluke(idOdluka);

            this.PostaviStatistikuGlasova(brojZa, brojProtiv, brojUzdrzan, brojGlasova);
            this.lblBrojGlasova.Text = brojGlasova + "/" + brojStanara + " (" + procenat.ToString("0.##") + "%)";
            this.lblMinimalniBrojGlasova.Text = minimalniBrojGlasova.ToString();
            this.lblStatus.Text = status;
            this.lblZakljucak.Text = this.DajZakljucak(status);
            this.PostaviStatusKlase(status);
        }

        private void PostaviStatusKlase(string status)
        {
            if (status == "Usvojena")
            {
                this.lblStatus.CssClass = "status-value status-ok";
            }
            else
            {
                if (status == "U razmatranju")
                {
                    this.lblStatus.CssClass = "status-value status-pending";
                }
                else
                {
                    this.lblStatus.CssClass = "status-value status-bad";
                }
            }
        }

        private int DajCelobrojnuVrednost(DataRow red, string nazivKolone)
        {
            object vrednost = red[nazivKolone];
            return vrednost == null || vrednost == DBNull.Value ? 0 : Convert.ToInt32(vrednost);
        }

        private void PostaviStatistikuGlasova(int brojZa, int brojProtiv, int brojUzdrzan, int ukupanBrojGlasova)
        {
            if (ukupanBrojGlasova > 0)
            {
                this.lblZa.Text = brojZa.ToString();
                this.lblZaPct.Text = ((double)brojZa * 100.0 / ukupanBrojGlasova).ToString("0.#") + "%";
                this.lblProtiv.Text = brojProtiv.ToString();
                this.lblProtivPct.Text = ((double)brojProtiv * 100.0 / ukupanBrojGlasova).ToString("0.#") + "%";
                this.lblUzdrzan.Text = brojUzdrzan.ToString();
                this.lblUzdrzanPct.Text = ((double)brojUzdrzan * 100.0 / ukupanBrojGlasova).ToString("0.#") + "%";
            }
            else
            {
                this.lblZa.Text = brojZa.ToString();
                this.lblZaPct.Text = "0%";
                this.lblProtiv.Text = brojProtiv.ToString();
                this.lblProtivPct.Text = "0%";
                this.lblUzdrzan.Text = brojUzdrzan.ToString();
                this.lblUzdrzanPct.Text = "0%";
            }
        }

        private string DajZakljucak(string status)
        {
            if (status == "Usvojena")
            {
                return "Odluka je usvojena jer je ispunjen minimalni broj glasova i preovlađuju glasovi ZA.";
            }
            else
            {
                if (status == "Odbijena")
                {
                    return "Odluka nije usvojena jer preovlađuju glasovi PROTIV.";
                }
                else
                {
                    if (status == "Nerešena")
                    {
                        return "Odluka nije usvojena jer je broj glasova ZA i PROTIV izjednačen.";
                    }
                    else
                    {
                        if (status == "U razmatranju")
                        {
                            return "Glasanje je i dalje otvoreno i odluka je trenutno u razmatranju.";
                        }
                        else
                        {
                            return "Odluka trenutno nije usvojena jer nije ispunjen minimalni broj glasova ili je glasanje zaključano.";
                        }
                    }
                }
            }
        }

        private void PostaviStanjeGlasanja(int idOdluka)
        {
            GlasLogika glasLogika = new GlasLogika(this.DajStringKonekcije());
            bool zakljucano = glasLogika.DaLiJeGlasanjeZakljucano(idOdluka);
            this.btnGlasaj.Enabled = zakljucano == false;
            this.ddlTipGlasa.Enabled = zakljucano == false;

            if (zakljucano)
            {
                this.lblNapomenaGlasanja.Text = "Glasanje je zaključano jer je sastanak završen ili otkazan.";
                this.lblNapomenaGlasanja.ForeColor = Color.Firebrick;
            }
            else
            {
                this.lblNapomenaGlasanja.Text = "Glasanje je otvoreno. Svoj glas možete uneti ili izmeniti dok se sastanak ne završi.";
                this.lblNapomenaGlasanja.ForeColor = Color.DarkSlateGray;
            }
        }

        protected void DdlOdluka_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.PrikaziGlasove();
        }

        protected void BtnGlasaj_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(this.ddlOdluka.SelectedValue))
            {
                this.PrikaziPoruku("Morate izabrati odluku.", false);
            }
            else
            {
                bool uspesnoParsiranjeId = int.TryParse(this.ddlOdluka.SelectedValue, out int idOdluka);

                if (uspesnoParsiranjeId == false)
                {
                    this.PrikaziPoruku("Izabrana odluka nije ispravna.", false);
                }
                else
                {
                    int idKorisnik = this.DajIdPrijavljenogKorisnika();
                    DateTime datumGlasanja = DateTime.Now;
                    GlasLogika glasLogika = new GlasLogika(this.DajStringKonekcije());

                    if (glasLogika.DaLiJeGlasanjeZakljucano(idOdluka))
                    {
                        this.PrikaziPoruku("Glasanje je zaključano i više nije moguće menjati glas.", false);
                        this.PrikaziGlasove();
                    }
                    else
                    {
                        bool postojiGlas = glasLogika.DajGlasKorisnikaZaOdluku(idOdluka, idKorisnik, out int idGlas, out string tipPostojecegGlasa);

                        if (postojiGlas == true)
                        {
                            bool uspeh = glasLogika.IzmeniGlas(idGlas, this.ddlTipGlasa.SelectedValue, datumGlasanja, idOdluka, idKorisnik);

                            if (uspeh == true)
                            {
                                this.EvidentirajAktivnost("Glas", idOdluka, "Izmenjen", "Stanar je izmenio glas za odluku.");

                                if (string.Equals(tipPostojecegGlasa, this.ddlTipGlasa.SelectedValue, StringComparison.OrdinalIgnoreCase))
                                {
                                    this.PrikaziPoruku("Vaš glas je potvrđen.", true);
                                }
                                else
                                {
                                    this.PrikaziPoruku("Vaš glas je uspešno izmenjen (prethodno: " + tipPostojecegGlasa + ").", true);
                                }

                                this.PrikaziGlasove();
                            }
                            else
                            {
                                this.PrikaziPoruku("Izmena glasa nije uspela.", false);
                            }
                        }
                        else
                        {
                            bool uspeh = glasLogika.DodajNoviGlas(this.ddlTipGlasa.SelectedValue, datumGlasanja, idOdluka, idKorisnik);

                            if (uspeh == true)
                            {
                                this.EvidentirajAktivnost("Glas", idOdluka, "Dodat", "Stanar je glasao o odluci.");
                                this.PrikaziPoruku("Vaš glas je uspešno zabeležen.", true);
                                this.PrikaziGlasove();
                            }
                            else
                            {
                                this.PrikaziPoruku("Glasanje nije uspelo.", false);
                            }
                        }
                    }
                }
            }
        }

        private void PrikaziMojGlas(GlasLogika glasLogika, int idOdluka)
        {
            int idKorisnik = this.DajIdPrijavljenogKorisnika();
            bool postoji = glasLogika.DajGlasKorisnikaZaOdluku(idOdluka, idKorisnik, out int idGlas, out string tipGlasa);

            if (postoji == true)
            {
                this.hfIDGlas.Value = idGlas.ToString();

                if (this.ddlTipGlasa.Items.FindByValue(tipGlasa) != null)
                {
                    this.ddlTipGlasa.SelectedValue = tipGlasa;
                }
                else if (this.ddlTipGlasa.Items.Count > 0)
                {
                    this.ddlTipGlasa.SelectedIndex = 0;
                }

                string tekstGlasa = this.ddlTipGlasa.SelectedItem == null ? tipGlasa : this.ddlTipGlasa.SelectedItem.Text;
                this.lblMojGlas.ForeColor = Color.DarkSlateGray;
                this.lblMojGlas.Text = "Vaš prethodni glas: " + tekstGlasa + " (možete ga izmeniti dok je glasanje otvoreno).";
                this.lblMojGlas.Visible = true;
                this.btnGlasaj.Text = "Izmeni glas";
            }
            else
            {
                this.hfIDGlas.Value = string.Empty;
                this.lblMojGlas.ForeColor = Color.DimGray;
                this.lblMojGlas.Text = "Nemate zabeležen glas za ovu odluku.";
                this.lblMojGlas.Visible = true;
                this.btnGlasaj.Text = "Glasaj";
            }
        }

        private void PrikaziRezimePrazno()
        {
            this.lblZa.Text = "-";
            this.lblZaPct.Text = string.Empty;
            this.lblProtiv.Text = "-";
            this.lblProtivPct.Text = string.Empty;
            this.lblUzdrzan.Text = "-";
            this.lblUzdrzanPct.Text = string.Empty;
            this.lblBrojGlasova.Text = "-";
            this.lblMinimalniBrojGlasova.Text = "-";
            this.lblStatus.Text = string.Empty;
            this.lblStatus.CssClass = "status-value";
            this.lblZakljucak.Text = string.Empty;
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

        private int DajIdPrijavljenogKorisnika()
        {
            return SesijaKorisnikaPomocnik.DajIdKorisnika(this);
        }
    }
}
