using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static ExGen.App;

namespace ExGen
{
    public class App
    {
        public class Varlik
        {
            public string VarlikAdi { get; set; }
            public List<string> VarlikOzellikleri { get; set; }
        }

        public static List<Varlik> Varliklar = new List<Varlik>();

        public static string varliklarYolu = Path.Combine
            (Using2.currDirAppxs, "Features", "Entities");

        public static string varlikOzelliklerYolu = Path.Combine
            (Using2.currDirAppxs, "Features", "Features");

        public static string varlikOzelliklerKlasor="";
        public static string varlikOzellikKomutlarKlasor="";
        public static string varlikOzellikSorgularKlasor="";

        public static void OzelliklerDosyasiOlustur(Varlik varlik)
        {
            var varMi = Directory.Exists(varlikOzelliklerYolu);
            varlikOzelliklerKlasor = Path.Combine(varlikOzelliklerYolu, varlik.VarlikAdi + "s");
            varlikOzellikKomutlarKlasor = Path.Combine(varlikOzelliklerKlasor, "Komutlar");
            varlikOzellikSorgularKlasor = Path.Combine(varlikOzelliklerKlasor, "Sorgular");

            if (varMi)
            {
                varMi = Directory.Exists(varlikOzelliklerKlasor);

                if (varMi)
                {
                    varMi = Directory.Exists(varlikOzellikKomutlarKlasor);

                    if (!varMi)
                    {
                        Directory.CreateDirectory(varlikOzellikKomutlarKlasor);
                    }

                    varMi = Directory.Exists(varlikOzellikSorgularKlasor);

                    if (!varMi)
                    {
                        Directory.CreateDirectory(varlikOzellikSorgularKlasor);
                    }
                }
                else
                {
                    Directory.CreateDirectory(varlikOzelliklerKlasor);
                    Directory.CreateDirectory(varlikOzellikKomutlarKlasor);
                    Directory.CreateDirectory(varlikOzellikSorgularKlasor);
                }
            }
            else
            {
                Directory.CreateDirectory(varlikOzelliklerYolu);
                Directory.CreateDirectory(varlikOzelliklerKlasor);
                Directory.CreateDirectory(varlikOzellikKomutlarKlasor);
                Directory.CreateDirectory(varlikOzellikSorgularKlasor);
            }
        }

        public static string controllersYolu = Path.Combine
            (Using2.currDirAppxs, "Web.Apixs", "Controllers");

        public static string varlikController = "using Features.Features;\r\nusing MediatR;\r\nusing Microsoft.AspNetCore.Http;\r\nusing Microsoft.AspNetCore.Mvc;\r\n\r\n" +
            "namespace Web.Apixs.Controllers\r\n{\r\n    [Route(\"api/[controller]\")]\r\n    [ApiController]\r\n    public class AppEntitiesController : ControllerBase\r\n    {\r\n" +
            "        private readonly IMediator _mediator;\r\n\r\n        public AppEntitiesController(IMediator mediator)\r\n        {\r\n            _mediator = mediator;\r\n" +
            "        }\r\n\r\n        //@Creates\r\n\r\n        //@Getis\r\n\r\n        //@Gets\r\n\r\n        //@Updates\r\n\r\n        //@Deletes\r\n\r\n    }\r\n}";

        public static string varlikOlusturControllerFonksiyonu = "[HttpPost]\r\n        public async Task<IActionResult> Add(AppEntityFeatureRequest req)\r\n        {\r\n" +
            "            var res = await _mediator.Send(req);\r\n\r\n            return Ok(res);\r\n        }";

        public static string varlikGetirControllerFonksiyonu = "[HttpGet(\"{id}\")]\r\n        public async Task<IActionResult> GetById(int id)\r\n        {\r\n" +
            "            AppEntityFeature2Request req = new() { id=id};\r\n\r\n            var res = await _mediator.Send(req);\r\n\r\n            return Ok(res);\r\n        }";

        public static string varliklariGetirControllerFonksiyonu = "[HttpGet]\r\n        public async Task<IActionResult> GetAll()\r\n        {\r\n" +
            "            AppEntityFeature3Request req = new() { };\r\n\r\n            var res = await _mediator.Send(req);\r\n\r\n            return Ok(res);\r\n        }";

        public static string varlikGuncelleControllerFonksiyonu = "[HttpPut]\r\n        public async Task<IActionResult> Update(AppEntityFeature4Request req)\r\n        {\r\n" +
            "            var res = await _mediator.Send(req);\r\n\r\n            return Ok(res);\r\n        }";

