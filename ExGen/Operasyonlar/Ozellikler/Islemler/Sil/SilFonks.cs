using ExGen.Operasyonlar.Ozellikler.xEkOzellikler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ExGen.Aplikasyon.App;

namespace ExGen.Operasyonlar.Ozellikler.Islemler.Sil
{
    public class SilFonks
    {
        public void SilOzelligiEkle(Varlik varlik, List<int> ekOzellikler)
        {
            var ozellikler = AtaOzellikler.OzellikleriAls(varlik.VarlikOzellikleri, ekOzellikler.Count > 0);

            var yeniVarlikSilClass = Fonksiyonlar.ozellikSilClass.Replace("//@Properties", ozellikler);

            yeniVarlikSilClass = yeniVarlikSilClass.Replace("AppEntity", varlik.VarlikAdi);

            yeniVarlikSilClass = yeniVarlikSilClass.Replace(varlik.VarlikAdi + "Feature5", varlik.VarlikAdi + "Sil");

            yeniVarlikSilClass = EkOzellikler.Calistir(ekOzellikler, yeniVarlikSilClass, true);

            yeniVarlikSilClass = yeniVarlikSilClass.Replace("AppEntityFeatures", varlik.VarlikAdi + "Ozellikler");

            using (StreamWriter writer = new StreamWriter(Fonksiyonlar.ozellikKomutlarKlasor + "/" + varlik.VarlikAdi + "Sil.cs"))
            {
                writer.WriteAsync(yeniVarlikSilClass);
            }
        }
    }
}