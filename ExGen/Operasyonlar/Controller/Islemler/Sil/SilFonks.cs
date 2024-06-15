using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ExGen.Aplikasyon.App;

namespace ExGen.Operasyonlar.Controller.Islemler.Sil
{
    public class SilFonks
    {
        public string SilFonksiyonunuControlleraEkle(Varlik varlik,
            string controllerYolu)
        {
            var icerik = SilControllerFonksiyonuOlustur(controllerYolu);

            icerik = icerik.Replace("AppEntity", varlik.VarlikAdi);

            icerik = icerik.Replace(varlik.VarlikAdi + "Feature5", varlik.VarlikAdi + "Sil");

            return icerik;
        }

        private string SilControllerFonksiyonuOlustur(string controllerYolu)
        {
            var icerik = File.ReadAllText(controllerYolu);

            icerik = icerik.Replace("//@Deletes", Fonksiyonlar.controllerSilFonksiyonu);

            return icerik;
        }
    }
}