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
        private static List<Varlik> Varliklar = new List<Varlik>();

        private static string konfigürasyon = "using Microsoft.EntityFrameworkCore;\r\nusing Microsoft.EntityFrameworkCore.Metadata.Builders;\r\nusing System;" +
            "\r\nusing System.Collections.Generic;\r\nusing System.Linq;\r\nusing System.Text;\r\nusing System.Threading.Tasks;\r\n\r\n" +
            "namespace Features.Entities.Configurations\r\n{\r\n    public class AppEntityConfiguration : IEntityTypeConfiguration<AppEntity>\r\n" +
            "    {\r\n        public void Configure(EntityTypeBuilder<AppEntity> builder)\r\n        {\r\n" +
            "            builder.ToTable(\"AppEntities\").HasKey(c => c.Id);\r\n        }\r\n    }\r\n}";

        public static Varlik Sec()
        {
            VarliklariKaydet();

            if (!Varliklar.Any())
            {
                return null;
            }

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

                string classPattern3 = @"\bpublic\s+class\s+(\w+)\s*:\s*IEntity\s*{([\s\S]*?)\n}";

                Match classMatch = Regex.Match(varlikDosyasiIcerik, classPattern3);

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

                    Varliklar.Add(varlik);
                }
            }
        }

        private static void VarligiContexteEkle(Varlik varlik)
        {
            var context = App.contextYolu + "/AppDbContext.cs";

            var icerik = File.ReadAllText(context);

            if (icerik.Contains(varlik.VarlikAdi + "s")) { return; }

            var eklenecekVarliginContextIcerigi = $"public DbSet<{varlik.VarlikAdi}> " +
                $"{varlik.VarlikAdi}s {{ get; set; }}\n\t\t//@AppEntities";

            icerik = icerik.Replace("//@AppEntities", eklenecekVarliginContextIcerigi);

            using (StreamWriter writer = new StreamWriter(context))
            {
                writer.WriteAsync(icerik);
            }
        }

        private static void VarliginKonfigürasyonunuEkle(Varlik varlik)
        {
            var konfig = App.konfigürasyonlarYolu + "/" + varlik.VarlikAdi + "Configuration.cs";

            if(File.Exists(konfig)) { return; }

            var icerik = konfigürasyon;

            icerik = icerik.Replace("AppEntity", varlik.VarlikAdi);

            icerik = icerik.Replace("AppEntities",varlik.VarlikAdi + "s");

            using (StreamWriter writer = new StreamWriter(konfig))
            {
                writer.WriteAsync(icerik);
            }
        }

        private static Varlik VarlikSec()
        {
            int i = 1;

            Console.WriteLine("\n***");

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

            var secilenVarlik = Varliklar[secilenOpsiyon - 1];

            VarliginKonfigürasyonunuEkle(secilenVarlik);

            VarligiContexteEkle(secilenVarlik);

            return secilenVarlik;
        }
    }
}