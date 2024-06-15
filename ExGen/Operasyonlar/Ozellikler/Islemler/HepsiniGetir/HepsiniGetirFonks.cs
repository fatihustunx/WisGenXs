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
        public void HepsiniGetirOzelligiEkle(Varlik varlik)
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

            var yeniVarliklariGetirClass = Fonksiyonlar.ozellikHepsiniGetirClass.Replace("//@Properties", ozellikler);

            yeniVarliklariGetirClass = yeniVarliklariGetirClass.Replace("AppEntity", varlik.VarlikAdi);

            yeniVarliklariGetirClass = yeniVarliklariGetirClass.Replace(varlik.VarlikAdi + "Feature3", varlik.VarlikAdi + "sGetir");

            yeniVarliklariGetirClass = yeniVarliklariGetirClass.Replace("AppEntities", varlik.VarlikAdi + "s");

            using (StreamWriter writer = new StreamWriter(Fonksiyonlar.ozellikSorgularKlasor + "/" + varlik.VarlikAdi + "sGetir.cs"))
            {
                writer.WriteAsync(yeniVarliklariGetirClass);
            }
        }
    }
}

