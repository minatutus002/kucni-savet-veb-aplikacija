using System.Collections.Generic;

namespace KlasePodataka
{
    public class OdlukaListaKlasa
    {
        public List<OdlukaKlasa> ListaOdluka { get; set; }

        public OdlukaListaKlasa()
        {
            this.ListaOdluka = new List<OdlukaKlasa>();
        }

        public void DodajElement(OdlukaKlasa element)
        {
            this.ListaOdluka.Add(element);
        }

        public void ObrisiElement(OdlukaKlasa element)
        {
            this.ListaOdluka.Remove(element);
        }
    }
}
