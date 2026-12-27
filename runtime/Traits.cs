using HarmonyLib;
using Meitou.Data.Gameplay.Bodies;
using Meitou.Modding;

namespace MeitouKitsune;
public sealed class Traits : IMod
{
    const string Id="1-Meitou Kitsune.mod";
    public void Initialize(ModContext context)
    {
        if (context.Data.Find(Id) is not {} record) return;
        Install(context.Harmony);
        Tail.Install(context.Harmony);
        if(context.Data.Find("52-Meitou Kitsune Village.mod")!=null) Escort.Install(context.Harmony);
        if(context.Data.Find("700-Meitou Kitsune Village.mod")!=null) RoadTalk.Install(context.Harmony);
        context.AddPoseModifier(new Tail());
        Apply(context.Population.Bodies.Race(record));
    }

    internal static void Install(Harmony harmony) =>
        harmony.Patch(AccessTools.Method(typeof(RaceData),nameof(RaceData.From)),
            postfix:new HarmonyMethod(typeof(Traits),nameof(Apply)));

    internal static void Apply(RaceData __result)
    {
        if (__result.StringId != Id) return;
        var rates=__result.StatMultipliers;
        rates[(int)StatsEnumerated.Thieving]=1.25f;
        rates[(int)StatsEnumerated.Katanas]=1.20f;
        rates[(int)StatsEnumerated.Labouring]=.85f;
        rates[(int)StatsEnumerated.Farming]=.85f;
        rates[(int)StatsEnumerated.Stealth]=1.10f;
        rates[(int)StatsEnumerated.Athletics]=1.15f;
        rates[(int)StatsEnumerated.Toughness]=.90f;
    }
}
