using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExGen.Aplikasyon.Islemler.YeniBirOzellikEkle.Adimlar
{
    public class IV__EkOzelliklerSec
    {
        public static List<int> Calistir()
        {
            List<int> selections;
            do
            {
                Console.WriteLine("Ek özellikler seçimlerinizi yapın (birden fazla seçim için numaraları virgülle ayırın):");

                Console.WriteLine("1. Logging");
                Console.WriteLine("2. Caching");

                Console.WriteLine("3. Authentications");

                selections = GetUserSelections();

            } while (!ValidateSelections(selections));

            Console.WriteLine("\nSuccess");

            return selections;
        }

        private static bool ValidateSelections(List<int> selections)
        {
            var validOptions = new HashSet<int> { 1, 2, 3 };
            bool allValid = selections.All(selection => validOptions.Contains(selection));

            if (!allValid)
            {
                Console.WriteLine("Geçersiz seçimler yaptınız. Lütfen geçerli seçenekleri girin.");
            }

            return allValid && selections.Count > 0;
        }

        private static List<int> GetUserSelections()
        {
            Console.Write("Seçimleriniz: ");
            string input = Console.ReadLine();
            List<string> inputs = input.Split(',')
                                       .Select(x => x.Trim())
                                       .ToList();

            if (inputs.Any(x => !int.TryParse(x, out _)))
            {
                Console.WriteLine("Geçersiz karakterler girdiniz. Lütfen sadece numaraları girin.");
                return new List<int>(); // Boş liste döndürerek seçimlerin geçersiz olduğunu belirtiriz.
            }

            return inputs.Select(int.Parse).ToList();
        }
    }
}
