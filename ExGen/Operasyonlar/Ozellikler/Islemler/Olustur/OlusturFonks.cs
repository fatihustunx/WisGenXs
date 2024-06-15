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
        public void OlusturOzelligiEkle(Varlik varlik)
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

            var yeniOlusturulanVarlikClass = Fonksiyonlar.ozellikOlusturClass.Replace("//@Properties", ozellikler);

            yeniOlusturulanVarlikClass = yeniOlusturulanVarlikClass.Replace("AppEntity", varlik.VarlikAdi);

            yeniOlusturulanVarlikClass = yeniOlusturulanVarlikClass.Replace(varlik.VarlikAdi + "Feature", varlik.VarlikAdi + "Olustur");

            using (StreamWriter writer = new StreamWriter(Fonksiyonlar.ozellikKomutlarKlasor + "/" + varlik.VarlikAdi + "Olustur.cs"))
            {
                writer.WriteAsync(yeniOlusturulanVarlikClass);
            }
        }
    }
}