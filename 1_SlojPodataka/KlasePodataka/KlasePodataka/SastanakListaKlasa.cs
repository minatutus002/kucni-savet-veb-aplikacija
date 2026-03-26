using System.Collections.Generic;

namespace KlasePodataka
{
    public class SastanakListaKlasa
    {
        public List<SastanakKlasa> ListaSastanaka { get; set; }

        public SastanakListaKlasa()
        {
            this.ListaSastanaka = new List<SastanakKlasa>();
        }

        public void DodajElement(SastanakKlasa element)
        {
            this.ListaSastanaka.Add(element);
        }

        public void ObrisiElement(SastanakKlasa element)
        {
            this.ListaSastanaka.Remove(element);
        }
    }
}
