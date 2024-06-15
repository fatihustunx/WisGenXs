using ExGen.Operasyonlar.Ozellikler.Islemler.Getir;
using ExGen.Operasyonlar.Ozellikler.Islemler.Guncelle;
using ExGen.Operasyonlar.Ozellikler.Islemler.HepsiniGetir;
using ExGen.Operasyonlar.Ozellikler.Islemler.Olustur;
using ExGen.Operasyonlar.Ozellikler.Islemler.Sil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ExGen.Aplikasyon.App;

namespace ExGen.Operasyonlar.Ozellikler
{
    public class AtaOzellikler
    {
        public Varlik varlik {  get; set; }

        private OlusturFonks olusturFonks = new();
        private GetirFonks getirFonks = new();
        private HepsiniGetirFonks hepsiniGetirFonks = new();
        private GuncelleFonks guncelleFonks = new();
        private SilFonks silFonks = new();

        public void Calistir(int sec)
        {
            OzelliklerDosyasiOlustur(varlik);

            switch (sec)
            {
                case 1: olusturFonks.OlusturOzelligiEkle(varlik); break;
                case 2: getirFonks.GetirOzelligiEkle(varlik); break;
                case 3: hepsiniGetirFonks.HepsiniGetirOzelligiEkle(varlik); break;
                case 4: guncelleFonks.GuncelleOzelligiEkle(varlik); break;
                case 5: silFonks.SilOzelligiEkle(varlik); break;
                default: break;
            }
        }

        private void OzelliklerDosyasiOlustur(Varlik varlik)
        {
            var varMi = Directory.Exists(Fonksiyonlar.ozelliklerYolu);

            Fonksiyonlar.ozelliklerKlasor = Path.Combine(Fonksiyonlar.ozelliklerYolu, varlik.VarlikAdi + "s");

            Fonksiyonlar.ozellikKomutlarKlasor = Path.Combine(Fonksiyonlar.ozelliklerKlasor, "Komutlar");
            Fonksiyonlar.ozellikSorgularKlasor = Path.Combine(Fonksiyonlar.ozelliklerKlasor, "Sorgular");

            if (varMi)
            {
                varMi = Directory.Exists(Fonksiyonlar.ozelliklerKlasor);

                if (varMi)
                {
                    varMi = Directory.Exists(Fonksiyonlar.ozellikKomutlarKlasor);

                    if (!varMi)
                    {
                        Directory.CreateDirectory(Fonksiyonlar.ozellikKomutlarKlasor);
                    }

                    varMi = Directory.Exists(Fonksiyonlar.ozellikSorgularKlasor);

                    if (!varMi)
                    {
                        Directory.CreateDirectory(Fonksiyonlar.ozellikSorgularKlasor);
                    }
                }
                else
                {
                    Directory.CreateDirectory(Fonksiyonlar.ozelliklerKlasor);
                    Directory.CreateDirectory(Fonksiyonlar.ozellikKomutlarKlasor);
                    Directory.CreateDirectory(Fonksiyonlar.ozellikSorgularKlasor);
                }
            }
            else
            {
                Directory.CreateDirectory(Fonksiyonlar.ozelliklerYolu);
                Directory.CreateDirectory(Fonksiyonlar.ozelliklerKlasor);
                Directory.CreateDirectory(Fonksiyonlar.ozellikKomutlarKlasor);
                Directory.CreateDirectory(Fonksiyonlar.ozellikSorgularKlasor);
            }
        }
    }
}