using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExGen.Operasyonlar.Ozellikler.xEkOzellikler
{
    public class EkOzellikler
    {
        public static string Calistir(List<int> ekOzellikler, string icerik, bool tip)
        {
            foreach(int i in ekOzellikler)
            {
                icerik = icerik.Replace("//@ekOzellikler", "\n\t");

                if (i == 1)
                {
                    icerik = icerik.Replace("//@LogUsing", "\n" + xEkFonksiyonlar.logUsing);
                    icerik = icerik.Replace("//@LogReq", "," + xEkFonksiyonlar.logReq + " ");
                }
                if (i == 2)
                {
                    icerik = icerik.Replace("//@CacheUsing", "\n" + xEkFonksiyonlar.cacheUsing);
                    if (!tip)
                    {
                        icerik = icerik.Replace("//@CacheReq", "," + xEkFonksiyonlar.cacheReq + " ");

                        icerik = icerik.Replace("//@CacheParams", "\n\t" + xEkFonksiyonlar.cacheParams);
                    }
                    else
                    {
                        icerik = icerik.Replace("//@CacherReq", "," + xEkFonksiyonlar.cacherReq + " ");

                        icerik = icerik.Replace("//@CacherParams", "\n\t" + xEkFonksiyonlar.cacherParams);
                    }
                }
                if(i == 3)
                {
                    icerik = icerik.Replace("//@AuthsUsing", "\n" + xEkFonksiyonlar.authsUsing);
                    icerik = icerik.Replace("//@AuthsReq", "," + xEkFonksiyonlar.authsReq + " ");

                    icerik = icerik.Replace("//@AuthsParams", "\n\t" + xEkFonksiyonlar.authsParams);
                }
            }
            icerik = icerik.Replace("//@ekOzellikler", "");

            icerik = icerik.Replace("//@LogUsing", "");
            icerik = icerik.Replace("//@LogReq", "");

            icerik = icerik.Replace("//@CacheUsing", "");
            icerik = icerik.Replace("//@CacheReq", "");

            icerik = icerik.Replace("//@CacheParams", "");

            icerik = icerik.Replace("//@CacherReq", "");

            icerik = icerik.Replace("//@CacherParams", "");

            icerik = icerik.Replace("//@AuthsUsing", "");
            icerik = icerik.Replace("//@AuthsReq", "");

            icerik = icerik.Replace("//@AuthsParams", "");

            return icerik;
        }
    }
}
