using MyJarvis.Utils;

namespace MyJarvis;

public class Modos
{
    public static void ModoTrabalho()
    {
        Console.WriteLine("INICIANDO... MODO TRABALHO...");
        var modoTrabalho = Media.GetAudio("modo_trabalho.wav");
        Media.StartAudio(modoTrabalho);

        Media.Open("https://www.youtube.com/watch?v=9ccLAkCUutM&list=PLkX8RT6o2mS6HpMMQGicZAezc6l9m90IC&index=1");
        Thread.Sleep(800);
        Media.Open("https://app.rocketseat.com.br/journey/c-sharp/contents");
        Thread.Sleep(800);
        Media.Open("https://chat.deepseek.com");
        Thread.Sleep(800);
        Media.Open(@"C:\Program Files\Microsoft Visual Studio\2022\Community\Common7\IDE\devenv.exe");
    }

    public static void ModoDiversao()
    {
        Console.WriteLine("INICIANDO... MODO DIVERSÃO...");
        var modoDiversao = Media.GetAudio("modo_diversao.wav");
        Media.StartAudio(modoDiversao);
        Media.Open("https://www.youtube.com/watch?v=49mtHErwG40&list=PLkX8RT6o2mS6eKJRzrdo5envz9Qt4JOsd&index=3");
    }

    public static void ModoDefault()
    {
        Console.WriteLine("INICIANDO...");
        var modoDefault = Media.GetAudio("modo_default.wav");
        Media.StartAudio(modoDefault);
    }
}
