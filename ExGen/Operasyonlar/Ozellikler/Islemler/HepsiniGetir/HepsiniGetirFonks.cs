using ExGen.Operasyonlar.Ozellikler.xEkOzellikler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ExGen.Aplikasyon.App;

namespace ExGen.Operasyonlar.Ozellikler.Islemler.HepsiniGetir
{
    public class HepsiniGetirFonks
    {
        public void HepsiniGetirOzelligiEkle(Varlik varlik, List<int> ekOzellikler)
        {
            var ozellikler = AtaOzellikler.OzellikleriAls(varlik.VarlikOzellikleri, ekOzellikler.Count > 0, true);

            var yeniVarliklariGetirClass = Fonksiyonlar.ozellikHepsiniGetirClass.Replace("//@Properties", ozellikler);

            yeniVarliklariGetirClass = yeniVarliklariGetirClass.Replace("AppEntity", varlik.VarlikAdi);

            yeniVarliklariGetirClass = yeniVarliklariGetirClass.Replace(varlik.VarlikAdi + "Feature3", varlik.VarlikAdi + "sGetir");

            yeniVarliklariGetirClass = yeniVarliklariGetirClass.Replace("AppEntities", varlik.VarlikAdi + "s");

            yeniVarliklariGetirClass = EkOzellikler.Calistir(ekOzellikler, yeniVarliklariGetirClass, false);

            yeniVarliklariGetirClass = yeniVarliklariGetirClass.Replace("AppEntityFeature3", varlik.VarlikAdi + "sGetir");

            yeniVarliklariGetirClass = yeniVarliklariGetirClass.Replace("AppEntityFeatures", varlik.VarlikAdi + "Ozellikler");

            using (StreamWriter writer = new StreamWriter(Fonksiyonlar.ozellikSorgularKlasor + "/" + varlik.VarlikAdi + "sGetir.cs"))
            {
                writer.WriteAsync(yeniVarliklariGetirClass);
            }
        }
    }
}