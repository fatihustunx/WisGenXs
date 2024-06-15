using ExGen.Operasyonlar.Controller;
using ExGen.Operasyonlar.Ozellikler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static ExGen.Aplikasyon.App;

namespace ExGen.Aplikasyon.Islemler.YeniBirOzellikEkle.Adimlar
{
    public class BirOzellikSec
    {
        private static AtaController AtaController = new();
        private static AtaOzellikler AtaOzellikler = new();

        public static void Sec(Varlik varlik)
        {
            Console.WriteLine("***");

            Console.WriteLine("\n" +
                "* Bir Özellik Seçiniz..." +
                "\n");

            Console.WriteLine("1.Oluştur Özelliği Ekle");
            Console.WriteLine("2.Getir Özelliği Ekle");
            Console.WriteLine("3.Hepsini Getir Özelliği Ekle");
            Console.WriteLine("4.Güncelle Özelliği Ekle");
            Console.WriteLine("5.Sil Özelliği Ekle");

            Console.WriteLine("\n6.Bütün Özellikleri Ekle *");

            Console.Write("\nSeç : ");

            var islemSec = Console.ReadLine();

            bool secimDogruMu = false;

            while (!secimDogruMu)
            {
                switch (islemSec)
                {
                    case "1": OlusturOzelligiSec(varlik); secimDogruMu = true; break;
                    case "2": GetirOzelligiSec(varlik); secimDogruMu = true; break;
                    case "3": HepsiniGetirOzelligiSec(varlik); secimDogruMu = true; break;
                    case "4": GuncelleOzelligiSec(varlik); secimDogruMu = true; break;
                    case "5": SilOzelligiSec(varlik); secimDogruMu = true; break;
                    case "6": BütünOzelligiSec(varlik); secimDogruMu = true; break;
                    default:
                        Console.WriteLine("Geçersiz seçim, lütfen tekrar deneyin.");
                        secimDogruMu = false; break;
                }
            }
        }

        private static void OlusturOzelligiSec(Varlik varlik)
        {
            AtaController.varlik = varlik;
            AtaOzellikler.varlik = varlik;

            AtaOzellikler.Calistir(1);
            AtaController.Calistir(1);

            Console.Write("\nSuccess.");
        }

        private static void GetirOzelligiSec(Varlik varlik)
        {
            AtaController.varlik = varlik;
            AtaOzellikler.varlik = varlik;

            AtaOzellikler.Calistir(2);
            AtaController.Calistir(2);

            Console.Write("\nSuccess.");
        }

        private static void HepsiniGetirOzelligiSec(Varlik varlik)
        {
            AtaController.varlik = varlik;
            AtaOzellikler.varlik = varlik;

            AtaOzellikler.Calistir(3);
            AtaController.Calistir(3);

            Console.Write("\nSuccess.");
        }

        private static void GuncelleOzelligiSec(Varlik varlik)
        {
            AtaController.varlik = varlik;
            AtaOzellikler.varlik = varlik;

            AtaOzellikler.Calistir(4);
            AtaController.Calistir(4);

            Console.Write("\nSuccess.");
        }

        private static void SilOzelligiSec(Varlik varlik)
        {
            AtaController.varlik = varlik;
            AtaOzellikler.varlik = varlik;

            AtaOzellikler.Calistir(5);
            AtaController.Calistir(5);

            Console.Write("\nSuccess.");
        }

        private static void BütünOzelligiSec(Varlik varlik)
        {
            AtaController.varlik = varlik;
            AtaOzellikler.varlik = varlik;

            for (int i = 1; i <= 5; i++)
            {
                AtaOzellikler.Calistir(i);
                AtaController.Calistir(i);
            }

            Console.Write("\nSuccess.");
        }
    }
}
