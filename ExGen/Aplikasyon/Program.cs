using System.IO;
using System.Diagnostics;
using System.Text.RegularExpressions;
using ExGen.Aplikasyon.Islemler.YeniBirProjeOlustur;
using ExGen.Aplikasyon.Islemler.YeniBirOzellikEkle;
using Spectre.Console;
using Figgle;

namespace ExGen.Aplikasyon
{
    internal class Program
    {
        static void Main(string[]? args)
        {
            AnaBaslik();

            var control = false;

            while (!control)
            {
                Console.WriteLine("\n\t\t1.Yeni Bir Proje Oluştur.");
                Console.WriteLine("\t\t2.Yeni Bir Özellik Ekle.");

                Console.WriteLine("\n\t\t3.Çıkış.");

                Console.Write("\n\t\tBir işlem seçiniz : ");

                var islemSec = Console.ReadLine();

                switch (islemSec)
                {
                    case "1": Success("\n\t\tSuccess"); YeniBirProjeOlustur.Run(); break;
                    case "2": Success("\n\t\tSuccess"); YeniBirOzellikEkle.Calistir(); break;

                    case "3": Success("\n\t\tSuccess"); control = true; break;

                    default:
                        {
                            Error("\n\t\tGeçersiz bir seçim yaptınız !" +
                                "\n\t\tLütfen 1 veya 2 arasından bir seçim yapınız...");

                            break;
                        }
                }
            }
        }

        public static void AnaBaslik(string message = "ExGen İle Kod Oluştur")
        {
            Console.WriteLine(FiggleFonts.Standard.Render(message));
        }

        public static void Error(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine(message);

            Console.ResetColor();

            AnsiConsole.Write(new Rule("[yellow]ExGen[/]")
                .RuleStyle("grey").Justify(Justify.Left));

            Thread.Sleep(333);
        }

        public static void Success(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine(message);

            Console.ResetColor();

            AnsiConsole.Write(new Rule("[yellow]ExGen[/]")
                .RuleStyle("grey").Justify(Justify.Left));

            Thread.Sleep(333);
        }
    }
}