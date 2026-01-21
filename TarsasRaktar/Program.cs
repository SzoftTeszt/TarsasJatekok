using System;
using System.ComponentModel;
using System.Linq.Expressions;
using TarsasRaktar.Model;

namespace MyApp
{
    public class Program
    {
        static List<Aru> Aruk = new List<Aru>();
        
        static void LoadFromFile(string fajlNev)
        {
            if (!File.Exists(fajlNev)) return;

            var sorok = File.ReadAllLines(fajlNev);
            foreach (var sor in sorok)
            {
                Aruk.Add(new Aru(sor));
            }
        }

        static void SaveFromFile(string fajlNev) {
            List<string> sorok = new List<string>();
            foreach (Aru sor in Aruk) {
                sorok.Add($"{sor.Id};{sor.Megnevezes};{sor.Darab}");
                //Console.WriteLine(String.Join(';', sor));
            }
            File.WriteAllLines(fajlNev, sorok);

        }

        static void Pause() {
            Console.WriteLine();
            Console.WriteLine("Enter...");
            Console.ReadLine();
        }
        static void Listazas() {
            Console.Clear();
            Console.WriteLine("=== Raktárnyilvántartó ===");
            Console.WriteLine();
            foreach (var aru in Aruk)
            {
                Console.WriteLine(aru);
            }
            Pause();
        }

        static void Hozzaadas() {
            Console.Clear();
            Console.WriteLine("=== Raktárnyilvántartó ===");
            Console.WriteLine();

            Console.Write("Kérem az árú megnevezését: ");
            string megnevezes = Console.ReadLine();

            Console.Write("Kérem az árú darabszámát: ");
            int darab = int.Parse(Console.ReadLine());

            int ujId = 1;
            if (Aruk.Count > 0) {
                ujId = Aruk.Max(a => a.Id) + 1;
            }

            Aruk.Add(new Aru(ujId, megnevezes, darab));
        }

        static void Torles() { 
            Console.Clear();
            Console.Write("Törölni kívánt Id: ");
            int id = int.Parse(Console.ReadLine());

            var t = Aruk.FirstOrDefault(a => a.Id == id);
            //var t = Aruk.Find(a => a.Id == id);
            Aruk.Remove(t);
            Console.WriteLine("Törölve!");
            Pause();




        }

        static void Modosit() {
            Console.Clear();
            Console.Write("Módosítani kívánt Id: ");
            int id = int.Parse(Console.ReadLine());

            var t = Aruk.FirstOrDefault(a => a.Id == id);

            Console.Write("Kérem az árú megnevezését: ");
            t.Megnevezes = Console.ReadLine();

            Console.Write("Kérem az árú darabszámát: ");
            t.Darab = int.Parse(Console.ReadLine());
            Console.WriteLine("Módosítva!");
            Pause();
        }

        static void Main(string[] args)
        {
            LoadFromFile("raktarkeszlet.txt");
            if (!Aruk.Any())
            {
                //Console.WriteLine("Nincs raktárkészlet!");
                var aru1 = new Aru(1, "Monopoly", 100);
                Aruk.Add(aru1);
                Aruk.Add(new Aru("2;Ki nevet a végén;30"));
            }

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Raktárnyilvántartó ===");
                Console.WriteLine("1 - Listázás");
                Console.WriteLine("2 - Hozzáadás");
                Console.WriteLine("3 - Módosítás");
                Console.WriteLine("4 - Törlés");
                Console.WriteLine("0 - Mentés és kilépés");

                string valasztas = Console.ReadLine();

                switch (valasztas)
                {
                    case "1":
                        Listazas();
                        break;

                    case "2":
                        Hozzaadas();
                        break;

                    case "3":
                        Modosit();
                        break;
                    case "4":
                        Torles();
                        break;

                    case "0":
                        SaveFromFile("raktarkeszlet.txt");
                        return;

                    default: Console.WriteLine("Nincs ilyen menüpont!"); 
                             Pause(); 
                             break;   
                }
            }



          


            
        }
    }
}