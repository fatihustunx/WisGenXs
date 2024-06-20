using ExGen.Operasyonlar.Controller;
using ExGen.Operasyonlar.Ozellikler;
using static ExGen.Aplikasyon.App;

using System;

namespace ExGen.Aplikasyon.Islemler.YeniBirOzellikEkle.Adimlar
{
    public class BirOzellikSec
    {
        private static AtaController AtaController = new();

        private static AtaOzellikler AtaOzellikler = new();

        public static void Sec(Varlik varlik)
        {
            Console.Clear();

            Program.AnaBaslik
                ("\nBir Özellik Seç..");

            Console.WriteLine("\n\t\tÖzellikler..." +
                    "\n");

            Console.WriteLine("\t\t1. Oluştur Özelliği Ekle");

            Console.WriteLine("\t\t2. Getir Özelliği Ekle");

            Console.WriteLine("\t\t3. Hepsini Getir Özelliği Ekle");

            Console.WriteLine("\t\t4. Güncelle Özelliği Ekle");

            Console.WriteLine("\t\t5. Sil Özelliği Ekle");

            Console.WriteLine("\n\t\t6. Bütün Özellikleri Ekle *");

            bool secimDogruMu = false;

            while (!secimDogruMu)
            {
                Console.Write("\n\t\t"+ varlik.VarlikAdi + " varlığı için bir özellik seçiniz : ");

                var islemSec = Console.ReadLine();

                switch (islemSec)
                {
                    case "1": OlusturOzelligiSec(varlik); secimDogruMu = true; break;

                    case "2": GetirOzelligiSec(varlik); secimDogruMu = true; break;

                    case "3": HepsiniGetirOzelligiSec(varlik); secimDogruMu = true; break;

                    case "4": GuncelleOzelligiSec(varlik); secimDogruMu = true; break;

                    case "5": SilOzelligiSec(varlik); secimDogruMu = true; break;

                    case "6": BütünOzelligiSec(varlik); secimDogruMu = true; break;

                    default:

                        Program.Error("\n\t\tGeçersiz seçim, lütfen tekrar deneyin.");

                        secimDogruMu = false;

                        break;
                }
            }
        }
        
        private static List<int> EkOzellikSec()
        {
            string sec = "";

            var control = false;

            while (!control)
            {
                Console.WriteLine("\n\t\tEk özellik eklemek istiyor musunuz ?");

                Console.Write("\n\t\tBir seçim yapınız (e/h) : ");

                sec = Console.ReadLine();

                switch (sec)
                {
                    case "e": control = true; break;
                    case "h": control = true; break;
                    default:
                        {
                            Program.Error("\n\t\tGeçersiz seçim, lütfen tekrar deneyin.");

                            break;
                        }
                }
            }

            Program.Success("\n\t\tSuccess");

            List<int> ekOzellikler;

            if (sec.Equals("e"))
            {
                ekOzellikler = IV__EkOzelliklerSec.Calistir();
            }
            else
            {
                ekOzellikler = new();
            }

            return ekOzellikler;
        }

        private static void OlusturOzelligiSec(Varlik varlik)
        {
            Program.Success("\n\t\tSuccess");

            AtaController.varlik = varlik;
            AtaOzellikler.varlik = varlik;

            List<int> ekOzellikler = EkOzellikSec();

            AtaOzellikler.Calistir(1,ekOzellikler);

            AtaController.Calistir(1);
        }

        private static void GetirOzelligiSec(Varlik varlik)
        {
            Program.Success("\n\t\tSuccess");

            AtaController.varlik = varlik;
            AtaOzellikler.varlik = varlik;

            List<int> ekOzellikler = EkOzellikSec();

            AtaOzellikler.Calistir(2,ekOzellikler);

            AtaController.Calistir(2);
        }

        private static void HepsiniGetirOzelligiSec(Varlik varlik)
        {
            Program.Success("\n\t\tSuccess");

            AtaController.varlik = varlik;
            AtaOzellikler.varlik = varlik;

            List<int> ekOzellikler = EkOzellikSec();

            AtaOzellikler.Calistir(3,ekOzellikler);

            AtaController.Calistir(3);
        }

        private static void GuncelleOzelligiSec(Varlik varlik)
        {
            Program.Success("\n\t\tSuccess");

            AtaController.varlik = varlik;
            AtaOzellikler.varlik = varlik;

            List<int> ekOzellikler = EkOzellikSec();

            AtaOzellikler.Calistir(4,ekOzellikler);

            AtaController.Calistir(4);
        }

        private static void SilOzelligiSec(Varlik varlik)
        {
            Program.Success("\n\t\tSuccess");

            AtaController.varlik = varlik;
            AtaOzellikler.varlik = varlik;

            List<int> ekOzellikler = EkOzellikSec();

            AtaOzellikler.Calistir(5,ekOzellikler);

            AtaController.Calistir(5);  
        }

        private static void BütünOzelligiSec(Varlik varlik)
        {
            Program.Success("\n\t\tSuccess");

            AtaController.varlik = varlik;
            AtaOzellikler.varlik = varlik;

            List<int> ekOzellikler = EkOzellikSec();

            for (int i = 1; i <= 5; i++)
            {
                AtaOzellikler.Calistir(i,ekOzellikler);

                AtaController.Calistir(i);
            }
        }
    }
}