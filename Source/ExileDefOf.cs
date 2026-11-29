using RimWorld;

namespace ExodusTheExile;

[DefOf]
public static class ExileDefOf
{
    public static FactionDef Exodus_Exiles = null!;

    static ExileDefOf()
    {
        DefOfHelper.EnsureInitializedInCtor(typeof(ExileDefOf));
    }
}
