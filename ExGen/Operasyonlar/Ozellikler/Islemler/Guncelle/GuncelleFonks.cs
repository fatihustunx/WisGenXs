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
        public void GuncelleOzelligiEkle(Varlik varlik)
        {
            int i = 1;

            string ozellikler = "";

            foreach (var ozellik in varlik.VarlikOzellikleri)
            {
                if (i == varlik.VarlikOzellikleri.Count)
                {
                    ozellikler += ozellik;

                    break;
                }
                ozellikler += ozellik + "\n\t";

                i++;
            }

            var yeniVarlikGuncelleClass = Fonksiyonlar.ozellikGuncelleClass.Replace("//@Properties", ozellikler);

            yeniVarlikGuncelleClass = yeniVarlikGuncelleClass.Replace("AppEntity", varlik.VarlikAdi);

            yeniVarlikGuncelleClass = yeniVarlikGuncelleClass.Replace(varlik.VarlikAdi + "Feature4", varlik.VarlikAdi + "Guncelle");

            using (StreamWriter writer = new StreamWriter(Fonksiyonlar.ozellikKomutlarKlasor + "/" + varlik.VarlikAdi + "Guncelle.cs"))
            {
                writer.WriteAsync(yeniVarlikGuncelleClass);
            }
        }
    }
}