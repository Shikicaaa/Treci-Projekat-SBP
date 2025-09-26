using Klinika;
using KlinikaLibrary.DTOs;
using KlinikaLibrary.Entiteti;
using NHibernate;
using NHibernate.Linq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace KlinikaLibrary
{
    public class DataProvider
    {
        public static void DodajAdministratora(AdministratorDetailed admin)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        AdministrativnoOsoblje administrator = new AdministrativnoOsoblje()
                        {
                            JMBG = admin.JMBG,
                            Ime = admin.Ime,
                            Prezime = admin.Prezime,
                            DatumRodjenja = admin.DatumRodjenja,
                            Adresa = admin.Adresa,
                            KontaktTelefon = admin.KontaktTelefon,
                            Email = admin.Email,
                            DatumZaposlenja = admin.DatumZaposlenja,
                            Tip = "Administracija"
                        };
                        s.Save(administrator);
                        t.Commit();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static List<UslugaView> VratiSveUsluge()
        {
            var uslugeView = new List<UslugaView>();
            try
            {
                using (ISession session = DataLayer.GetSession())
                {
                    var usluge = session.Query<Usluga>().ToList();
                    foreach (var usluga in usluge)
                    {
                        uslugeView.Add(new UslugaView(usluga.UslugaID, usluga.Naziv, usluga.Cena));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
            return uslugeView;
        }

        public static void DodajLaboranta(LaborantDetailed laborant)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        Laborant novLaborant = new Laborant()
                        {
                            JMBG = laborant.JMBG,
                            Ime = laborant.Ime,
                            Prezime = laborant.Prezime,
                            DatumRodjenja = laborant.DatumRodjenja,
                            Adresa = laborant.Adresa,
                            KontaktTelefon = laborant.KontaktTelefon,
                            Email = laborant.Email,
                            DatumZaposlenja = laborant.DatumZaposlenja,
                            Tip = "Laborant"
                        };
                        s.Save(novLaborant);
                        t.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        public static void DodajMedicinskuSestru(MedicinskaSestraDetailed sestra)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        MedicinskaSestra novaSestra = new MedicinskaSestra()
                        {
                            JMBG = sestra.JMBG,
                            Ime = sestra.Ime,
                            Prezime = sestra.Prezime,
                            DatumRodjenja = sestra.DatumRodjenja,
                            Adresa = sestra.Adresa,
                            KontaktTelefon = sestra.KontaktTelefon,
                            Email = sestra.Email,
                            DatumZaposlenja = sestra.DatumZaposlenja,
                            Tip = "MedicinskaSestra"
                        };
                        s.Save(novaSestra);
                        t.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        public static void DodajLekara(LekarDetailed lekar)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        Lekar noviLekar = new Lekar()
                        {
                            JMBG = lekar.JMBG,
                            Ime = lekar.Ime,
                            Prezime = lekar.Prezime,
                            DatumRodjenja = lekar.DatumRodjenja,
                            Adresa = lekar.Adresa,
                            KontaktTelefon = lekar.KontaktTelefon,
                            Email = lekar.Email,
                            DatumZaposlenja = lekar.DatumZaposlenja,
                            Tip = "Lekar",
                            Specijalizacija = lekar.Specijalizacija,
                            BRLicence = lekar.BRLicence
                        };
                        s.Save(noviLekar);
                        t.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        public static List<ZaposleniView> VratiSveZaposlene()
        {
            var zaposleniView = new List<ZaposleniView>();
            try
            {
                using (ISession session = DataLayer.GetSession())
                {
                    IEnumerable<Zaposleni> zaposleni = from l in session.Query<Zaposleni>() select l;
                    foreach (var z in zaposleni)
                    {
                        zaposleniView.Add(new ZaposleniView(z.JMBG, z.Ime, z.Prezime, z.Tip));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
            return zaposleniView;
        }

        public static List<Lekar> VratiLekare()
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    return s.Query<Lekar>().Where(l => l.Tip == "Lekar").ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static PacijentDetailed VratiPacijenta(string brojKartona)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    Pacijent p = s.Get<Pacijent>(brojKartona);
                    if (p == null)
                    {
                        throw new Exception("Pacijent sa brojem kartona " + brojKartona + " nije pronadjen.");
                    }
                    return new PacijentDetailed(
                        p.BrojKartona, p.Ime, p.Prezime, p.Pol, p.Adresa, p.DatumRodjenja,
                        p.KontaktTelefon, p.Email, p.BrojRFZO, p.ImaRFZO,
                        (p.IzabraniLekar != null ? p.IzabraniLekar.JMBG : "Nema izabranog lekara")
                    );
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        public static void IzmeniKliniku(int klinikaId, string naziv, List<Odeljenje> odeljenja, List<Zaposleni> zaposleni, Lokacija l)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        KlinikaC klinikaZaIzmenu = s.Get<KlinikaC>(klinikaId);
                        if (klinikaZaIzmenu == null)
                        {
                            throw new Exception("Ne postoji klinika sa tim ID-jem");
                        }
                        klinikaZaIzmenu.Naziv = naziv;
                        klinikaZaIzmenu.Odeljenja.Clear();
                        foreach (var odeljenje in odeljenja)
                        {
                            var persistentOdeljenje = s.Merge(odeljenje);
                            klinikaZaIzmenu.Odeljenja.Add(persistentOdeljenje);
                        }
                        var persistentLokacija = s.Merge(l);
                        klinikaZaIzmenu.Lokacije.Clear();
                        klinikaZaIzmenu.Lokacije.Add(persistentLokacija);
                        t.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
        public static List<PacijentDetailed> VratiSvePacijente()
        {
            var pacijentiView = new List<PacijentDetailed>();
            try
            {
                using (ISession session = DataLayer.GetSession())
                {
                    IEnumerable<Pacijent> pacijenti = from p in session.Query<Pacijent>() select p;
                    foreach (var p in pacijenti)
                    {
                        pacijentiView.Add(new PacijentDetailed(p.BrojKartona, p.Ime, p.Prezime, p.Pol, p.Adresa, p.DatumRodjenja, p.KontaktTelefon, p.Email, p.BrojRFZO, p.ImaRFZO, (p.IzabraniLekar != null ? p.IzabraniLekar.JMBG : "Nema izabranog")));
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            return pacijentiView;
        }
        public static void DodajPacijenta(
            string brkart, string ime, string prezime,
            char pol, string adresa, DateTime datumrodj,
            string kontakttel, string email, string brojrfzo,
            char imarfzo, Lekar izabrani
        )
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        Pacijent noviPacijent = new Pacijent(brkart, ime, prezime, pol, adresa, datumrodj, kontakttel, email, brojrfzo, imarfzo, izabrani);
                        s.Save(noviPacijent);
                        t.Commit();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public static void ObrisiPacijenta(string brkart)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        Pacijent r = s.Query<Pacijent>().Where(p => p.BrojKartona == brkart).First();
                        s.Delete(r);
                        t.Commit();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public static Lekar GetLekar(string jmbg)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    Lekar lekar = s.Get<Lekar>(jmbg);
                    if (lekar == null)
                    {
                        throw new Exception("Lekar sa tim JMBG-om nije pronadjen.");
                    }
                    return lekar;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public static void IzmeniPacijenta(string brojKartona, string adresa, string kontakt, string email, Lekar l)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                using (ITransaction tx = s.BeginTransaction())
                {
                    Pacijent p = s.Get<Pacijent>(brojKartona);
                    if (p == null)
                    {
                        throw new Exception("Pacijent nije pronadjen.");
                    }
                    p.Adresa = string.IsNullOrEmpty(adresa) ? p.Adresa : adresa;
                    p.KontaktTelefon = string.IsNullOrEmpty(kontakt) ? p.KontaktTelefon : kontakt;
                    p.Email = string.IsNullOrEmpty(email) ? p.Email : email;
                    p.IzabraniLekar = l ?? p.IzabraniLekar;
                    s.Update(p);
                    tx.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public static void ObrisiZaposlenog(string jmbg)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        Zaposleni z = s.Load<Zaposleni>(jmbg);
                        s.Delete(z);
                        t.Commit();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public static List<RacunView> VratiSveRacune()
        {
            var racuniView = new List<RacunView>();
            try
            {
                using (ISession session = DataLayer.GetSession())
                {
                    IEnumerable<Racun> racuni = from r in session.Query<Racun>() select r;
                    foreach (var r in racuni)
                    {
                        racuniView.Add(new RacunView(r.RacunID, r.NacinPlacanja, r.IznosOsiguranja, r.IznosPacijent, r.Datum));
                    }
                }
            }
            catch (Exception) { throw; }
            return racuniView;
        }

        public static RacunDetailed VratiDetaljniRacun(int idRacuna)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    Racun racun = s.Get<Racun>(idRacuna);
                    if (racun == null) { throw new Exception("Racun nije nadjen"); }

                    IList<StavkaRacunaView> stavke = new List<StavkaRacunaView>();
                    foreach (StavkaRacuna stavka in racun.StavkaRacuna)
                    {
                        stavke.Add(new StavkaRacunaView(new UslugaView(stavka.Usluga.UslugaID, stavka.Usluga.Naziv, stavka.Usluga.Cena), racun.RacunID, stavka.Popust, stavka.Kolicina));
                    }
                    return new RacunDetailed(
                        racun.RacunID, racun.NacinPlacanja, racun.IznosOsiguranja, racun.IznosPacijent, racun.Datum,
                        new PacijentView(racun.Pacijent.BrojKartona, racun.Pacijent.Ime, racun.Pacijent.Prezime, racun.Pacijent.KontaktTelefon),
                        new LekarView(racun.Lekar.JMBG, racun.Lekar.Ime, racun.Lekar.Prezime, racun.Lekar.Tip, racun.Lekar.Specijalizacija, racun.Lekar.BRLicence),
                        stavke
                    );
                }
            }
            catch (Exception) { throw; }
        }

        public static void ObrisiRacun(int racunId)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (var t = s.BeginTransaction())
                    {
                        Racun r = s.Load<Racun>(racunId);
                        s.Delete(r);
                        t.Commit();
                    }
                }
            }
            catch (Exception) { throw; }
        }
        public static List<TerminDetailed> VratiTermine()
        {
            List<TerminDetailed> terminiView = new List<TerminDetailed>();
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    List<Termin> termini = s.Query<Termin>()
                                            .Fetch(t => t.Pacijent)
                                            .Fetch(t => t.Lekar)
                                            .Fetch(t => t.Odeljenje)
                                            .ToList();

                    foreach (var t in termini)
                    {
                        var terminDto = new TerminDetailed
                        {
                            TerminID = t.TerminID,
                            Status = t.Status,
                            Datum = t.Datum,
                            Pacijent = new PacijentDetailed(
                                t.Pacijent.BrojKartona, t.Pacijent.Ime, t.Pacijent.Prezime, t.Pacijent.Pol,
                                t.Pacijent.Adresa, t.Pacijent.DatumRodjenja, t.Pacijent.KontaktTelefon,
                                t.Pacijent.Email, t.Pacijent.BrojRFZO, t.Pacijent.ImaRFZO,
                                (t.Pacijent.IzabraniLekar != null ? t.Pacijent.IzabraniLekar.JMBG : null)
                            ),
                            Lekar = new LekarDetailed
                            {
                                JMBG = t.Lekar.JMBG,
                                Ime = t.Lekar.Ime,
                                Prezime = t.Lekar.Prezime,
                                Specijalizacija = t.Lekar.Specijalizacija
                            },
                            Odeljenje = new OdeljenjeDetailed
                            {
                                OdeljenjeID = t.Odeljenje.OdeljenjeID,
                                Naziv = t.Odeljenje.Naziv,
                                BrSobe = t.Odeljenje.BrSobe
                            }
                        };
                        terminiView.Add(terminDto);
                    }
                }
            }
            catch (Exception) { throw; }

            return terminiView;
        }

        public static void ZakaziTermin(Termin termin)
        {
            try
            {
                using (ISession session = DataLayer.GetSession())
                using (ITransaction tx = session.BeginTransaction())
                {
                    session.Save(termin);
                    tx.Commit();
                }
            }
            catch (Exception) { throw; }
        }

        public static void ObrisiTermin(int idTermina)
        {
            try
            {
                using (ISession session = DataLayer.GetSession())
                using (ITransaction tx = session.BeginTransaction())
                {
                    Termin t = session.Get<Termin>(idTermina);
                    if (t == null) throw new Exception("Termin nije pronadjen.");
                    session.Delete(t);
                    tx.Commit();
                }
            }
            catch (Exception) { throw; }
        }
        public static void ObaviPregled(int idTermina, Pregled p)
        {
            try
            {
                using (ISession session = DataLayer.GetSession())
                using (ITransaction tx = session.BeginTransaction())
                {
                    Termin termin = session.Query<Termin>().Where(t => t.TerminID == idTermina).FirstOrDefault();
                    if (termin == null) throw new Exception("Termin nije pronadjen.");

                    termin.Status = "Realizovan";
                    p.Termin = termin;
                    session.SaveOrUpdate(p);
                    tx.Commit();
                }
            }
            catch (Exception) { throw; }
        }

        public static void ObaviAnalizu(int idPregleda, LaboratorijskaAnaliza a)
        {
            try
            {
                using (ISession session = DataLayer.GetSession())
                using (ITransaction tx = session.BeginTransaction())
                {
                    Pregled pregled = session.Query<Pregled>().Where(t => t.PregledID == idPregleda).FirstOrDefault();
                    if (pregled == null) throw new Exception("Pregled nije pronadjen.");

                    a.Pregled = pregled;
                    a.Lekar = pregled.Lekar;
                    a.Pacijent = pregled.Pacijent;
                    session.SaveOrUpdate(a);
                    tx.Commit();
                }
            }
            catch (Exception) { throw; }
        }
        public static List<OsiguravajucaKucaView> VratiOsiguravajuceKuce()
        {
            List<OsiguravajucaKucaView> listaKucaView = new List<OsiguravajucaKucaView>();
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    List<OsiguravajucaKuca> kuce = s.Query<OsiguravajucaKuca>()
                                            .Fetch(k => k.Polise)
                                            .ToList()
                                            .Distinct()
                                            .ToList();

                    foreach (var k in kuce)
                    {
                        var kucaView = new OsiguravajucaKucaView
                        {
                            BrojKuce = k.BrojKuce,
                            Naziv = k.Naziv,
                            Polise = new List<OsiguranjeView>()
                        };

                        foreach (var polisa in k.Polise)
                        {
                            kucaView.Polise.Add(new OsiguranjeView(polisa.brojPolice, polisa.DatumIsteka));
                        }

                        listaKucaView.Add(kucaView);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return listaKucaView;
        }

        public static void DodajOsiguranje(string naziv)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                using (ITransaction tx = s.BeginTransaction())
                {
                    OsiguravajucaKuca osiguranje = new OsiguravajucaKuca { Naziv = naziv };
                    s.Save(osiguranje);
                    tx.Commit();
                }
            }
            catch (Exception) { throw; }
        }

        public static List<Osiguranje> VratiOsiguranja(int broj_kuce)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    return s.Query<Osiguranje>()
                             .Where(p => p.Kuca.BrojKuce == broj_kuce)
                             .ToList();
                }
            }
            catch (Exception) { throw; }
        }
        public static Pacijent VratiP(string brojKartona)
        {
            try
            {
                using (ISession session = DataLayer.GetSession())
                {
                    Pacijent p = session.Get<Pacijent>(brojKartona);
                    if (p == null) throw new Exception("Pacijent nije pronadjen.");
                    return p;
                }
            }
            catch (Exception) { throw; }
        }

        public static Odeljenje VratiOdeljenjePoNazivu(string naziv)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    Odeljenje odeljenje = s.Query<Odeljenje>().Where(o => o.Naziv == naziv).FirstOrDefault();
                    if (odeljenje == null) throw new Exception("Odeljenje nije pronadjeno.");
                    return odeljenje;
                }
            }
            catch (Exception) { throw; }
        }
        public static void DodajPolisuPacijentu(string brojKartona, int kucaId, OsiguranjeView polisaDto)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    using (ITransaction t = s.BeginTransaction())
                    {
                        Pacijent p = s.Get<Pacijent>(brojKartona);
                        if (p == null)
                        {
                            throw new Exception($"Pacijent sa brojem kartona {brojKartona} nije pronadjen.");
                        }

                        OsiguravajucaKuca k = s.Get<OsiguravajucaKuca>(kucaId);
                        if (k == null)
                        {
                            throw new Exception($"Osiguravajuca kuca sa ID-jem {kucaId} nije pronadjena.");
                        }

                        Osiguranje novaPolisa = new Osiguranje
                        {
                            brojPolice = polisaDto.BrojPolice,
                            DatumIsteka = polisaDto.DatumIsteka,
                            Pacijent = p,
                            Kuca = k
                        };

                        s.Save(novaPolisa);
                        t.Commit();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public static List<PregledDetailed> VratiPregledePacijenta(string brojKartona)
        {
            List<PregledDetailed> preglediView = new List<PregledDetailed>();
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    List<Pregled> pregledi = s.Query<Pregled>()
                                              .Where(p => p.Termin != null && p.Termin.Pacijent != null && p.Termin.Pacijent.BrojKartona == brojKartona)
                                              .Fetch(p => p.Termin).ThenFetch(t => t.Lekar)
                                              .Fetch(p => p.Odeljenje)
                                              .ToList();

                    foreach (var p in pregledi)
                    {
                        preglediView.Add(new PregledDetailed
                        {
                            PregledID = p.PregledID,
                            Opis = p.Opis,
                            Dijagnoza = p.Dijagnoza,
                            Terapija = p.Terapija,
                            Lekar = p.Termin?.Lekar != null ? new LekarDetailed
                            {
                                JMBG = p.Termin.Lekar.JMBG,
                                Ime = p.Termin.Lekar.Ime,
                                Prezime = p.Termin.Lekar.Prezime
                            } : null!,
                            Odeljenje = p.Odeljenje != null ? new OdeljenjeDetailed
                            {
                                OdeljenjeID = p.Odeljenje.OdeljenjeID,
                                Naziv = p.Odeljenje.Naziv
                            } : null!,
                            Termin = p.Termin != null ? new TerminDetailed
                            {
                                TerminID = p.Termin.TerminID,
                                Datum = p.Termin.Datum
                            } : null!
                        });
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            return preglediView;
        }
    }
}