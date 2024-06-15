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
            BirProjeSec.Sec();

            var varlik = BirValikSec.Sec();

            BirOzellikSec.Sec(varlik);
        }
    }
}