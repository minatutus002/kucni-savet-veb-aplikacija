using System;
using System.Collections.Generic;
using System.Data;
using KlaseMapiranja;
using KlasePodataka;

namespace PoslovnaLogika
{
    public class GlasLogika
    {
        // CRC: Poslovna pravila za glasove; Saradjuje sa: SPGlasDBKlasa, GlasMapiranjeKlasa, XMLSifarnikKlasa.
        private readonly IGlasRepozitorijum glasDB;
        private readonly string stringKonekcije;

        public GlasLogika(string stringKonekcije)
            : this(stringKonekcije, null)
        {
            // Delegira inicijalizaciju na konstruktor sa opcionalnim repozitorijumom.
        }

        public GlasLogika(string stringKonekcije, IGlasRepozitorijum glasRepozitorijum)
        {
            // Namena: Inicijalizacija poslovne logike glasova.
            this.stringKonekcije = stringKonekcije;
            this.glasDB = glasRepozitorijum ?? new SPGlasDBKlasa(stringKonekcije);
        }

        public DataTable DajSveGlasove()
        {
            // Namena: Vraća sve glasove.
            return this.glasDB.DajSveGlasove();
        }

        public List<GlasKlasa> DajSveGlasoveKaoListu()
        {
            // Namena: Vraća sve glasove kao listu objekata.
            GlasListaKlasa listaGlasova = new GlasListaKlasa();

            foreach (GlasKlasa glas in GlasMapiranjeKlasa.MapirajTabelu(this.glasDB.DajSveGlasove()))
            {
                listaGlasova.DodajElement(glas);
            }

            return listaGlasova.ListaGlasova;
        }

        public DataTable DajGlasoveZaOdluku(int idOdluka)
        {
            // Namena: Vraća glasove za odluku.
            if (idOdluka <= 0)
            {
                return new DataTable();
            }
            else
            {
                return this.glasDB.DajGlasoveZaOdluku(idOdluka);
            }
        }

        public List<GlasKlasa> DajGlasoveZaOdlukuKaoListu(int idOdluka)
        {
            // Namena: Vraća glasove za odluku kao listu objekata.
            GlasListaKlasa listaGlasova = new GlasListaKlasa();

            foreach (GlasKlasa glas in GlasMapiranjeKlasa.MapirajTabelu(this.DajGlasoveZaOdluku(idOdluka)))
            {
                listaGlasova.DodajElement(glas);
            }

            return listaGlasova.ListaGlasova;
        }

        public DataTable DajRezimeGlasanjaPoOdluci(int idOdluka)
        {
            // Namena: Vraća rezime glasanja za odluku preko pogleda.
            if (idOdluka <= 0)
            {
                return new DataTable();
            }
            else
            {
                return this.glasDB.DajRezimeGlasanjaPoOdluci(idOdluka);
            }
        }

        public List<SifarnikStavkaKlasa> DajTipoveGlasova()
        {
            // Namena: Vraća tipove glasova iz XML šifarnika.
            return XMLSifarnikKlasa.DajTipoveGlasova();
        }

        public bool DodajNoviGlas(GlasKlasa glas)
        {
            // Namena: Dodaje novi glas uz validaciju.
            if (this.ValidirajGlas(glas) == false)
            {
                return false;
            }
            else
            {
                return this.glasDB.DodajNoviGlas(glas);
            }
        }

        public bool IzmeniGlas(GlasKlasa glas)
        {
            // Namena: Izmena glasa uz validaciju.
            if (this.ValidirajGlas(glas) == false)
            {
                return false;
            }
            else
            {
                if (glas.IDGlas <= 0)
                {
                    return false;
                }
                else
                {
                    return this.glasDB.IzmeniGlas(glas);
                }
            }
        }

        public bool ObrisiGlas(int idGlas)
        {
            // Namena: Brisanje glasa.
            if (idGlas <= 0)
            {
                return false;
            }
            else
            {
                return this.glasDB.ObrisiGlas(idGlas);
            }
        }

