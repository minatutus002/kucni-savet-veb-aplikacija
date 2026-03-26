namespace KlasePodataka
{
    public class KorisnikKlasa
    {
        // CRC: Model korisnika; Saradjuje sa: KorisnikLogika, SPKorisnikDBKlasa.
        public int IDKorisnik { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public string KorisnickoIme { get; set; }
        public string Sifra { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string Uloga { get; set; }
        public int IDStan { get; set; }
    }
}
