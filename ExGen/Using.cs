using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExGen
{
    internal class Using
    {
        public static void StartOfConversation()
        {
            Console.Write("What is the new project name ? -> ");

            var inWords = Console.ReadLine();

            Console.WriteLine(inWords);

            var sourcePath = "C:\\Users\\wista\\Desktop\\Engineers\\Gitx's\\MyCourses\\xArchitectures3\\Appxs";

            var targetPath = "C:\\Users\\wista\\Desktop\\Engineers\\Gitx's\\MyCourses\\xxGenerators\\ExGen\\Appxs";

            CopyDirectory(sourcePath, targetPath, true, inWords);
        }

        public static void CopyDirectory(string sourceDir, string destinationDir, bool recursive, string? projectName = "Appxs")
        {
            // Get information about the source directory
            var dir = new DirectoryInfo(sourceDir);

            // Check if the source directory exists
            if (!dir.Exists)
                throw new DirectoryNotFoundException($"Source directory not found: {dir.FullName}");

            // Cache directories before we start copying
            DirectoryInfo[] dirs = dir.GetDirectories();

            // Create the destination directory
            Directory.CreateDirectory(destinationDir);

            // Get the files in the source directory and copy to the destination directory
            foreach (FileInfo file in dir.GetFiles())
            {

                if (file.Name.Equals("Appxs.sln"))
                {
                    string newProjectName = Path.Combine(destinationDir, $"{projectName}.sln");
                    file.CopyTo(newProjectName);
                    continue;
                }
                string targetFilePath = Path.Combine(destinationDir, file.Name);
                file.CopyTo(targetFilePath);
            }

            // If recursive and copying subdirectories, recursively call this method
            if (recursive)
            {
                foreach (DirectoryInfo subDir in dirs)
                {
                    if (subDir.Name.Equals("obj") || (subDir.Name.Equals("bin")
                        || subDir.Name.Equals(".vs")))
                        continue;
                    string newDestinationDir = Path.Combine(destinationDir, subDir.Name);
                    CopyDirectory(subDir.FullName, newDestinationDir, true);
                }
            }
        }
    }
}
