using System;
using System.Collections.Generic;
using HarmonyLib;
using Meitou.Simulation;
using Meitou.Simulation.Dialogue;
using Meitou.Simulation.Factions;
using Meitou.Simulation.Player;
using Meitou.Simulation.Population;

namespace MeitouKitsune;

public static class Escort
{
    const string Village="-Meitou Kitsune Village.mod";
    delegate bool Join(World world,PopulationData data,int slot,PlayerSeat seat,CharacterCold talker);
    static Join join;

    public static void Install(Harmony harmony)
    {
        // A saved tag normally takes precedence over the character's FCS personality.
        foreach(string name in new[]{"Of","Peek"}){
            var read=AccessTools.Method(typeof(Personality),name,
                new[]{typeof(World),typeof(Meitou.Data.GameDatabase),typeof(CharacterId),typeof(CharacterCold),typeof(string)});
            if(read!=null)harmony.Patch(read,prefix:new HarmonyMethod(typeof(Escort),nameof(InariKind)));
        }
        var method=AccessTools.Method(typeof(DialogueSystem),"JoinPlayer",
            new[]{typeof(World),typeof(PopulationData),typeof(int),typeof(PlayerSeat),typeof(CharacterCold)});
        if(method==null)return;
        harmony.Patch(method,prefix:new HarmonyMethod(typeof(Escort),nameof(Before)),
            postfix:new HarmonyMethod(typeof(Escort),nameof(After)));
        join=(Join)method.CreateDelegate(typeof(Join));
    }

    static bool InariKind(CharacterCold __3,ref int __result)
    {
        if(__3.RecordId!="6"+Village)return true;
        __result=11; // PT_WARM_KIND. Peek is also used when saving and must be read-only.
        return false;
    }

    // Snapshot the real members before changing leaders. Never spawn replacements.
    static bool Before(World __0,PopulationData __1,int __2,PlayerSeat __3,CharacterCold __4,
                       ref bool __result,out List<CharacterId> __state)
    {
        __state=null;
        var table=__0.Characters;
        if(__4 is not {IsPlayer:true} || table.Cold(__2) is not {IsPlayer:false,RecordId:"6"+Village} inari ||
           __0.Squads.Find(inari.SquadId) is not {TemplateId:"52"+Village} party) return true;
        var guards=new List<CharacterId>(3);
        foreach(var id in party.Members)
            if(table.TryResolveNext(id,out int slot) && table.IsAlive(id) &&
               table.Cold(slot) is {IsPlayer:false} member && member.SquadId==inari.SquadId &&
               member.RecordId is "30"+Village or "31"+Village or "32"+Village)
                guards.Add(id);
        var faction=__3.Faction;
        int free=SquadManagement.HeadCap(__0,faction,__1.Bodies.MaxFactionSize)-SquadManagement.CappedHeads(__0,faction);
        if(free<1+guards.Count){
            __0.Post(faction,$"Necesitas {1+guards.Count} plazas libres para Christina y su escolta.");
            __result=false;
            return false;
        }
        __state=guards;
        return true;
    }

    static void After(World __0,PopulationData __1,int __2,PlayerSeat __3,CharacterCold __4,
                      bool __result,List<CharacterId> __state)
    {
        if(!__result || __state==null || __0.Characters.Cold(__2) is not {IsPlayer:true})return;
        foreach(var id in __state)
            if(__0.Characters.TryResolveNext(id,out int slot) && __0.Characters.Cold(slot) is {IsPlayer:false})
                join(__0,__1,slot,__3,__4);
    }
}
