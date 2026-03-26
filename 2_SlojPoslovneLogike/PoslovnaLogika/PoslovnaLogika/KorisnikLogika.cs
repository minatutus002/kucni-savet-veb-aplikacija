using System;
using System.Collections.Generic;
using System.Data;
using KlaseMapiranja;
using KlasePodataka;

namespace PoslovnaLogika
{
    public class KorisnikLogika
    {
        // CRC: Poslovna pravila za korisnike; Saradjuje sa: SPKorisnikDBKlasa, SPGlasDBKlasa, KorisnikMapiranjeKlasa, XMLSifarnikKlasa.
        private readonly IKorisnikRepozitorijum korisnikDB;
        private readonly IGlasRepozitorijum glasDB;
        private readonly string stringKonekcije;

        public KorisnikLogika(string stringKonekcije)
            : this(stringKonekcije, null, null)
        {
            // Delegira inicijalizaciju na konstruktor sa eksplicitnim repozitorijumima.
        }

        public KorisnikLogika(string stringKonekcije, IKorisnikRepozitorijum korisnikRepozitorijum, IGlasRepozitorijum glasRepozitorijum)
        {
            // Namena: Inicijalizacija poslovne logike korisnika.
            this.stringKonekcije = stringKonekcije;
            this.korisnikDB = korisnikRepozitorijum ?? new SPKorisnikDBKlasa(stringKonekcije);
            this.glasDB = glasRepozitorijum ?? new SPGlasDBKlasa(stringKonekcije);
        }

        public DataTable DajSveKorisnike()
        {
            // Namena: Vraća sve korisnike.
            return this.korisnikDB.DajSveKorisnike();
        }

        public DataTable DajSveKorisnikeSaStanovima()
        {
            // Namena: Vraća korisnike preko pogleda sa podacima o stanu i zgradi.
            return this.korisnikDB.DajSveKorisnikeSaStanovima();
        }

        public List<KorisnikKlasa> DajSveKorisnikeKaoListu()
        {
            // Namena: Vraća sve korisnike kao listu objekata.
            KorisnikListaKlasa listaKorisnika = new KorisnikListaKlasa();

            foreach (KorisnikKlasa korisnik in KorisnikMapiranjeKlasa.MapirajTabelu(this.korisnikDB.DajSveKorisnike()))
            {
                listaKorisnika.DodajElement(korisnik);
            }

            return listaKorisnika.ListaKorisnika;
        }

        public DataTable DajStanareSaStanovima()
        {
            // Namena: Vraća samo stanare zajedno sa podacima o stanu.
            DataTable tabela = this.DajSveKorisnikeSaStanovima();

            if (tabela.Rows.Count == 0)
            {
                return tabela;
            }
            else
            {
                DataView prikaz = new DataView(tabela);
                prikaz.RowFilter = "Uloga = 'stanar'";
                return prikaz.ToTable();
            }
        }

        public List<SifarnikStavkaKlasa> DajUlogeKorisnika()
        {
            // Namena: Vraća uloge korisnika iz XML šifarnika.
            return XMLSifarnikKlasa.DajUlogeKorisnika();
        }

        public DataTable DajKorisnikaPoId(int idKorisnik)
        {
            // Namena: Vraća korisnika po ID-u.
            if (idKorisnik <= 0)
            {
                return new DataTable();
            }
            else
            {
                return this.korisnikDB.DajKorisnikaPoId(idKorisnik);
            }
        }

        public KorisnikKlasa DajKorisnikaPoIdKaoObjekat(int idKorisnik)
        {
            // Namena: Vraća korisnika po ID-u kao objekat.
            DataTable tabela = this.DajKorisnikaPoId(idKorisnik);
            return KorisnikMapiranjeKlasa.MapirajRed(MapiranjePomocnikKlasa.DajPrviRedIliNull(tabela));
        }

        public DataTable PrijaviKorisnika(string korisnickoIme, string sifra)
        {
            // Namena: Prijava korisnika po korisničkom imenu i šifri.
            if (string.IsNullOrWhiteSpace(korisnickoIme) || string.IsNullOrWhiteSpace(sifra))
            {
                return new DataTable();
            }
            else
            {
                return this.korisnikDB.DajKorisnikaPoKorisnickomImenuISifri(korisnickoIme, sifra);
            }
        }

        public KorisnikKlasa PrijaviKorisnikaKaoObjekat(string korisnickoIme, string sifra)
        {
            // Namena: Prijava korisnika koja vraća objekat umesto tabele.
            DataTable tabela = this.PrijaviKorisnika(korisnickoIme, sifra);
            return KorisnikMapiranjeKlasa.MapirajRed(MapiranjePomocnikKlasa.DajPrviRedIliNull(tabela));
        }

