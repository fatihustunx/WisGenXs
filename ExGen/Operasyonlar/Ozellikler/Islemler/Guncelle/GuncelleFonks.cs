using ExGen.Operasyonlar.Ozellikler.xEkOzellikler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ExGen.Aplikasyon.App;

namespace ExGen.Operasyonlar.Ozellikler.Islemler.Guncelle
{
    public class GuncelleFonks
    {
        public void GuncelleOzelligiEkle(Varlik varlik, List<int> ekOzellikler)
        {
            var ozellikler = AtaOzellikler.OzellikleriAls(varlik.VarlikOzellikleri, ekOzellikler.Count > 0);

            var yeniVarlikGuncelleClass = Fonksiyonlar.ozellikGuncelleClass.Replace("//@Properties", ozellikler);

            yeniVarlikGuncelleClass = yeniVarlikGuncelleClass.Replace("AppEntity", varlik.VarlikAdi);

            yeniVarlikGuncelleClass = yeniVarlikGuncelleClass.Replace(varlik.VarlikAdi + "Feature4", varlik.VarlikAdi + "Guncelle");

            if (!(ekOzellikler.Count > 0))
            {
                yeniVarlikGuncelleClass = yeniVarlikGuncelleClass.Replace("//@Ids", "\n\tpublic int Id { get; set; }");
            }
            else
            {
                yeniVarlikGuncelleClass = yeniVarlikGuncelleClass.Replace("//@Ids", "\n\n\tpublic int Id { get; set; }");
            }

            yeniVarlikGuncelleClass = EkOzellikler.Calistir(ekOzellikler, yeniVarlikGuncelleClass, true);

            yeniVarlikGuncelleClass = yeniVarlikGuncelleClass.Replace("AppEntityFeatures", varlik.VarlikAdi + "Ozellikler");

            using (StreamWriter writer = new StreamWriter(Fonksiyonlar.ozellikKomutlarKlasor + "/" + varlik.VarlikAdi + "Guncelle.cs"))
            {
                writer.WriteAsync(yeniVarlikGuncelleClass);
            }
        }
    }
}