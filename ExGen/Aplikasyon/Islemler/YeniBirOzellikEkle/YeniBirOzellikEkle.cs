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
            if (BirProjeSec.Sec())
            {
                var varlik = BirValikSec.Sec();

                if(varlik != null)
                {
                    BirOzellikSec.Sec(varlik);
                }
                else
                {
                    Console.WriteLine("\nErrors.");

                    return;
                }
            }
            else
            {
                Console.WriteLine("\nErrors.");

                return;
            }
        }
    }
}