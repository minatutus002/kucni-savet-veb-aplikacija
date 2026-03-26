using System.Collections.Generic;

namespace KlasePodataka
{
    public class TackaDnevnogRedaListaKlasa
    {
        public List<TackaDnevnogRedaKlasa> ListaTacaka { get; set; }

        public TackaDnevnogRedaListaKlasa()
        {
            this.ListaTacaka = new List<TackaDnevnogRedaKlasa>();
        }

        public void DodajElement(TackaDnevnogRedaKlasa element)
        {
            this.ListaTacaka.Add(element);
        }

        public void ObrisiElement(TackaDnevnogRedaKlasa element)
        {
            this.ListaTacaka.Remove(element);
        }
    }
}