        public static string varlikSilControllerFonksiyonu = "[HttpDelete(\"{id}\")]\r\n        public async Task<IActionResult> Delete(int id)\r\n        {\r\n" +
            "            AppEntityFeature5Request req = new()\r\n            {\r\n                id = id,\r\n            };\r\n\r\n" +
            "            var res = await _mediator.Send(req);\r\n\r\n            if(!res.res)\r\n            {\r\n                return BadRequest(res);\r\n" +
            "            }\r\n\r\n            return Ok(res);\r\n        }";

        public static void VarliklariKaydet()
        {
            var varliklarKlasoru = new DirectoryInfo(varliklarYolu);

            foreach (FileInfo varlikDosyasi in varliklarKlasoru.GetFiles())
            {
                string varlikDosyasiIcerik = File.ReadAllText(varlikDosyasi.FullName);

                string classPattern = @"\bpublic\s+class\s+(\w+)\s*{([\s\S]*?)\n}";

                string classPattern2 = @"\bpublic\s+class\s+(\w+)\s*(?::\s*[\w\s,]*)?{([\s\S]*?)\n}";

                Match classMatch = Regex.Match(varlikDosyasiIcerik, classPattern2);

                var varlik = new Varlik();

                varlik.VarlikOzellikleri = new List<string>();

                if (classMatch.Success)
                {
                    string varlikAdi = classMatch.Groups[1].Value;
                    string varlikIcerik = classMatch.Groups[2].Value;

                    varlik.VarlikAdi= varlikAdi;

                    string propertyPattern = @"\b(public|private|protected|internal)\s+[\w<>\[\]]+\s+\w+\s*{\s*get;\s*set;\s*}";

                    MatchCollection propertyMatches = Regex.Matches(varlikIcerik, propertyPattern, RegexOptions.Singleline);

                    if (propertyMatches.Count > 0)
                    {
                        foreach (Match match in propertyMatches)
                        {
                            string propertyDefinition = match.Value;

                            varlik.VarlikOzellikleri.Add(propertyDefinition);
                        }
                    }
                    else
                    {
                        Console.WriteLine("No properties found.");
                    }
                }
                else
                {
                    Console.WriteLine("Entity name not found.");
                }

                Varliklar.Add(varlik);
            }
        }

        public static int VarliklariListele()
        {
            int i = 1;

            foreach(var varlik in Varliklar)
            {
                Console.WriteLine(i + " -> " + varlik.VarlikAdi);

                i++;
            }

            Console.WriteLine("Bir Varlik Seçiniz ->");

            var secilenVarlik = Console.ReadLine();

            int secilenVarlikId = Int32.Parse(secilenVarlik);

            if(secilenVarlikId <0 || secilenVarlikId > i-1)
            {
                return -1;
            }

            return secilenVarlikId;
        }

        public static Varlik VarligiGoster(int i)
        {
            if(i == -1)
            {
                Console.WriteLine("Böyle bir varlik yok !");

                return null;
            }

            return Varliklar.GetRange(i - 1, 1).First();
        }

        // *.
        public static void VarlikOlustur(Varlik varlik)
        {
            string ozellikler="";

            OzelliklerDosyasiOlustur(varlik);

            foreach (var ozellik in varlik.VarlikOzellikleri)
            {
                ozellikler += ozellik + "\n\t";
            }

            var yeniOlusturulanVarlikClass = Using2.varlikOlusturClass.Replace("//@Properties", ozellikler);

            yeniOlusturulanVarlikClass = yeniOlusturulanVarlikClass.Replace("AppEntity", varlik.VarlikAdi);

            yeniOlusturulanVarlikClass = yeniOlusturulanVarlikClass.Replace(varlik.VarlikAdi + "Feature", varlik.VarlikAdi + "Olustur");

            using (StreamWriter writer = new StreamWriter(varlikOzellikKomutlarKlasor + "/" + varlik.VarlikAdi + "Olustur.cs"))
            {
                writer.WriteLine(yeniOlusturulanVarlikClass);
            }
        }

