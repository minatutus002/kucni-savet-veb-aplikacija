using System;
using System.Configuration;
using System.Drawing;
using KlasePodataka;
using PoslovnaLogika;
using PrezentacionaLogika;

namespace KorisnickiInterfejs
{
    public partial class Login : System.Web.UI.Page
    {
        // CRC: Stranica za prijavu; Saradjuje sa: KorisnikLogika, konfiguracijom sistema.

        protected void BtnPrijava_Click(object sender, EventArgs e)
        {
            // Namena: Prijava korisnika na sistem.
            string stringKonekcije = ConfigurationManager.ConnectionStrings["KucniSavetDB"].ConnectionString;
            FormaLoginKlasa formaLogin = new FormaLoginKlasa();
            KorisnikKlasa korisnik = formaLogin.PrijaviKorisnika(stringKonekcije, this.txtKorisnickoIme.Text, this.txtSifra.Text);

            if (korisnik != null)
            {
                SesijaKorisnikaPomocnik.SacuvajPrijavu(this, korisnik);
                this.Response.Redirect(formaLogin.DajCiljnuStranicu(korisnik));
            }
            else
            {
                this.lblPoruka.ForeColor = Color.Red;
                this.lblPoruka.Text = "Pogrešno korisničko ime ili šifra.";
            }
        }
    }
}

