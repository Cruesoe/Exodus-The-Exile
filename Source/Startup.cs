using HarmonyLib;
using Verse;

namespace ExodusTheExile;

[StaticConstructorOnStartup]
public static class Startup
{
    static Startup()
    {
        new Harmony("cruesoe.exodustheexile").PatchAll(typeof(Startup).Assembly);
    }
}
