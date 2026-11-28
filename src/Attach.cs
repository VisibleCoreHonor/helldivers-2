using System.Diagnostics;

namespace Helldivers2Cheat.Loader;

internal static class Attach
{
    private const string Process = "helldivers";

    internal static bool Probe() => Process.GetProcessesByName(Process).Length > 0;
    internal static void Hold() { /* overlay host loop lives here */ }
}
