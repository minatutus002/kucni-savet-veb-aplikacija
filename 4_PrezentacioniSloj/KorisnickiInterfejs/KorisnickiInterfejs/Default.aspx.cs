using System;

namespace KorisnickiInterfejs
{
    public partial class DefaultPage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Global.ProveriKonekcijuDoBaze())
            {
                this.lblStatusKonekcije.Text = "Konekcija sa bazom podataka je uspešno uspostavljena.";
            }
            else
            {
                this.lblStatusKonekcije.Text = "Konekcija sa bazom podataka nije dostupna.";
            }
        }
    }
}
