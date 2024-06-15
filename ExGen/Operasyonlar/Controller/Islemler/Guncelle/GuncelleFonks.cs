using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ExGen.Aplikasyon.App;

namespace ExGen.Operasyonlar.Controller.Islemler.Guncelle
{
    public class GuncelleFonks
    {
        public string GuncelleFonksiyonunuControlleraEkle(Varlik varlik,
            string controllerYolu)
        {
            var icerik = GuncelleControllerFonksiyonuOlustur(controllerYolu);

            icerik = icerik.Replace("AppEntity", varlik.VarlikAdi);

            icerik = icerik.Replace(varlik.VarlikAdi + "Feature4", varlik.VarlikAdi + "Guncelle");

            return icerik;
        }

        private string GuncelleControllerFonksiyonuOlustur(string controllerYolu)
        {
            var icerik = File.ReadAllText(controllerYolu);

            icerik = icerik.Replace("//@Updates", Fonksiyonlar.controllerGuncelleFonksiyonu);

            return icerik;
        }
    }
}