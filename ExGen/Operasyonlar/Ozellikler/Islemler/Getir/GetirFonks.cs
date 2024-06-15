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
        public void GetirOzelligiEkle(Varlik varlik)
        {
            int i=1;

            string ozellikler = "";
            
            foreach (var ozellik in varlik.VarlikOzellikleri)
            {
                if(i == varlik.VarlikOzellikleri.Count)
                {
                    ozellikler += ozellik;

                    break;
                }    
                ozellikler += ozellik + "\n\t";

                i++;
            }

            var yeniVarlikGetirClass = Fonksiyonlar.ozellikGetirClass.Replace("//@Properties", ozellikler);

            yeniVarlikGetirClass = yeniVarlikGetirClass.Replace("AppEntity", varlik.VarlikAdi);

            yeniVarlikGetirClass = yeniVarlikGetirClass.Replace(varlik.VarlikAdi + "Feature2", varlik.VarlikAdi + "Getir");

            using (StreamWriter writer = new StreamWriter(Fonksiyonlar.ozellikSorgularKlasor + "/" + varlik.VarlikAdi + "Getir.cs"))
            {
                writer.WriteAsync(yeniVarlikGetirClass);
            }
        }
    }
}