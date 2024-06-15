using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ExGen.Aplikasyon.App;

namespace ExGen.Operasyonlar.Controller.Islemler.Getir
{
    public class GetirFonks
    {
        public string GetirFonksiyonunuControlleraEkle(Varlik varlik,
            string controllerYolu)
        {
            var icerik = GetirControllerFonksiyonuOlustur(controllerYolu);

            icerik = icerik.Replace("AppEntity", varlik.VarlikAdi);

            icerik = icerik.Replace(varlik.VarlikAdi + "Feature2", varlik.VarlikAdi + "Getir");

            return icerik;
        }

        private string GetirControllerFonksiyonuOlustur(string controllerYolu)
        {
            var icerik = File.ReadAllText(controllerYolu);

            icerik = icerik.Replace("//@Getis", Fonksiyonlar.controllerGetirFonksiyonu);

            return icerik;
        }
    }
}