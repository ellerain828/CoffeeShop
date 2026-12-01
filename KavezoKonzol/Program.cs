using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

namespace KAVEZO
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Kavek> kavek = new List<Kavek>();
            foreach (var sor in File.ReadAllLines("kavek.txt"))
            {
                kavek.Add(new Kavek(sor));
            }

            bool fut = true;
            while (fut)
            {
                Console.WriteLine();
                Console.WriteLine("==== KÁVÉZÓ - KÁVÉNYILVÁNTARTÁS ====");
                Console.WriteLine("1 - Összes kávé listázása");
                Console.WriteLine("2 - Keresés (név / eredet / ízjegy)");
                Console.WriteLine("3 - Szűrés típus szerint");
                Console.WriteLine("4 - Új kávé felvétele");
                Console.WriteLine("5 - Kávé árának módosítása");
                Console.WriteLine("6 - Kávé törlése");
                Console.WriteLine("7 - Statisztika");
                Console.WriteLine("0 - Mentés és kilépés");
                Console.Write("Választás: ");
                int valasz = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine();

                switch (valasz)
                {
                    case 1:
                    {
                        foreach (var kave in kavek)
                        {
                            Console.WriteLine($"{kavek.IndexOf(kave) + 1}. {kave.Leiras}");
                        }
                        break;
                    }
                    case 2:
                    {
                        Console.Write("Keresés (név/eredet/ízjegy): ");
                        string keres = Console.ReadLine().ToUpper();

                        bool volt = false;
                        foreach (var kave in kavek.Where(k => k.nev.ToUpper().Contains(keres) ||
                                                              k.eredet.ToUpper().Contains(keres) ||
                                                              k.izjegyek.Any(i => i.ToUpper().Contains(keres))))
                        {
                            volt = true;
                            Console.WriteLine($"{kavek.IndexOf(kave) + 1}. {kave.Leiras}");
                        }
                        if (!volt)
                        {
                            Console.WriteLine("Nincs találat.");
                        }
                        break;
                    }
                    case 3:
                    {
                        Console.WriteLine("Elérhető típusok: " + string.Join(", ", kavek.Select(k => k.tipus).Distinct()));
                        Console.Write("Adjon meg típust: ");
                        string bekertTipus = Console.ReadLine().ToUpper();

                        bool volt = false;
                        foreach (var kave in kavek.Where(k => k.tipus.ToUpper() == bekertTipus))
                        {
                            volt = true;
                            Console.WriteLine($"{kavek.IndexOf(kave) + 1}. {kave.Leiras}");
                        }
                        if (!volt)
                        {
                            Console.WriteLine("Nincs ilyen típusú kávé.");
                        }
                        break;
                    }
                    case 4:
                    {
                        Console.Write("Név: ");
                        string ujNev = Console.ReadLine().Replace(";", ",");
                        Console.Write("Típus (pl. Espresso, Latte): ");
                        string ujTipus = Console.ReadLine().Replace(";", ",");
                        Console.Write("Eredet: ");
                        string ujEredet = Console.ReadLine().Replace(";", ",");
                        Console.Write("Pörkölés (Világos / Közepes / Sötét): ");
                        string ujPorkoles = Console.ReadLine().Replace(";", ",");
                        Console.Write("Intenzitás (1-5): ");
                        int ujIntenzitas = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Savasság (1-5): ");
                        int ujSavassag = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Édesség (1-5): ");
                        int ujEdesseg = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Keserűség (1-5): ");
                        int ujKeseruseg = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Ízjegyek (vesszővel elválasztva): ");
                        string ujIzek = Console.ReadLine().Replace(";", ",").Replace(", ", ",");
                        Console.Write("Ár (Ft): ");
                        int ujAr = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Tejes? (1 - igen, 0 - nem): ");
                        int ujTejes = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Koffeinmentes? (1 - igen, 0 - nem): ");
                        int ujKoffeinmentes = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Elérhető? (1 - igen, 0 - nem): ");
                        int ujElerheto = Convert.ToInt32(Console.ReadLine());

                        string ujSor = $"{ujNev};{ujTipus};{ujEredet};{ujPorkoles};{ujIntenzitas};{ujSavassag};{ujEdesseg};{ujKeseruseg};" +
                                       $"{ujIzek};{ujAr};{ujTejes};{ujKoffeinmentes};{ujElerheto}";
                        kavek.Add(new Kavek(ujSor));
                        Console.WriteLine($"'{ujNev}' felvéve.");
                        break;
                    }
                    case 5:
                    {
                        foreach (var kave in kavek)
                        {
                            Console.WriteLine($"{kavek.IndexOf(kave) + 1}. {kave.nev}: {kave.ar} Ft");
                        }
                        Console.Write("Adja meg a kávé sorszámát: ");
                        int sorszam = Convert.ToInt32(Console.ReadLine());
                        if (sorszam < 1 || sorszam > kavek.Count)
                        {
                            Console.WriteLine("Nincs ilyen sorszám.");
                            break;
                        }
                        Console.Write("Adja meg az új árat (Ft): ");
                        kavek[sorszam - 1].ArModositas(Convert.ToInt32(Console.ReadLine()));
                        Console.WriteLine("Ár módosítva.");
                        break;
                    }
                    case 6:
                    {
                        foreach (var kave in kavek)
                        {
                            Console.WriteLine($"{kavek.IndexOf(kave) + 1}. {kave.nev} ({kave.tipus})");
                        }
                        Console.Write("Adja meg a törlendő kávé sorszámát: ");
                        int sorszam = Convert.ToInt32(Console.ReadLine());
                        if (sorszam < 1 || sorszam > kavek.Count)
                        {
                            Console.WriteLine("Nincs ilyen sorszám.");
                            break;
                        }
                        Console.Write($"Biztosan törli: {kavek[sorszam - 1].nev}? (i/n): ");
                        if (Console.ReadLine().ToLower() == "i")
                        {
                            kavek.RemoveAt(sorszam - 1);
                            Console.WriteLine("Törölve.");
                        }
                        else
                        {
                            Console.WriteLine("Törlés megszakítva.");
                        }
                        break;
                    }
                    case 7:
                    {
                        if (kavek.Count == 0)
                        {
                            Console.WriteLine("Nincs adat.");
                            break;
                        }

                        Console.WriteLine($"Kávék száma: {kavek.Count}");
                        Console.WriteLine($"Elérhető kávék: {kavek.Count(k => k.elerheto == 1)}");
                        Console.WriteLine($"Koffeinmentes kávék: {kavek.Count(k => k.koffeinmentes == 1)}");
                        Console.WriteLine($"Tejes kávék: {kavek.Count(k => k.tejes == 1)}");
                        Console.WriteLine($"Átlagár: {kavek.Average(k => k.ar):F0} Ft");
                        Console.WriteLine($"Átlagos intenzitás: {kavek.Average(k => k.intenzitas):F1}");

                        var legdragabb = kavek.OrderByDescending(k => k.ar).First();
                        var legolcsobb = kavek.OrderBy(k => k.ar).First();
                        Console.WriteLine($"Legdrágább: {legdragabb.nev} ({legdragabb.ar} Ft)");
                        Console.WriteLine($"Legolcsóbb: {legolcsobb.nev} ({legolcsobb.ar} Ft)");

                        Console.WriteLine("Típusonként:");
                        foreach (var tipus in kavek.Select(k => k.tipus).Distinct())
                        {
                            var csoport = kavek.Where(k => k.tipus == tipus).ToList();
                            Console.WriteLine($"{tipus}: {csoport.Count} db, átlagár: {csoport.Average(k => k.ar):F0} Ft");
                        }

                        Dictionary<string, int> izDarab = new Dictionary<string, int>();
                        foreach (var kave in kavek)
                        {
                            foreach (var izjegy in kave.izjegyek)
                            {
                                string kulcs = izjegy.ToLower();
                                if (!izDarab.ContainsKey(kulcs))
                                {
                                    izDarab[kulcs] = 0;
                                }
                                izDarab[kulcs]++;
                            }
                        }

                        Console.WriteLine("Leggyakoribb ízjegyek:");
                        foreach (var par in izDarab.OrderByDescending(x => x.Value).ThenBy(x => x.Key).Take(5))
                        {
                            Console.WriteLine($"{par.Key}: {par.Value}x");
                        }
                        break;
                    }
                    case 0:
                    {
                        Console.WriteLine("Viszlát!");
                        fut = false;
                        break;
                    }
                }
            }
        }
    }
}
