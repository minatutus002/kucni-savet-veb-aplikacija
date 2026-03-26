using System.Collections.Generic;

namespace KlasePodataka
{
    public class GlasListaKlasa
    {
        public List<GlasKlasa> ListaGlasova { get; set; }

        public GlasListaKlasa()
        {
            this.ListaGlasova = new List<GlasKlasa>();
        }

        public void DodajElement(GlasKlasa element)
        {
            this.ListaGlasova.Add(element);
        }

        public void ObrisiElement(GlasKlasa element)
        {
            this.ListaGlasova.Remove(element);
        }
    }
}
