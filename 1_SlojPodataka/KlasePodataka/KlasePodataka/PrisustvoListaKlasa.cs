using System.Collections.Generic;

namespace KlasePodataka
{
    public class PrisustvoListaKlasa
    {
        public List<PrisustvoKlasa> ListaPrisustava { get; set; }

        public PrisustvoListaKlasa()
        {
            this.ListaPrisustava = new List<PrisustvoKlasa>();
        }

        public void DodajElement(PrisustvoKlasa element)
        {
            this.ListaPrisustava.Add(element);
        }

        public void ObrisiElement(PrisustvoKlasa element)
        {
            this.ListaPrisustava.Remove(element);
        }
    }
}
