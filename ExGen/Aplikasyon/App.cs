using System;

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

        public static string secilenProjeAdı = "";

        public static string secilenProje = "";

        public static string contextYolu = "";

        public static string varliklarYolu = "";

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
            secilenProjeAdı = projeSec;

            secilenProje = Path.Combine(currDirProjeler, projeSec);

            contextYolu = Path.Combine(secilenProje, "App", "xContexts", "Apps");
            varliklarYolu = Path.Combine(secilenProje, "App", "xContexts","Entities");
            konfigürasyonlarYolu = Path.Combine(secilenProje, "App", "xContexts", "xConfigs");

            ozelliklerYolu = Path.Combine(secilenProje, "Features", "Features");

            controllersYolu = Path.Combine(secilenProje, "Web.Apixs", "Controllers");
        }
    }
}