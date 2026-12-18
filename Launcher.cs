using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;

[assembly: AssemblyTitle("Glücksrad")]
[assembly: AssemblyDescription("Glücksrad – Namen ziehen im eigenen Fenster")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

// Startet das Glücksrad aus einer einzigen EXE.
// Die HTML-Seite steckt als Ressource in der EXE und wird beim Start nach
// %LOCALAPPDATA%\Gluecksrad entpackt. Der feste Pfad ist wichtig, damit der
// Browser die gespeicherten Namen und das Logo wiederfindet.
internal static class Launcher
{
    private static readonly string AppFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Gluecksrad");

    [STAThread]
    private static void Main()
    {
        string pagePath = ExtractPage();
        string pageUrl = new Uri(pagePath).AbsoluteUri;

        // Edge kann ein Fenster ohne Adressleiste öffnen ("App-Modus").
        // Klappt das nicht, öffnen wir die Seite im Standardbrowser.
        if (!OpenInEdgeWindow(pageUrl))
        {
            Process.Start(pagePath);
        }
    }

    private static string ExtractPage()
    {
        Directory.CreateDirectory(AppFolder);
        string pagePath = Path.Combine(AppFolder, "index.html");

        using (Stream resource = OpenEmbeddedPage())
        using (var buffer = new MemoryStream())
        {
            resource.CopyTo(buffer);
            byte[] page = buffer.ToArray();

            // Nur schreiben, wenn sich die Seite geändert hat – sonst bleibt
            // die Datei samt Browser-Speicher unberührt.
            if (!File.Exists(pagePath) || !HasContent(pagePath, page))
            {
                File.WriteAllBytes(pagePath, page);
            }
        }

        return pagePath;
    }

    private static Stream OpenEmbeddedPage()
    {
        Assembly assembly = Assembly.GetExecutingAssembly();

        foreach (string name in assembly.GetManifestResourceNames())
        {
            if (name == "index.html" || name.EndsWith(".index.html", StringComparison.OrdinalIgnoreCase))
            {
                return assembly.GetManifestResourceStream(name);
            }
        }

        throw new InvalidOperationException("Die eingebettete index.html fehlt.");
    }

    private static bool HasContent(string path, byte[] expected)
    {
        using (var sha = SHA256.Create())
        {
            byte[] actual = sha.ComputeHash(File.ReadAllBytes(path));
            byte[] wanted = sha.ComputeHash(expected);
            return Convert.ToBase64String(actual) == Convert.ToBase64String(wanted);
        }
    }

    private static bool OpenInEdgeWindow(string pageUrl)
    {
        string[] candidates =
        {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                @"Microsoft\Edge\Application\msedge.exe"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                @"Microsoft\Edge\Application\msedge.exe"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                @"Microsoft\Edge\Application\msedge.exe"),
        };

        foreach (string edgePath in candidates)
        {
            if (!File.Exists(edgePath))
            {
                continue;
            }

            try
            {
                var startInfo = new ProcessStartInfo(edgePath);
                startInfo.Arguments = "--app=\"" + pageUrl + "\" --window-size=1440,1000";
                startInfo.UseShellExecute = false;
                Process.Start(startInfo);
                return true;
            }
            catch
            {
                // Nächsten Kandidaten versuchen, notfalls Standardbrowser.
            }
        }

        return false;
    }
}
