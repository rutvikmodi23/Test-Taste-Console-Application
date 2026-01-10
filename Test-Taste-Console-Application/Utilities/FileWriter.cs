using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_Taste_Console_Application.Utilities
{
    public static class FileWriter
    {
        public static void Write(string path, string content, bool append = false)
        {
            if (append)
            {
                File.AppendAllText(path, content);
            }
            else
            {
                File.WriteAllText(path, content);
            }
        }
    }
}
