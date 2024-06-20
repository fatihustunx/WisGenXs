namespace ExGen.Aplikasyon.Islemler.YeniBirOzellikEkle.Adimlar;

using System;
public class BirProjeSec
{
    private static List<string> Projeler = new List<string>();

    public static bool Sec()
    {
        Console.Clear();

        var control = false;

        Program.AnaBaslik
            ("\nBir Proje Seç..");

        Console.WriteLine("\n\t\tProjeler..." +
            "\n");

        for(int i = 1; i <= Projeler.Count; i++)
        {
            Console.WriteLine("\t\t" + i + " -> " + Projeler[i-1]);
        }

        while (!control)
        {
            int secilenOpsiyon = 0;

            bool secimDogruMu = false;

            while (!secimDogruMu)
            {
                Console.Write("\n\t\tBir proje seçiniz : ");

                var sec = Console.ReadLine();

                if (int.TryParse(sec, out secilenOpsiyon) && secilenOpsiyon >= 1 && secilenOpsiyon <= Projeler.Count)
                {
                    secimDogruMu = true;
                }
                else
                {
                    Program.Error("\n\t\tGeçersiz seçim, lütfen tekrar deneyin.");
                }
            }

            App.BirProjeSec(Projeler[secilenOpsiyon - 1]);

            Program.Success("\n\t\tSuccess");

            if (!BirValikSec.VarMi())
            {
                control = false;
            }
            else
            {
                control = true;
            }
        }
        return true;
    }

    public static bool VarMi()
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

        if (!Projeler.Any())
        {
            Program.Error("\n\t\tŞu an hiçbir proje yok !" +
                    "\n\n\t\tÖncelikle bir proje oluşturunuz.");

            return false;
        }
        return true;
    }
}