using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test_Taste_Console_Application.Constants;

namespace Test_Taste_Console_Application.Utilities
{
    public static class FileWriter
    {
        public static void Write(string fileName, string content, bool append = false)
        {
            FileHelper.EnsureOutputFolderExists();

            string fullPath = Path.Combine(PathName.PathToOutputFolder, fileName);

            if (append)
            {
                File.AppendAllText(fullPath, content);
            }
            else
            {
                File.WriteAllText(fullPath, content);
            }

            Console.WriteLine(OutputString.FileCreated + fullPath);
            ConsoleWriter.CreateEmptyLines(1);
        }
    }
}
