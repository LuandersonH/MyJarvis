using Microsoft.Win32;
using MyJarvis;
using System.Diagnostics;
using System.Security.Principal;

class Program
{
    static bool jaRodou = false;

    static void Main()
    {
        SystemEvents.SessionSwitch += OnSessionSwitch;

        // Caso o app inicie DEPOIS do login
        if (UsuarioJaEstaLogado())
        {
            jaRodou = true;
            Jarvis.Start();
        }

        Application.Run(); // mantém o app vivo
    }

    static void OnSessionSwitch(object sender, SessionSwitchEventArgs e)
    {
        if (e.Reason != SessionSwitchReason.SessionUnlock)
            return;

        if (jaRodou)
            return;

        var identity = WindowsIdentity.GetCurrent();
        var username = identity?.Name;

        if (username != null && username.EndsWith(@"\Luanderson"))
        {
            jaRodou = true;
            Jarvis.Start();
        }
    }

    static bool UsuarioJaEstaLogado()
    {
        var identity = WindowsIdentity.GetCurrent();
        if (identity == null)
            return false;

        if (!identity.Name.EndsWith(@"\Luanderson"))
            return false;

        // se explorer está rodando, sessão já está desbloqueada
        return Process.GetProcessesByName("explorer").Length > 0;
    }

}
