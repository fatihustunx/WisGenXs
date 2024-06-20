using System;

namespace ExGen.Aplikasyon.Islemler.YeniBirOzellikEkle.Adimlar
{
    public class IV__EkOzelliklerSec
    {
        public static List<int> Calistir()
        {
            Console.Clear();

            Program.AnaBaslik
                ("\nEk Özellikleri Seç..");

            Console.WriteLine("\n\t\tEk Özellikler..." +
                    "\n");  

            Console.WriteLine("\t\tBirden fazla seçim için" +
                " numaraları virgülle ayırın. :)\n");

            Console.WriteLine("\t\t1. Logging");

            Console.WriteLine("\t\t2. Caching");

            Console.WriteLine("\n\t\t3. Authentications");

            List<int> secimler;

            var control = false;

            while (!control)
            {
                Console.Write("\n\t\tSeçimleriniz: ");

                string input = Console.ReadLine();

                List<string> inputs = input.Split(',')
                                           .Select(x => x.Trim())
                                           .ToList();

                if (inputs.Any(x => !int.TryParse(x, out _)))
                {
                    Program.Error("\n\t\tGeçersiz karakterler girdiniz." +
                        " Lütfen sadece numaraları girin.");
                }
                else
                {
                    secimler = inputs.Select(int.Parse).ToList();

                    if (SecimlerDogruMu(secimler))
                    {
                        Program.Success("\n\t\tSuccess");

                        return secimler;
                    }
                }
            }
            return new();
        }

        private static bool SecimlerDogruMu(List<int> secimler)
        {
            var secenekler = new HashSet<int> { 1, 2, 3 };

            bool dogruMu = secimler.All(secim => secenekler.Contains(secim));

            if (!dogruMu)
            {
                Program.Error("\n\t\tGeçersiz seçimler yaptınız. Lütfen geçerli seçenekleri girin.");
            }

            return dogruMu && secimler.Count > 0;
        }
    }
}