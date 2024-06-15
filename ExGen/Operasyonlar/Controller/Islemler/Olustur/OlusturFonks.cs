using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ExGen.Aplikasyon.App;

namespace ExGen.Operasyonlar.Controller.Islemler.Olustur
{
    public class OlusturFonks
    {
        public string OlusturFonksiyonunuControlleraEkle(Varlik varlik,
            string controllerYolu)
        {
            var icerik = OlusturControllerFonksiyonuOlustur(controllerYolu);

            icerik = icerik.Replace("AppEntity", varlik.VarlikAdi);

            icerik = icerik.Replace(varlik.VarlikAdi + "Feature", varlik.VarlikAdi + "Olustur");

            return icerik;
        }

        private string OlusturControllerFonksiyonuOlustur(string controllerYolu)
        {
            var icerik = File.ReadAllText(controllerYolu);

            icerik = icerik.Replace("//@Creates", Fonksiyonlar.controllerOlusturFonksiyonu);

            return icerik;
        }
    }
}