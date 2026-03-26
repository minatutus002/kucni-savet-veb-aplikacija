using System;
using PrezentacionaLogika;

namespace KorisnickiInterfejs
{
    public partial class Odjava : System.Web.UI.Page
    {
        // CRC: Stranica za odjavu korisnika; Saradjuje sa: sesijom aplikacije.

        protected void Page_Load(object sender, EventArgs e)
        {
            // Namena: Odjava i preusmeravanje na prijavu.
            SesijaKorisnikaPomocnik.Odjavi(this);
            this.Response.Redirect("Login.aspx");
        }
    }
}


