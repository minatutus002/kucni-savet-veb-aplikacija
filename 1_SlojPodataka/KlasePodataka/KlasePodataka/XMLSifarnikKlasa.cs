using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;

namespace KlasePodataka
{
    public static class XMLSifarnikKlasa
    {
        private const string NazivDatotekeTipoviGlasova = "TipoviGlasova.xml";
        private const string NazivDatotekeUlogeKorisnika = "UlogeKorisnika.xml";
        private const string ResursTipoviGlasova = "KlasePodataka.XML.TipoviGlasova.xml";
        private const string ResursUlogeKorisnika = "KlasePodataka.XML.UlogeKorisnika.xml";

        public static List<SifarnikStavkaKlasa> DajTipoveGlasova()
        {
            // Namena: Vraća tipove glasova iz XML šifarnika.
            return UcitajStavke(NazivDatotekeTipoviGlasova, ResursTipoviGlasova);
        }

        public static List<SifarnikStavkaKlasa> DajUlogeKorisnika()
        {
            // Namena: Vraća uloge korisnika iz XML šifarnika.
            return UcitajStavke(NazivDatotekeUlogeKorisnika, ResursUlogeKorisnika);
        }

        public static bool SacuvajTipoveGlasova(IEnumerable<SifarnikStavkaKlasa> stavke)
        {
            // Namena: Snima tipove glasova u XML datoteku.
            return SacuvajStavke(NazivDatotekeTipoviGlasova, "Tipovi glasova", stavke);
        }

        public static bool SacuvajUlogeKorisnika(IEnumerable<SifarnikStavkaKlasa> stavke)
        {
            // Namena: Snima uloge korisnika u XML datoteku.
            return SacuvajStavke(NazivDatotekeUlogeKorisnika, "Uloge korisnika", stavke);
        }

        public static bool TipGlasaPostoji(string tipGlasa)
        {
            // Namena: Provera da li tip glasa postoji u XML šifarniku.
            return StavkaPostoji(thisStavke: DajTipoveGlasova(), vrednost: tipGlasa);
        }

        public static bool UlogaPostoji(string uloga)
        {
            // Namena: Provera da li uloga postoji u XML šifarniku.
            return StavkaPostoji(thisStavke: DajUlogeKorisnika(), vrednost: uloga);
        }

        private static List<SifarnikStavkaKlasa> UcitajStavke(string nazivDatoteke, string nazivResursa)
        {
            // Namena: Učitavanje stavki iz fizičke XML datoteke ili ugrađenog resursa.
            string putanjaDatoteke = DajPutanjuDatoteke(nazivDatoteke);

            if (string.IsNullOrWhiteSpace(putanjaDatoteke) == false && File.Exists(putanjaDatoteke))
            {
                XDocument xmlDokument = XDocument.Load(putanjaDatoteke);
                return MapirajStavke(xmlDokument);
            }
            else
            {
                using (Stream tok = DajTokResursa(nazivResursa))
                {
                    XDocument xmlDokument = XDocument.Load(tok);
                    return MapirajStavke(xmlDokument);
                }
            }
        }

        private static bool SacuvajStavke(string nazivDatoteke, string nazivSifarnika, IEnumerable<SifarnikStavkaKlasa> stavke)
        {
            // Namena: Upis stavki u fizičku XML datoteku.
            try
            {
                List<SifarnikStavkaKlasa> ocisceneStavke = NormalizujStavke(stavke);
                string putanjaDatoteke = DajPutanjuDatoteke(nazivDatoteke);

                if (string.IsNullOrWhiteSpace(putanjaDatoteke))
                {
                    putanjaDatoteke = KreirajPodrazumevanuPutanju(nazivDatoteke);
                }
                else
                {
                    // Namena: Datoteka već ima poznatu fizičku lokaciju.
                }

                string direktorijum = Path.GetDirectoryName(putanjaDatoteke);

                if (string.IsNullOrWhiteSpace(direktorijum) == false && Directory.Exists(direktorijum) == false)
                {
                    Directory.CreateDirectory(direktorijum);
                }
                else
                {
                    // Namena: Direktorijum već postoji.
                }

                XDocument dokument = new XDocument(
                    new XDeclaration("1.0", "utf-8", null),
                    new XElement(
                        "sifarnik",
                        new XAttribute("naziv", nazivSifarnika),
                        ocisceneStavke.Select(stavka =>
                            new XElement(
                                "stavka",
                                new XAttribute("vrednost", stavka.Vrednost),
                                new XAttribute("tekst", stavka.Tekst)
                            ))
                    )
                );

                dokument.Save(putanjaDatoteke);
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine(ex.ToString());
                return false;
            }
        }

