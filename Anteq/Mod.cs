using MelonLoader;

[assembly: MelonInfo(typeof(Mod), "DiscordRPC Mod", "1.0.0", "meth17")]
[assembly: MelonGame("IncontinentCell", "My Dystopian Robot Girlfriend")]

namespace DiscordRPCMod.Anteq;

public class Mod : MelonMod
{
    private static string modVersion = null;

    public override void OnInitializeMelon()
    {
        MelonLogger.Msg("You can find original DiscordRPC Mod at https://github.com/meth17thdev/MDRGDiscordRPCMod.");
        base.OnInitializeMelon();
    }
}