        public bool DodajNovogKorisnika(KorisnikKlasa korisnik)
        {
            // Namena: Dodaje novog korisnika uz validaciju.
            if (this.ValidirajKorisnika(korisnik) == false)
            {
                return false;
            }
            else
            {
                return this.korisnikDB.DodajNovogKorisnika(korisnik);
            }
        }

        public bool IzmeniKorisnika(KorisnikKlasa korisnik)
        {
            // Namena: Izmena korisnika uz validaciju.
            if (this.ValidirajKorisnika(korisnik) == false)
            {
                return false;
            }
            else
            {
                if (korisnik.IDKorisnik <= 0)
                {
                    return false;
                }
                else
                {
                    return this.korisnikDB.IzmeniKorisnika(korisnik);
                }
            }
        }

        public bool ObrisiKorisnika(int idKorisnik)
        {
            // Namena: Brisanje korisnika.
            if (idKorisnik <= 0)
            {
                return false;
            }
            else
            {
                if (this.KorisnikImaGlasove(idKorisnik))
                {
                    return false;
                }
                else
                {
                    return this.korisnikDB.ObrisiKorisnika(idKorisnik);
                }
            }
        }

        private bool ValidirajKorisnika(KorisnikKlasa korisnik)
        {
            // Namena: Poslovna validacija korisnika.
            if (korisnik == null)
            {
                return false;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(korisnik.Ime))
                {
                    return false;
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(korisnik.Prezime))
                    {
                        return false;
                    }
                    else
                    {
                        if (string.IsNullOrWhiteSpace(korisnik.KorisnickoIme))
                        {
                            return false;
                        }
                        else
                        {
                            if (string.IsNullOrWhiteSpace(korisnik.Sifra))
                            {
                                return false;
                            }
                            else
                            {
                                if (string.IsNullOrWhiteSpace(korisnik.Telefon))
                                {
                                    return false;
                                }
                                else
                                {
                                    if (string.IsNullOrWhiteSpace(korisnik.Email))
                                    {
                                        return false;
                                    }
                                    else
                                    {
                                        if (XMLSifarnikKlasa.UlogaPostoji(korisnik.Uloga) == false)
                                        {
                                            return false;
                                        }
                                        else
                                        {
                                            if (korisnik.IDStan <= 0)
                                            {
                                                return false;
                                            }
                                            else
                                            {
                                                return true;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        public bool DodajNovogKorisnika(string ime, string prezime, string korisnickoIme, string sifra, string telefon, string email, string uloga, int idStan)
        {
            // Namena: Kreira korisnika iz parametara i dodaje ga.
            KorisnikKlasa korisnik = new KorisnikKlasa();
            korisnik.Ime = ime;
            korisnik.Prezime = prezime;
            korisnik.KorisnickoIme = korisnickoIme;
            korisnik.Sifra = sifra;
            korisnik.Telefon = telefon;
            korisnik.Email = email;
            korisnik.Uloga = uloga;
            korisnik.IDStan = idStan;

            return this.DodajNovogKorisnika(korisnik);
        }

        public bool IzmeniKorisnika(int idKorisnik, string ime, string prezime, string korisnickoIme, string sifra, string telefon, string email, string uloga, int idStan)
        {
            // Namena: Kreira korisnika iz parametara i menja ga.
            KorisnikKlasa korisnik = new KorisnikKlasa();
            korisnik.IDKorisnik = idKorisnik;
            korisnik.Ime = ime;
            korisnik.Prezime = prezime;
            korisnik.KorisnickoIme = korisnickoIme;
            korisnik.Sifra = sifra;
            korisnik.Telefon = telefon;
            korisnik.Email = email;
            korisnik.Uloga = uloga;
            korisnik.IDStan = idStan;

            return this.IzmeniKorisnika(korisnik);
        }

        public bool KorisnickoImePostoji(string korisnickoIme, int idKorisnik)
        {
            // Namena: Provera jedinstvenosti korisničkog imena.
            if (string.IsNullOrWhiteSpace(korisnickoIme))
            {
                return false;
            }
            else
            {
                return this.korisnikDB.KorisnickoImePostoji(korisnickoIme, idKorisnik);
            }
        }

        public bool KorisnikImaGlasove(int idKorisnik)
        {
            // Namena: Provera da li korisnik ima povezane glasove.
            if (idKorisnik <= 0)
            {
                return false;
            }
            else
            {
                return this.glasDB.DaLiKorisnikImaGlasove(idKorisnik);
            }
        }

        public int DajBrojStanara()
        {
            // Namena: Vraća ukupan broj stanara.
            return this.korisnikDB.DajBrojKorisnikaPoUlozi("stanar");
        }
    }
}



