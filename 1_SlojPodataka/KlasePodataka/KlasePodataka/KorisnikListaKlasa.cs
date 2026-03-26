using System.Collections.Generic;

namespace KlasePodataka
{
    public class KorisnikListaKlasa
    {
        public List<KorisnikKlasa> ListaKorisnika { get; set; }

        public KorisnikListaKlasa()
        {
            this.ListaKorisnika = new List<KorisnikKlasa>();
        }

        public void DodajElement(KorisnikKlasa element)
        {
            this.ListaKorisnika.Add(element);
        }

        public void ObrisiElement(KorisnikKlasa element)
        {
            this.ListaKorisnika.Remove(element);
        }
    }
}
