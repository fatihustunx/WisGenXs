using ExGen.Operasyonlar.Controller.Islemler.Getir;
using ExGen.Operasyonlar.Controller.Islemler.Guncelle;
using ExGen.Operasyonlar.Controller.Islemler.HepsiniGetir;
using ExGen.Operasyonlar.Controller.Islemler.Olustur;
using ExGen.Operasyonlar.Controller.Islemler.Sil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ExGen.Aplikasyon.App;

namespace ExGen.Operasyonlar.Controller
{
    public class AtaController
    {
        private Varlik _varlik;

        public Varlik varlik {  get { return _varlik; } set { _varlik = value;
                
                controllerYolu= controllersYolu + "/" + varlik.VarlikAdi + "sController.cs"; } }

        private string controllerYolu="";

        private OlusturFonks olusturFonks = new();
        private GetirFonks getirFonks = new();
        private HepsiniGetirFonks hepsiniGetirFonks = new();
        private GuncelleFonks guncelleFonks = new();
        private SilFonks silFonks = new();

        public void Calistir(int sec)
        {
            ControllerOlustur();

            string icerik;

            switch (sec)
            {
                case 1: icerik = olusturFonks.OlusturFonksiyonunuControlleraEkle(varlik, controllerYolu); break;
                case 2: icerik = getirFonks.GetirFonksiyonunuControlleraEkle(varlik, controllerYolu); break;
                case 3: icerik = hepsiniGetirFonks.HepsiniGetirFonksiyonunuControlleraEkle(varlik, controllerYolu); break;
                case 4: icerik = guncelleFonks.GuncelleFonksiyonunuControlleraEkle(varlik, controllerYolu); break;
                case 5: icerik = silFonks.SilFonksiyonunuControlleraEkle(varlik, controllerYolu); break;
                default: icerik = "Appxs."; break;
            };

            using (StreamWriter writer = new StreamWriter(controllerYolu))
            {
                writer.WriteAsync(icerik);
            }
        }

        private void ControllerOlustur()
        {
            if (File.Exists(controllerYolu))
            {
                return;
            }
            else
            {
                var controllerClassIcerik = Fonksiyonlar.controllerClass.Replace("AppEntities", varlik.VarlikAdi + "s");

                controllerClassIcerik = controllerClassIcerik.Replace("Features.Features", "Features.Features." + varlik.VarlikAdi + "s");

                using (StreamWriter writer = new StreamWriter(controllerYolu))
                {
                    writer.WriteAsync(controllerClassIcerik);
                }
            }
        }
    }
}
