using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ExGen.Aplikasyon.App;

namespace ExGen.Operasyonlar.Controller.Islemler.HepsiniGetir
{
    public class HepsiniGetirFonks
    {
        public string HepsiniGetirFonksiyonunuControlleraEkle(Varlik varlik,
            string controllerYolu)
        {
            var icerik = HepsiniGetirControllerFonksiyonuOlustur(controllerYolu);

            icerik = icerik.Replace("AppEntity", varlik.VarlikAdi);

            icerik = icerik.Replace(varlik.VarlikAdi + "Feature3", varlik.VarlikAdi + "sGetir");

            return icerik;
        }

        private string HepsiniGetirControllerFonksiyonuOlustur(string controllerYolu)
        {
            var icerik = File.ReadAllText(controllerYolu);

            icerik = icerik.Replace("//@Gets", Fonksiyonlar.controllerHepsiniGetirFonksiyonu);

            return icerik;
        }
    }
}