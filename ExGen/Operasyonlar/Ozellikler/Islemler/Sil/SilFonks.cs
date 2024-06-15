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
        public void SilOzelligiEkle(Varlik varlik)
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

            var yeniVarlikSilClass = Fonksiyonlar.ozellikSilClass.Replace("//@Properties", ozellikler);

            yeniVarlikSilClass = yeniVarlikSilClass.Replace("AppEntity", varlik.VarlikAdi);

            yeniVarlikSilClass = yeniVarlikSilClass.Replace(varlik.VarlikAdi + "Feature5", varlik.VarlikAdi + "Sil");

            using (StreamWriter writer = new StreamWriter(Fonksiyonlar.ozellikKomutlarKlasor + "/" + varlik.VarlikAdi + "Sil.cs"))
            {
                writer.WriteAsync(yeniVarlikSilClass);
            }
        }
    }
}