using System.Collections.Generic;

namespace KlasePodataka
{
    public class ZgradaListaKlasa
    {
        public List<ZgradaKlasa> ListaZgrada { get; set; }

        public ZgradaListaKlasa()
        {
            this.ListaZgrada = new List<ZgradaKlasa>();
        }

        public void DodajElement(ZgradaKlasa element)
        {
            this.ListaZgrada.Add(element);
        }

        public void ObrisiElement(ZgradaKlasa element)
        {
            this.ListaZgrada.Remove(element);
        }
    }
}
