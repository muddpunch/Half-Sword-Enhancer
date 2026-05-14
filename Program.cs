using System;
using System.IO;
using System.Linq;
using System.Reflection;

class Injector
{
    static void Main()
    {
        
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "Half Sword Enhancer Injector";
        
        Console.WriteLine("Half Sword Enhancer Injector");
        Console.WriteLine("---------------------------------------------------");
        
        Log("NOTE", "Made by punchmadev");
        Log("NOTE", "It's only an injector, you can get the official enhancer from The Ghost");
        Log("NOTE", "Official enhancer: https://github.com/lambor590/Half-Sword-Enhancer/releases");
        Log("NOTE", "Official enhancer (Nexus): https://www.nexusmods.com/halfsword/mods/26");
        Log("NOTE", "Made by punchmadev");
        Console.WriteLine();

        string gamePath = FindHalfSword();

        if (gamePath == null)
        {
            Log("ERROR", "Half Sword did not find itself automatically.");
            Console.WriteLine("Insert manually your path for Half Sword (folder with HalfSword folder inside):");
            string manualPath = Console.ReadLine()?.Trim('\"', ' ');

            if (!string.IsNullOrEmpty(manualPath) && Directory.Exists(manualPath))
            {
                gamePath = manualPath;
            }
            else
            {
                Log("ERROR", "False path. Closing...");
                Pause();
                return;
            }
        }

        Log("OK", "Found path: " + gamePath);
        InstallDLLs(gamePath);
        Pause();
    }

    static void InstallDLLs(string gamePath)
    {
        // Próba znalezienia podfolderu UE5
        string targetDir = Path.Combine(gamePath, "HalfSwordUE5", "Binaries", "Win64");

        if (!Directory.Exists(targetDir))
        {
            targetDir = Path.Combine(gamePath, "Binaries", "Win64");
        }

        if (!Directory.Exists(targetDir))
        {
            Log("ERROR", "Did not find Binaries/Win64 in the given path.");
            Console.WriteLine("Make sure you are pointing to the game's main folder.");
            return;
        }

        Log("SHOW", "Destination folder: " + targetDir);

        // WYPAKOWYWANIE ZASOBÓW ZAMIAST KOPIOWANIA Z DYSKU
        ExtractResource("HSEnhancer.dll", targetDir);
        ExtractResource("dwmapi.dll", targetDir);

        Console.WriteLine();
        Log("OK", "READY: Modification installation was successful.");
    }

    static void ExtractResource(string fileName, string targetDir)
    {
        string targetFile = Path.Combine(targetDir, fileName);

        // Backup jeśli plik istnieje
        if (File.Exists(targetFile))
        {
            try 
            { 
                File.Copy(targetFile, targetFile + ".backup", true); 
                Log("OK", "Created backup: " + fileName); 
            } 
            catch { }
        }

        try
        {
            // Pobieranie nazwy zestawu (Namespace), aby automatycznie dopasować ścieżkę zasobu
            string assemblyName = Assembly.GetExecutingAssembly().GetName().Name;
            string resourcePath = $"{assemblyName}.{fileName}";

            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourcePath))
            {
                if (stream == null)
                {
                    Log("ERROR", $"Resource not found: {resourcePath}");
                    Log("NOTE", "Make sure Build Action is set to 'Embedded Resource' in VS for this DLL!");
                    return;
                }

                using (FileStream fs = new FileStream(targetFile, FileMode.Create))
                {
                    stream.CopyTo(fs);
                }
            }
            Log("OK", "Extracted and saved: " + fileName);
        }
        catch (Exception ex)
        {
            Log("ERROR", "Failed to extract " + fileName + ": " + ex.Message);
        }
    }

    static string FindHalfSword()
    {
        string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        string desktopPath = Path.Combine(desktop, "Half Sword");
        if (Directory.Exists(desktopPath)) return desktopPath;

        string localPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Half Sword");
        if (Directory.Exists(localPath)) return localPath;

        return FindSteamPath();
    }

    static string FindSteamPath()
    {
        try
        {
            string steamRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Steam");
            string vdfPath = Path.Combine(steamRoot, "steamapps", "libraryfolders.vdf");

            if (!File.Exists(vdfPath)) return null;

            var lines = File.ReadAllLines(vdfPath);
            foreach (var line in lines)
            {
                if (line.Contains(":\\"))
                {
                    var parts = line.Split('"');
                    foreach (var part in parts)
                    {
                        if (part.Contains(":\\"))
                        {
                            string lib = part.Replace(@"\\", @"\");
                            string common = Path.Combine(lib, "steamapps", "common");
                            if (Directory.Exists(common))
                            {
                                var found = Directory.GetDirectories(common)
                                    .FirstOrDefault(d => Path.GetFileName(d).ToLower().Contains("half sword"));
                                if (found != null) return found;
                            }
                        }
                    }
                }
            }
        }
        catch { }
        return null;
    }

    static void Log(string tag, string message)
    {
        Console.Write("[");
        
        switch (tag.ToUpper())
        {
            case "OK":
                Console.ForegroundColor = ConsoleColor.Green;
                break;
            case "ERROR":
                Console.ForegroundColor = ConsoleColor.Red;
                break;
            case "NOTE":
                Console.ForegroundColor = ConsoleColor.Magenta;
                break;
            case "SHOW":
                Console.ForegroundColor = ConsoleColor.Yellow;
                break;
            default:
                Console.ForegroundColor = ConsoleColor.Gray;
                break;
        }

        Console.Write(tag.ToUpper());
        Console.ResetColor();
        Console.WriteLine("] " + message);
    }

    static void Pause()
    {
        Console.WriteLine("\nPress any key to leave...");
        Console.ReadKey();
    }
}