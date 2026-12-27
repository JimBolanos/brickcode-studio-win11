// Where a file copied from the NXT goes on this computer.
using System.IO;

namespace BrickCode
{
    static class NxtFiles
    {
        /// dir\name, or dir\name (2).ext and so on when that file already exists.
        public static string FreePath(string dir, string name)
        {
            string path = Path.Combine(dir, name);
            for (int i = 2; File.Exists(path); i++)
                path = Path.Combine(dir, Path.GetFileNameWithoutExtension(name)
                                         + " (" + i + ")" + Path.GetExtension(name));
            return path;
        }
    }
}