        public static void VarlikGetir(Varlik varlik)
        {
            string ozellikler = "";

            OzelliklerDosyasiOlustur(varlik);

            foreach (var ozellik in varlik.VarlikOzellikleri)
            {
                ozellikler += ozellik + "\n\t";
            }

            var yeniVarlikGetirClass = Using2.varlikGetirClass.Replace("//@Properties", ozellikler);

            yeniVarlikGetirClass = yeniVarlikGetirClass.Replace("AppEntity", varlik.VarlikAdi);

            yeniVarlikGetirClass = yeniVarlikGetirClass.Replace(varlik.VarlikAdi + "Feature2", varlik.VarlikAdi + "Getir");

            using (StreamWriter writer = new StreamWriter(varlikOzellikSorgularKlasor + "/" + varlik.VarlikAdi + "Getir.cs"))
            {
                writer.WriteLine(yeniVarlikGetirClass);
            }
        }

        public static void VarliklariGetir(Varlik varlik)
        {
            string ozellikler = "";

            OzelliklerDosyasiOlustur(varlik);

            foreach (var ozellik in varlik.VarlikOzellikleri)
            {
                ozellikler += ozellik + "\n\t\t";
            }

            var yeniVarliklariGetirClass = Using2.varliklariGetirClass.Replace("//@Properties", ozellikler);

            yeniVarliklariGetirClass = yeniVarliklariGetirClass.Replace("AppEntity", varlik.VarlikAdi);

            yeniVarliklariGetirClass = yeniVarliklariGetirClass.Replace(varlik.VarlikAdi + "Feature3", varlik.VarlikAdi + "sGetir");

            yeniVarliklariGetirClass = yeniVarliklariGetirClass.Replace("AppEntities", varlik.VarlikAdi + "s");

            using (StreamWriter writer = new StreamWriter(varlikOzellikSorgularKlasor + "/" + varlik.VarlikAdi + "sGetir.cs"))
            {
                writer.WriteLine(yeniVarliklariGetirClass);
            }
        }

        public static void VarlikGuncelle(Varlik varlik)
        {
            string ozellikler = "";

            OzelliklerDosyasiOlustur(varlik);

            foreach (var ozellik in varlik.VarlikOzellikleri)
            {
                ozellikler += ozellik + "\n\t";
            }

            var yeniVarlikGuncelleClass = Using2.varlikGuncelleClass.Replace("//@Properties", ozellikler);

            yeniVarlikGuncelleClass = yeniVarlikGuncelleClass.Replace("AppEntity", varlik.VarlikAdi);

            yeniVarlikGuncelleClass = yeniVarlikGuncelleClass.Replace(varlik.VarlikAdi + "Feature4", varlik.VarlikAdi + "Guncelle");

            using (StreamWriter writer = new StreamWriter(varlikOzellikKomutlarKlasor + "/" + varlik.VarlikAdi + "Guncelle.cs"))
            {
                writer.WriteLine(yeniVarlikGuncelleClass);
            }
        }

        public static void VarlikSil(Varlik varlik)
        {
            string ozellikler = "";

            OzelliklerDosyasiOlustur(varlik);

            foreach (var ozellik in varlik.VarlikOzellikleri)
            {
                ozellikler += ozellik + "\n\t\t";
            }

            var yeniVarlikSilClass = Using2.varlikSilClass.Replace("//@Properties", ozellikler);

            yeniVarlikSilClass = yeniVarlikSilClass.Replace("AppEntity", varlik.VarlikAdi);

            yeniVarlikSilClass = yeniVarlikSilClass.Replace(varlik.VarlikAdi + "Feature5", varlik.VarlikAdi + "Sil");

            using (StreamWriter writer = new StreamWriter(varlikOzellikKomutlarKlasor + "/" + varlik.VarlikAdi + "Sil.cs"))
            {
                writer.WriteLine(yeniVarlikSilClass);
            }
        }

        // **.
        private static void VarliksControllerOlustur(Varlik varlik)
        {
            var varlikControllerYolu = controllersYolu + "/" + varlik.VarlikAdi + "sController.cs";

            if(File.Exists(varlikControllerYolu))
            {
                return;
            }
            else
            {
                var varlikControllerIcerik = varlikController.Replace("AppEntities", varlik.VarlikAdi + "s");

                VarlikControllerDosyasinaYaz(varlikControllerYolu, varlikControllerIcerik);
            }
        }

        public static void VarlikOlusturOzelliginiControlleraEkle(Varlik varlik)
        {
            VarliksControllerOlustur(varlik);

            var varlikControllerYolu = controllersYolu + "/" + varlik.VarlikAdi + "sController.cs";

            var icerik = VarlikOlusturFonksiyonuOlustur(varlikControllerYolu);

            icerik = icerik.Replace("AppEntity", varlik.VarlikAdi);

            icerik = icerik.Replace(varlik.VarlikAdi + "Feature", varlik.VarlikAdi + "Olustur");

            VarlikControllerDosyasinaYaz(varlikControllerYolu, icerik);
        }

