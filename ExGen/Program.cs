using System.IO;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace ExGen
{
    internal class Program
    {
        static void Main(string[]? args)
        {
            Console.WriteLine("Hello Worlds.");

            // Console.WriteLine(Directory.GetCurrentDirectory());

            //Process.Start("cmd.exe", "/k" + "@echo off&color 1c&cls&echo Merhabas");

            // Console.ReadLine();



            // Run();

            App.VarliklariKaydet();

            var i = App.VarliklariListele();
            var varlik = App.VarligiGoster(i);

            if(varlik == null)
            {
                return;
            }

            App.VarlikOlustur(varlik);
            App.VarlikGetir(varlik);
            App.VarliklariGetir(varlik);
            App.VarlikGuncelle(varlik);
            App.VarlikSil(varlik);

            App.VarlikOlusturOzelliginiControlleraEkle(varlik);
            App.VarlikGetirOzelliginiControlleraEkle(varlik);
            App.VarliklariGetirOzelliginiControlleraEkle(varlik);
            App.VarlikGuncelleOzelliginiControlleraEkle(varlik);
            App.VarlikSilOzelliginiControlleraEkle(varlik);

            Console.WriteLine("Success.");
        }

        public static void Run()
        {
            Console.Write("What is the new project name ? -> ");

            var inWords = Console.ReadLine();

            if(inWords == null 
                || inWords.Length<1)
            {
                inWords = Using2.appxs;
            }

            GitRun();

            Regex r = new(@"^(\.)");

            var dir = new DirectoryInfo(Using2.currDirAppxs);

            foreach (FileInfo file in dir.GetFiles())
            {

                if (file.Name.Equals($"{Using2.appxs}.sln"))
                {
                    file.MoveTo(Path.Combine(Using2.currDirAppxs, $"{inWords}.sln"));
                }

                if (r.IsMatch(file.Name) || file.Name.ToLower().
                    Equals("ReadMe.md".ToLower()))
                {
                    file.Delete();
                }
            }

            GitDirectories(r, dir);
        }

        public static void GitRun()
        {
            var command = "git clone https://github.com/fatihustunx/Appxs.git";

            RunCmdCommands(command, out string output, out string error, Using2.currDir);

            if (output.Length > 0)
            {
                Console.WriteLine(output);
            }
            if (error.Length > 0)
            {
                Console.WriteLine("Errors -> " + error);
            }
        }

        public static void GitDirectories(Regex r,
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

        public static void DeleteFiles(DirectoryInfo infoDir)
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
            foreach(var dir2 in infoDir.GetDirectories())
            {
                DeleteFiles(dir2);
            }
        }

        public static void RunCmdCommands(string command, out string output, out string error, string directory = null)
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
            output = process.StandardOutput.ReadToEnd();
            error = process.StandardError.ReadToEnd();
        }
    }
}
