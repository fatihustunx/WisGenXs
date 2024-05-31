using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExGen
{
    public class Using2
    {
        public static string appxs = "Appxs";

        public static string currDir = Directory.GetParent(Directory.GetCurrentDirectory()).Parent.Parent.Parent.FullName;

        public static string currDirAppxs = Path.Combine(currDir,appxs);
    }
}
