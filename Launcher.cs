using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;

[assembly: AssemblyTitle("Glücksrad")]
[assembly: AssemblyDescription("Glücksrad – Namen ziehen im eigenen Fenster")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

/// <summary>
/// Starts the wheel app from a single EXE. The web assets are embedded as
/// resources and extracted to %LOCALAPPDATA%\Gluecksrad so the browser keeps a
/// stable origin for localStorage (names/logo/settings).
/// </summary>
internal static class Launcher
{
    private static readonly string[] WebAssets = { "index.html", "styles.css", "app.js" };

    private static readonly string AppFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Gluecksrad");

    [STAThread]
    private static void Main()
    {
        string pagePath = ExtractWebAssets();
        string pageUrl = new Uri(pagePath).AbsoluteUri;

        // Prefer an Edge app window (no address bar). Fall back to the default browser.
        if (!OpenInEdgeAppWindow(pageUrl))
        {
            Process.Start(pagePath);
        }
    }

    private static string ExtractWebAssets()
    {
        Directory.CreateDirectory(AppFolder);
        Assembly assembly = Assembly.GetExecutingAssembly();

        foreach (string assetName in WebAssets)
        {
            byte[] content = ReadEmbeddedResource(assembly, assetName);
            WriteIfChanged(Path.Combine(AppFolder, assetName), content);
        }

        return Path.Combine(AppFolder, "index.html");
    }

    private static byte[] ReadEmbeddedResource(Assembly assembly, string resourceName)
    {
        using (Stream resource = OpenEmbeddedResource(assembly, resourceName))
        using (var buffer = new MemoryStream())
        {
            resource.CopyTo(buffer);
            return buffer.ToArray();
        }
    }

    private static Stream OpenEmbeddedResource(Assembly assembly, string resourceName)
    {
        foreach (string name in assembly.GetManifestResourceNames())
        {
            if (name == resourceName || name.EndsWith("." + resourceName, StringComparison.OrdinalIgnoreCase))
            {
                Stream stream = assembly.GetManifestResourceStream(name);
                if (stream != null)
                {
                    return stream;
                }
            }
        }

        throw new InvalidOperationException("Embedded resource missing: " + resourceName);
    }

    private static void WriteIfChanged(string path, byte[] content)
    {
        if (File.Exists(path) && HasSameContent(path, content))
        {
            return;
        }

        File.WriteAllBytes(path, content);
    }

    private static bool HasSameContent(string path, byte[] expected)
    {
        using (var sha = SHA256.Create())
        {
            byte[] actualHash = sha.ComputeHash(File.ReadAllBytes(path));
            byte[] expectedHash = sha.ComputeHash(expected);
            return Convert.ToBase64String(actualHash) == Convert.ToBase64String(expectedHash);
        }
    }

    private static bool OpenInEdgeAppWindow(string pageUrl)
    {
        string[] candidates =
        {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), @"Microsoft\Edge\Application\msedge.exe"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"Microsoft\Edge\Application\msedge.exe"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Microsoft\Edge\Application\msedge.exe"),
        };

        foreach (string edgePath in candidates)
        {
            if (!File.Exists(edgePath))
            {
                continue;
            }

            try
            {
                var startInfo = new ProcessStartInfo(edgePath)
                {
                    Arguments = "--app=\"" + pageUrl + "\" --window-size=1440,1000",
                    UseShellExecute = false,
                };
                Process.Start(startInfo);
                return true;
            }
            catch
            {
                // Try next candidate; fall back to default browser.
            }
        }

        return false;
    }
}