        private static List<SifarnikStavkaKlasa> MapirajStavke(XDocument xmlDokument)
        {
            // Namena: Pretvaranje XML dokumenata u listu stavki šifarnika.
            XElement koren = xmlDokument.Root;

            if (koren == null)
            {
                return new List<SifarnikStavkaKlasa>();
            }
            else
            {
                return koren
                    .Elements("stavka")
                    .Select(stavka => new SifarnikStavkaKlasa
                    {
                        Vrednost = ((string)stavka.Attribute("vrednost") ?? string.Empty).Trim(),
                        Tekst = ((string)stavka.Attribute("tekst") ?? string.Empty).Trim()
                    })
                    .Where(stavka => string.IsNullOrWhiteSpace(stavka.Vrednost) == false)
                    .Select(stavka =>
                    {
                        if (string.IsNullOrWhiteSpace(stavka.Tekst))
                        {
                            stavka.Tekst = stavka.Vrednost;
                        }
                        else
                        {
                            // Namena: Tekst je već definisan.
                        }

                        return stavka;
                    })
                    .ToList();
            }
        }

        private static List<SifarnikStavkaKlasa> NormalizujStavke(IEnumerable<SifarnikStavkaKlasa> stavke)
        {
            // Namena: Čišćenje i uklanjanje duplikata pre snimanja.
            if (stavke == null)
            {
                return new List<SifarnikStavkaKlasa>();
            }
            else
            {
                return stavke
                    .Where(stavka => stavka != null)
                    .Select(stavka => new SifarnikStavkaKlasa
                    {
                        Vrednost = (stavka.Vrednost ?? string.Empty).Trim(),
                        Tekst = string.IsNullOrWhiteSpace(stavka.Tekst) ? (stavka.Vrednost ?? string.Empty).Trim() : stavka.Tekst.Trim()
                    })
                    .Where(stavka => string.IsNullOrWhiteSpace(stavka.Vrednost) == false)
                    .GroupBy(stavka => stavka.Vrednost, StringComparer.OrdinalIgnoreCase)
                    .Select(grupa => grupa.First())
                    .OrderBy(stavka => stavka.Tekst)
                    .ToList();
            }
        }

        private static string DajPutanjuDatoteke(string nazivDatoteke)
        {
            // Namena: Pronalaženje fizičke putanje XML šifarnika u okviru rešenja ili web aplikacije.
            string trenutnaPutanja = AppDomain.CurrentDomain.BaseDirectory;

            for (int nivo = 0; nivo < 8 && string.IsNullOrWhiteSpace(trenutnaPutanja) == false; nivo++)
            {
                string putanjaResenja = Path.Combine(trenutnaPutanja, "1_SlojPodataka", "XML", nazivDatoteke);

                if (File.Exists(putanjaResenja))
                {
                    return putanjaResenja;
                }
                else
                {
                    string putanjaAplikacije = Path.Combine(trenutnaPutanja, "XML", nazivDatoteke);

                    if (File.Exists(putanjaAplikacije))
                    {
                        return putanjaAplikacije;
                    }
                    else
                    {
                        DirectoryInfo roditelj = Directory.GetParent(trenutnaPutanja);
                        trenutnaPutanja = roditelj == null ? string.Empty : roditelj.FullName;
                    }
                }
            }

            return string.Empty;
        }

        private static string KreirajPodrazumevanuPutanju(string nazivDatoteke)
        {
            // Namena: Kreira podrazumevanu lokaciju u web aplikaciji kada šifarnik još ne postoji.
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "XML", nazivDatoteke);
        }

        private static Stream DajTokResursa(string nazivResursa)
        {
            // Namena: Čitanje toka ugrađenog XML resursa.
            Assembly assembly = typeof(XMLSifarnikKlasa).Assembly;
            Stream tok = assembly.GetManifestResourceStream(nazivResursa);

            if (tok == null)
            {
                throw new InvalidOperationException("XML resurs nije pronađen: " + nazivResursa);
            }
            else
            {
                return tok;
            }
        }

        private static bool StavkaPostoji(IEnumerable<SifarnikStavkaKlasa> thisStavke, string vrednost)
        {
            // Namena: Provera da li šifarnik sadrži traženu vrednost.
            if (string.IsNullOrWhiteSpace(vrednost))
            {
                return false;
            }
            else
            {
                return thisStavke.Any(stavka => string.Equals(stavka.Vrednost, vrednost.Trim(), StringComparison.OrdinalIgnoreCase));
            }
        }
    }
}
