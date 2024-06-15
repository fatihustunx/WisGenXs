using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static ExGen.Aplikasyon.App;

namespace ExGen.Aplikasyon
{
    public class App
    {
        public static string appxs = "Appxs";

#pragma warning disable CS8602 // Dereference of a possibly null reference.
        public static string currDir = Directory.GetParent(Directory.GetCurrentDirectory())
#pragma warning restore CS8602 // Dereference of a possibly null reference.
            .Parent.Parent.Parent.FullName;

        public static string currDirProjeler = Path.Combine(currDir, "Projeler");

        public static string currDirAppxs = Path.Combine(currDirProjeler, appxs);

        public static string secilenProje = "";

        public static string varliklarYolu = "";

        public static string contextYolu = "";

        public static string konfigürasyonlarYolu = "";

        public static string ozelliklerYolu = "";

        public static string controllersYolu = "";

        public class Varlik
        {
            public string VarlikAdi { get; set; }
            public List<string> VarlikOzellikleri { get; set; }
        }

        public static void BirProjeSec(string projeSec)
        {
            secilenProje = Path.Combine(currDirProjeler, projeSec);

            varliklarYolu = Path.Combine(secilenProje, "Features", "Entities");
            ozelliklerYolu = Path.Combine(secilenProje, "Features", "Features");
            controllersYolu = Path.Combine(secilenProje, "Web.Apixs", "Controllers");

            konfigürasyonlarYolu = Path.Combine(secilenProje, "Features", "Entities", "Configurations");

            contextYolu = Path.Combine(secilenProje, "Features", "Entities", "Contexts");
        }
    }
}
