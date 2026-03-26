namespace KlasePodataka
{
    public class TackaDnevnogRedaKlasa
    {
        // CRC: Model tacke dnevnog reda; Saradjuje sa: TackaDnevnogRedaLogika, SPTackaDnevnogRedaDBKlasa.
        public int IDTacka { get; set; }
        public string Naziv { get; set; }
        public string Opis { get; set; }
        public int RedniBroj { get; set; }
        public int IDSastanak { get; set; }
    }
}
