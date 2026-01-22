using MyJarvis.Utils;

namespace MyJarvis;

public static class Jarvis
{
    public static void Start()
    {
        // Voz de boas-vindas
        var initAudio = Media.GetAudio("init.wav");


        Console.Title = "JARVIS";
        Console.WriteLine("Salve, Chefe!");
        Console.WriteLine("O que vamos fazer hoje?\n");

        Media.StartAudio(initAudio);

        Console.WriteLine("1 - Modo Trabalho");
        Console.WriteLine("2 - Modo Diversão");
        Console.WriteLine("3 - Iniciar Windows");
        Console.WriteLine("");
        Console.WriteLine("");

        var key = Console.ReadKey(true).Key;

        switch (key)
        {
            case ConsoleKey.D1:
                Modos.ModoTrabalho();
                return;

            case ConsoleKey.D2:
                Modos.ModoDiversao();
                return;

            default:
                Modos.ModoDefault();
                return;
        }
    }

}


