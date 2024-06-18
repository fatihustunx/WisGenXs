using ExGen.Operasyonlar.Ozellikler.xEkOzellikler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ExGen.Aplikasyon.App;

namespace ExGen.Operasyonlar.Ozellikler.Islemler.Olustur
{
    public class OlusturFonks
    {
        public void OlusturOzelligiEkle(Varlik varlik, List<int> ekOzellikler)
        {
            var ozellikler = AtaOzellikler.OzellikleriAls(varlik.VarlikOzellikleri, ekOzellikler.Count > 0);

            var yeniOlusturulanVarlikClass = Fonksiyonlar.ozellikOlusturClass.Replace("//@Properties", ozellikler);

            if (!(ekOzellikler.Count > 0))
            {
                yeniOlusturulanVarlikClass = yeniOlusturulanVarlikClass.Replace("//@sProperties", ozellikler);
            }
            else
            {
                yeniOlusturulanVarlikClass = yeniOlusturulanVarlikClass.Replace("//@sProperties", "\n" + ozellikler);
            }

            yeniOlusturulanVarlikClass = yeniOlusturulanVarlikClass.Replace("AppEntity", varlik.VarlikAdi);

            yeniOlusturulanVarlikClass = yeniOlusturulanVarlikClass.Replace(varlik.VarlikAdi + "Feature", varlik.VarlikAdi + "Olustur");

            yeniOlusturulanVarlikClass = EkOzellikler.Calistir(ekOzellikler, yeniOlusturulanVarlikClass, true);

            yeniOlusturulanVarlikClass = yeniOlusturulanVarlikClass.Replace("AppEntityFeatures", varlik.VarlikAdi + "Ozellikler");

            using (StreamWriter writer = new StreamWriter(Fonksiyonlar.ozellikKomutlarKlasor + "/" + varlik.VarlikAdi + "Olustur.cs"))
            {
                writer.WriteAsync(yeniOlusturulanVarlikClass);
            }
        }
    }
}