        public static void VarlikGetirOzelliginiControlleraEkle(Varlik varlik)
        {
            VarliksControllerOlustur(varlik);

            var varlikControllerYolu = controllersYolu + "/" + varlik.VarlikAdi + "sController.cs";

            var icerik = VarlikGetirFonksiyonuOlustur(varlikControllerYolu);

            icerik = icerik.Replace("AppEntity", varlik.VarlikAdi);

            icerik = icerik.Replace(varlik.VarlikAdi + "Feature2", varlik.VarlikAdi + "Getir");

            VarlikControllerDosyasinaYaz(varlikControllerYolu, icerik);
        }

        public static void VarliklariGetirOzelliginiControlleraEkle(Varlik varlik)
        {
            VarliksControllerOlustur(varlik);

            var varlikControllerYolu = controllersYolu + "/" + varlik.VarlikAdi + "sController.cs";

            var icerik = VarliklariGetirFonksiyonuOlustur(varlikControllerYolu);

            icerik = icerik.Replace("AppEntity", varlik.VarlikAdi);

            icerik = icerik.Replace(varlik.VarlikAdi + "Feature3", varlik.VarlikAdi + "sGetir");

            VarlikControllerDosyasinaYaz(varlikControllerYolu, icerik);
        }

        public static void VarlikGuncelleOzelliginiControlleraEkle(Varlik varlik)
        {
            VarliksControllerOlustur(varlik);

            var varlikControllerYolu = controllersYolu + "/" + varlik.VarlikAdi + "sController.cs";

            var icerik = VarlikGuncelleFonksiyonuOlustur(varlikControllerYolu);

            icerik = icerik.Replace("AppEntity", varlik.VarlikAdi);

            icerik = icerik.Replace(varlik.VarlikAdi + "Feature4", varlik.VarlikAdi + "Guncelle");

            VarlikControllerDosyasinaYaz(varlikControllerYolu, icerik);
        }

        public static void VarlikSilOzelliginiControlleraEkle(Varlik varlik)
        {
            VarliksControllerOlustur(varlik);

            var varlikControllerYolu = controllersYolu + "/" + varlik.VarlikAdi + "sController.cs";

            var icerik = VarlikSilFonksiyonuOlustur(varlikControllerYolu);

            icerik = icerik.Replace("AppEntity", varlik.VarlikAdi);

            icerik = icerik.Replace(varlik.VarlikAdi + "Feature5", varlik.VarlikAdi + "Sil");

            VarlikControllerDosyasinaYaz(varlikControllerYolu, icerik);
        }

        private static string VarlikOlusturFonksiyonuOlustur(string varlikControllerYolu)
        {
            var icerik = File.ReadAllText(varlikControllerYolu);

            icerik = icerik.Replace("//@Creates", varlikOlusturControllerFonksiyonu);

            return icerik;
        }

        private static string VarlikGetirFonksiyonuOlustur(string varlikControllerYolu)
        {
            var icerik = File.ReadAllText(varlikControllerYolu);

            icerik = icerik.Replace("//@Getis", varlikGetirControllerFonksiyonu);

            return icerik;
        }

        private static string VarliklariGetirFonksiyonuOlustur(string varlikControllerYolu)
        {
            var icerik = File.ReadAllText(varlikControllerYolu);

            icerik = icerik.Replace("//@Gets", varliklariGetirControllerFonksiyonu);

            return icerik;
        }

        private static string VarlikGuncelleFonksiyonuOlustur(string varlikControllerYolu)
        {
            var icerik = File.ReadAllText(varlikControllerYolu);

            icerik = icerik.Replace("//@Updates", varlikGuncelleControllerFonksiyonu);

            return icerik;
        }

        private static string VarlikSilFonksiyonuOlustur(string varlikControllerYolu)
        {
            var icerik = File.ReadAllText(varlikControllerYolu);

            icerik = icerik.Replace("//@Deletes", varlikSilControllerFonksiyonu);

            return icerik;
        }

        private static void VarlikControllerDosyasinaYaz(string varlikControllerYolu,string icerik)
        {
            using (StreamWriter writer = new StreamWriter(varlikControllerYolu))
            {
                writer.WriteLine(icerik);
            }
        }
    }
}