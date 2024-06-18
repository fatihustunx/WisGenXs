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

        public void Calistir(int sec, List<int> ekOzellikler)
        {
            OzelliklerDosyasiOlustur(varlik);

            switch (sec)
            {
                case 1: olusturFonks.OlusturOzelligiEkle(varlik, ekOzellikler); break;
                case 2: getirFonks.GetirOzelligiEkle(varlik, ekOzellikler); break;
                case 3: hepsiniGetirFonks.HepsiniGetirOzelligiEkle(varlik, ekOzellikler); break;
                case 4: guncelleFonks.GuncelleOzelligiEkle(varlik, ekOzellikler); break;
                case 5: silFonks.SilOzelligiEkle(varlik, ekOzellikler); break;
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

        public static string OzellikleriAls(List<string> sOzellikler
            ,bool ekOzellikVarMi, bool alls=false)
        {
            int i = 1;

            string ozellikler = "\n\t";

            if (alls) { ozellikler = "\n\t\t"; }

            foreach (var ozellik in sOzellikler)
            {
                if (i == sOzellikler.Count)
                {
                    ozellikler += ozellik;

                    break;
                }

                ozellikler += ozellik + "\n\t";

                if (alls) { ozellikler += "\t"; }

                i++;
            }

            return ozellikler;
        }
    }
}