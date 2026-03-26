using System.Collections.Generic;

namespace KlasePodataka
{
    public class StanListaKlasa
    {
        public List<StanKlasa> ListaStanova { get; set; }

        public StanListaKlasa()
        {
            this.ListaStanova = new List<StanKlasa>();
        }

        public void DodajElement(StanKlasa element)
        {
            this.ListaStanova.Add(element);
        }

        public void ObrisiElement(StanKlasa element)
        {
            this.ListaStanova.Remove(element);
        }
    }
}
