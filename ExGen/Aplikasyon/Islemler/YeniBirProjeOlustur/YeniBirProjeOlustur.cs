using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ExGen.Aplikasyon.Islemler.YeniBirProjeOlustur
{
    public class YeniBirProjeOlustur
    {
        public static void Run()
        {
            var control = false;

            while (!control)
            {
                Console.Write("\n\t\t" +
                    "Yeni projenin adı ne ? -> ");

                var inWords = Console.ReadLine();

                if (inWords == null
                    || inWords.Equals(App.appxs)
                        || inWords.Length < 1)
                {
                    inWords = "AppWxs";
                }

                control = GitRun(inWords);

                if (control)
                {
                    var icControl = false;

                    Console.WriteLine("\n\t\t" + inWords
                        + " isimli proje oluşturuluyor.");

                    Program.Success("\n\t\tSuccess.");

                    Console.Write("\n\t\tAna menüye dönmek için Enter..");

                    while (!icControl)
                    {
                        var secim = Console.ReadKey(true);

                        if (secim.Key.Equals(ConsoleKey.Enter))
                        {
                            Console.Clear();

                            icControl = true;

                            Program.AnaBaslik();
                        }
                    }
                }       
            }
        }

        private static bool GitRun(string inWords)
        {
            var command = "git clone https://github.com/fatihustunx/Appxs.git";

            if (!Directory.Exists(App.currDirProjeler)) { Directory.CreateDirectory(App.currDirProjeler); }

            if (Directory.Exists(Path.Combine(App.currDirProjeler, inWords)))
            {
                Program.Error("\n\t\tBöyle bir proje zaten var !" +
                    "\n\t\tLütfen farklı bir proje adı giriniz.");

                return false;
            }

            RunCmdCommands(command, App.currDirProjeler);

            ChangeDirectories(inWords);

            return true;
        }

        private static void ChangeDirectories(string inWords)
        {
            Regex r = new(@"^(\.)");

            var dir = new DirectoryInfo(App.currDirAppxs);

            foreach (FileInfo file in dir.GetFiles())
            {

                if (file.Name.Equals($"{App.appxs}.sln"))
                {
                    file.MoveTo(Path.Combine(App.currDirAppxs, $"{inWords}.sln"));
                }

                if (r.IsMatch(file.Name) || file.Name.ToLower().
                    Equals("ReadMe.md".ToLower()))
                {
                    file.Delete();
                }
            }
            dir.MoveTo(Path.Combine(
                App.currDirProjeler, inWords));

            GitDirectories(r, dir);
        }

        private static void GitDirectories(Regex r,
            DirectoryInfo currDir)
        {
            var currDirs = currDir.GetDirectories();

            foreach (var dir in currDirs)
            {
                if (r.IsMatch(dir.Name))
                {
                    DeleteFiles(dir);
                    dir.Delete(true);
                }
            }
        }

        private static void DeleteFiles(DirectoryInfo infoDir)
        {
            foreach (var file in infoDir.GetFiles())
            {
                if (infoDir.Name.Equals("object") ||
                infoDir.Name.Equals("pack"))
                {
                    FileInfo filInfo = new(file.FullName)
                    {
                        Attributes = FileAttributes.Normal,
                    };
                }
                file.Delete();
            }
            foreach (var dir2 in infoDir.GetDirectories())
            {
                DeleteFiles(dir2);
            }
        }

        private static void RunCmdCommands(string command,
            string directory = null)
        {
            using Process process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    RedirectStandardInput = true,
                    Arguments = "/c " + command,
                    CreateNoWindow = true,
                    WorkingDirectory = directory ?? string.Empty,
                }
            };

            process.Start();

            process.WaitForExit();
        }
    }
}
