using System;
using System.IO;
using System.IO.Compression;

class Pack
{
    static int Main(string[] args)
    {
        string source = args.Length > 0 ? args[0] : "App";
        string output = args.Length > 1 ? args[1] : "payload.zip";
        if (!Directory.Exists(source))
        {
            Console.Error.WriteLine("Paket kaynak klasoru bulunamadi: " + source);
            return 2;
        }
        if (File.Exists(output)) File.Delete(output);
        using (var zip = ZipFile.Open(output, ZipArchiveMode.Create))
        {
            foreach (string file in Directory.GetFiles(source))
            {
                string ext = Path.GetExtension(file).ToLowerInvariant();
                string name = Path.GetFileName(file);
                if (ext == ".png" || ext == ".ico" || ext == ".xaml" ||
                    name == "Mahkemeler.txt" || name == "Bilirkisi_PRO88.exe")
                {
                    zip.CreateEntryFromFile(file, name, CompressionLevel.Optimal);
                }
            }
        }
        return 0;
    }
}
