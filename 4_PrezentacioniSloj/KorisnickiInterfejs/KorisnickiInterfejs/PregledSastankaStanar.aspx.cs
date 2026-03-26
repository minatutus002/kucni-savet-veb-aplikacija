using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web.UI;
using PrezentacionaLogika;
using PoslovnaLogika;

namespace KorisnickiInterfejs
{
    public partial class PregledSastanakaStanar : Page
    {
        // CRC: Javni pregled sastanaka; Saradjuje sa: SastanakLogika, konfiguracijom sistema.

        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.IsPostBack == false)
            {
                this.PrikaziSastanke(string.Empty, null, null);
            }
        }

        private string DajStringKonekcije()
        {
            return ConfigurationManager.ConnectionStrings["KucniSavetDB"].ConnectionString;
        }

        private FormaPregledSastanakaKlasa DajFormu()
        {
            return new FormaPregledSastanakaKlasa();
        }

        private DateTime? DajDatum(string tekstDatuma)
        {
            return this.DajFormu().DajDatum(tekstDatuma);
        }

        private void PrikaziSastanke(string tekstFiltera, DateTime? datumOd, DateTime? datumDo)
        {
            DataTable tabela = this.DajFormu().DajSastankeZaPrikaz(this.DajStringKonekcije(), tekstFiltera, datumOd, datumDo);
            this.gvSastanci.DataSource = tabela;
            this.gvSastanci.DataBind();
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
    }
}
