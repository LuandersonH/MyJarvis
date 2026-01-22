using System.Diagnostics;
using System.Media;

namespace MyJarvis.Utils;

public class Media
{
    public static string GetAudio(string file)
    {
        return Path.Combine(
            AppContext.BaseDirectory,
            "Media", "Despina", file
        );
    }

    public static void StartAudio(string pathFile)
    {
        if (File.Exists(pathFile))
        {
            using var player = new SoundPlayer(pathFile);
            player.PlaySync();
        }
    }

    public static void Open(string item)
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = item,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Falha ao abrir: {item} \n {ex}");
        }
        
    }
}
