using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExGen.Aplikasyon.Islemler.YeniBirOzellikEkle.Adimlar
{
    public class BirProjeSec
    {
        private static List<string> Projeler = new List<string>();

        public static bool Sec()
        {
            Projeler.Clear();

            var projeler = new DirectoryInfo(App.currDirProjeler);

            if (!Directory.Exists(projeler.FullName))
            {
                Directory.CreateDirectory(projeler.FullName);
            }

            foreach (var proje in projeler.GetDirectories())
            {
                Projeler.Add(proje.Name);
            }

            Console.WriteLine("\n***");

            if (!Projeler.Any()) { return false; }

            Console.WriteLine("\n" +
                "* Bir Proje Seçiniz..." +
                "\n");

            int i = 1;

            foreach (var proje in Projeler)
            {
                Console.WriteLine(i + " -> " + proje);

                i++;
            }

            int secilenOpsiyon = 0;

            bool secimDogruMu = false;

            while (!secimDogruMu)
            {
                Console.Write("\nSeç: ");

                var sec = Console.ReadLine();

                if (int.TryParse(sec, out secilenOpsiyon) && secilenOpsiyon >= 1 && secilenOpsiyon <= Projeler.Count)
                {
                    secimDogruMu = true;
                }
                else
                {
                    Console.WriteLine("Geçersiz seçim, lütfen tekrar deneyin.");
                }
            }

            App.BirProjeSec(Projeler[secilenOpsiyon - 1]);

            return true;
        }
    }
}