        private bool ValidirajGlas(GlasKlasa glas)
        {
            // Namena: Poslovna validacija glasa.
            if (glas == null)
            {
                return false;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(glas.TipGlasa))
                {
                    return false;
                }
                else
                {
                    if (glas.DatumGlasanja == DateTime.MinValue)
                    {
                        return false;
                    }
                    else
                    {
                        if (glas.IDOdluka <= 0)
                        {
                            return false;
                        }
                        else
                        {
                            if (glas.IDKorisnik <= 0)
                            {
                                return false;
                            }
                            else
                            {
                                if (XMLSifarnikKlasa.TipGlasaPostoji(glas.TipGlasa) == false)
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

        public bool DodajNoviGlas(string tipGlasa, DateTime datumGlasanja, int idOdluka, int idKorisnik)
        {
            // Namena: Kreira glas iz parametara i dodaje ga.
            GlasKlasa glas = new GlasKlasa();
            glas.TipGlasa = tipGlasa;
            glas.DatumGlasanja = datumGlasanja;
            glas.IDOdluka = idOdluka;
            glas.IDKorisnik = idKorisnik;

            return this.DodajNoviGlas(glas);
        }

        public bool KorisnikJeVecGlasaoZaOdluku(int idOdluka, int idKorisnik)
        {
            // Namena: Provera da li je korisnik već glasao za odluku.
            if (idOdluka <= 0 || idKorisnik <= 0)
            {
                return false;
            }
            else
            {
                return this.glasDB.KorisnikJeVecGlasaoZaOdluku(idOdluka, idKorisnik);
            }
        }

        public bool DajGlasKorisnikaZaOdluku(int idOdluka, int idKorisnik, out int idGlas, out string tipGlasa)
        {
            // Namena: Daje glas korisnika za odluku ako postoji.
            idGlas = 0;
            tipGlasa = string.Empty;

            if (idOdluka <= 0 || idKorisnik <= 0)
            {
                return false;
            }
            else
            {
                List<GlasKlasa> glasovi = this.DajGlasoveZaOdlukuKaoListu(idOdluka);

                foreach (GlasKlasa glas in glasovi)
                {
                    if (glas.IDKorisnik == idKorisnik)
                    {
                        idGlas = glas.IDGlas;
                        tipGlasa = glas.TipGlasa;
                        return true;
                    }
                }

                return false;
            }
        }

        public bool IzmeniGlas(int idGlas, string tipGlasa, DateTime datumGlasanja, int idOdluka, int idKorisnik)
        {
            // Namena: Kreira glas iz parametara i menja ga.
            GlasKlasa glas = new GlasKlasa();
            glas.IDGlas = idGlas;
            glas.TipGlasa = tipGlasa;
            glas.DatumGlasanja = datumGlasanja;
            glas.IDOdluka = idOdluka;
            glas.IDKorisnik = idKorisnik;

            return this.IzmeniGlas(glas);
        }

        public bool DaLiJeGlasanjeZakljucano(int idOdluka)
        {
            // Namena: Provera da li je glasanje zaključano na osnovu statusa sastanka.
            if (idOdluka <= 0)
            {
                return true;
            }
            else
            {
                OdlukaLogika odlukaLogika = new OdlukaLogika(this.stringKonekcije);
                DataTable tabela = odlukaLogika.DajDetaljeOdlukePoId(idOdluka);

                if (tabela.Rows.Count == 0)
                {
                    return true;
                }
                else
                {
                    DataRow red = tabela.Rows[0];
                    int idSastanak = StatusPomocnikKlasa.DajCelobrojnuVrednost(red, "IDSastanak");
                    DateTime datumVremeSastanka = red["DatumVremeSastanka"] == DBNull.Value ? DateTime.MinValue : (DateTime)red["DatumVremeSastanka"];
                    IstorijaAktivnostiLogika istorijaLogika = new IstorijaAktivnostiLogika(this.stringKonekcije);
                    bool otkazan = istorijaLogika.DaLiJeSastanakOtkazan(idSastanak);
                    return StatusPomocnikKlasa.DaLiJeGlasanjeZakljucano(datumVremeSastanka, otkazan);
                }
            }
        }
    }
}




