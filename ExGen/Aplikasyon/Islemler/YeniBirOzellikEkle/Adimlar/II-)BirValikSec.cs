using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static ExGen.Aplikasyon.App;

namespace ExGen.Aplikasyon.Islemler.YeniBirOzellikEkle.Adimlar
{
    public class BirValikSec
    {
        public static List<Varlik> Varliklar = new List<Varlik>();

        public static Varlik Sec()
        {
            VarliklariKaydet();

            return VarlikSec();
        }

        private static void VarliklariKaydet()
        {
            Varliklar.Clear();

            var varliklarKlasoru = new DirectoryInfo(varliklarYolu);

            foreach (FileInfo varlikDosyasi in varliklarKlasoru.GetFiles())
            {
                string varlikDosyasiIcerik = File.ReadAllText(varlikDosyasi.FullName);

                string classPattern = @"\bpublic\s+class\s+(\w+)\s*{([\s\S]*?)\n}";

                string classPattern2 = @"\bpublic\s+class\s+(\w+)\s*(?::\s*[\w\s,]*)?{([\s\S]*?)\n}";

                Match classMatch = Regex.Match(varlikDosyasiIcerik, classPattern2);

                var varlik = new Varlik();

                varlik.VarlikOzellikleri = new List<string>();

                if (classMatch.Success)
                {
                    string varlikAdi = classMatch.Groups[1].Value;
                    string varlikIcerik = classMatch.Groups[2].Value;

                    varlik.VarlikAdi = varlikAdi;

                    string propertyPattern = @"\b(public|private|protected|internal)\s+[\w<>\[\]]+\s+\w+\s*{\s*get;\s*set;\s*}";

                    MatchCollection propertyMatches = Regex.Matches(varlikIcerik, propertyPattern, RegexOptions.Singleline);

                    if (propertyMatches.Count > 0)
                    {
                        foreach (Match match in propertyMatches)
                        {
                            string propertyDefinition = match.Value;

                            varlik.VarlikOzellikleri.Add(propertyDefinition);
                        }
                    }
                    else
                    {
                        Console.WriteLine("Özellikler Yok.");
                    }
                }
                else
                {
                    Console.WriteLine("Entity Yok.");
                }

                Varliklar.Add(varlik);
            }
        }

        private static Varlik VarlikSec()
        {
            int i = 1;

            Console.WriteLine("***");

            Console.WriteLine("\n" +
                "* Bir Varlik Seçiniz..." +
                "\n");

            foreach (var varlik in Varliklar)
            {
                Console.WriteLine(i + " -> " + varlik.VarlikAdi);

                i++;
            }

            int secilenOpsiyon = 0;

            bool secimDogruMu = false;

            while (!secimDogruMu)
            {
                Console.Write("\nSeç: ");

                var sec = Console.ReadLine();

                if (int.TryParse(sec, out secilenOpsiyon) && secilenOpsiyon >= 1 && secilenOpsiyon <= Varliklar.Count)
                {
                    secimDogruMu = true;
                }
                else
                {
                    Console.WriteLine("Geçersiz seçim, lütfen tekrar deneyin.");
                }
            }

            return Varliklar[secilenOpsiyon - 1];
        }
    }
}
