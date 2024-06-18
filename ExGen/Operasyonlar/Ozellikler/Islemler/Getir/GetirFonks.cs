using ExGen.Operasyonlar.Ozellikler.xEkOzellikler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ExGen.Aplikasyon.App;

namespace ExGen.Operasyonlar.Ozellikler.Islemler.Getir
{
    public class GetirFonks
    {
        public void GetirOzelligiEkle(Varlik varlik, List<int> ekOzellikler)
        {
            var ozellikler = AtaOzellikler.OzellikleriAls(varlik.VarlikOzellikleri,ekOzellikler.Count>0);

            var yeniVarlikGetirClass = Fonksiyonlar.ozellikGetirClass.Replace("//@Properties", ozellikler);

            yeniVarlikGetirClass = yeniVarlikGetirClass.Replace("AppEntity", varlik.VarlikAdi);

            yeniVarlikGetirClass = yeniVarlikGetirClass.Replace(varlik.VarlikAdi + "Feature2", varlik.VarlikAdi + "Getir");

            yeniVarlikGetirClass = EkOzellikler.Calistir(ekOzellikler, yeniVarlikGetirClass, false);
            yeniVarlikGetirClass = yeniVarlikGetirClass.Replace("AppEntityFeature3", varlik.VarlikAdi + "Getir");
            yeniVarlikGetirClass = yeniVarlikGetirClass.Replace("AppEntityFeatures", varlik.VarlikAdi + "Ozellikler");

            using (StreamWriter writer = new StreamWriter(Fonksiyonlar.ozellikSorgularKlasor + "/" + varlik.VarlikAdi + "Getir.cs"))
            {
                writer.WriteAsync(yeniVarlikGetirClass);
            }
        }
    }
}