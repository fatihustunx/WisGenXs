using ExGen.Aplikasyon.Islemler.YeniBirOzellikEkle.Adimlar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExGen.Aplikasyon.Islemler.YeniBirOzellikEkle
{
    public class YeniBirOzellikEkle
    {
        public static void Calistir()
        {
            var control = false;

            while (!control)
            {
                if (BirProjeSec.VarMi())
                {
                    if (BirProjeSec.Sec())
                    {
                        var varlik = BirValikSec.Sec();

                        BirOzellikSec.Sec(varlik);

                        Son(varlik.VarlikAdi);

                        control = true;
                    }
                }
                else
                {
                    control = true;
                }
            }
        }

        private static void Son(string isim)
        {
            Console.Clear();

            Program.AnaBaslik("Son");

            Console.WriteLine("\n\tSeçilen Proje : " + App.secilenProjeAdı + "...\n");

            Console.WriteLine("\n\tSeçilen Varlık : " + isim + "...\n");

            Program.Success("\n\tİle İlgili Özellikler Başarı İle Eklenmiştir.");

            Console.Write("\n\tAna menüye dönmek için Enter..");

            var control = false;

            while (!control)
            {
                var secim = Console.ReadKey(true);

                if (secim.Key.Equals(ConsoleKey.Enter))
                {
                    Console.Clear();

                    control = true;

                    Program.AnaBaslik();
                }
            }
        }
    }
}