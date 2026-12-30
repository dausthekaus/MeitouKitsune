using System;
using System.Collections.Generic;
using HarmonyLib;
using Meitou.Data.Gameplay;
using Meitou.Simulation.Trading;
using Meitou.Simulation;
using Meitou.Data.Gameplay.Dialogue;
using Meitou.Simulation.Dialogue;
using Meitou.Simulation.Factions;
using Meitou.Simulation.Player;
using Meitou.Simulation.Population;

namespace MeitouKitsune;

public static class Escort
{
    delegate bool Join(World world,PopulationData data,int slot,PlayerSeat seat,CharacterCold talker);
    static Join join;

    public static void Install(Harmony harmony)
    {
        var roll=AccessTools.Method(typeof(ShopFiller),"Roll");
        if(roll?.ReturnType==typeof(ShopFill))
            harmony.Patch(roll,postfix:new HarmonyMethod(typeof(Escort),nameof(StockExports)));
        // A saved tag normally takes precedence over the character's FCS personality.
        foreach(string name in new[]{"Of","Peek"}){
            var read=AccessTools.Method(typeof(Personality),name,
                new[]{typeof(World),typeof(Meitou.Data.GameDatabase),typeof(CharacterId),typeof(CharacterCold),typeof(string)});
            if(read!=null)harmony.Patch(read,prefix:new HarmonyMethod(typeof(Escort),nameof(InariKind)));
        }
        var check=AccessTools.Method(typeof(DialogueSystem),"Check");
        if(check!=null && check.GetParameters().Length>=5)
            harmony.Patch(check,prefix:new HarmonyMethod(typeof(Escort),nameof(RanVisit)));
        var method=AccessTools.Method(typeof(DialogueSystem),"JoinPlayer",
            new[]{typeof(World),typeof(PopulationData),typeof(int),typeof(PlayerSeat),typeof(CharacterCold)});
        if(method==null)return;
        harmony.Patch(method,prefix:new HarmonyMethod(typeof(Escort),nameof(Before)),
            postfix:new HarmonyMethod(typeof(Escort),nameof(After)));
        join=(Join)method.CreateDelegate(typeof(Join));
    }

    public static int ExportCount(ulong seed,int fills){
        // Keep restocks deterministic without advancing the game's random stream.
        ulong x=unchecked(seed+0x9E3779B97F4A7C15UL*(ulong)fills);
        x=unchecked((x^(x>>30))*0xBF58476D1CE4E5B9UL);
        return 5+(int)((x^(x>>27))&15);
    }

    static void StockExports(Shop __0,SquadTemplate __1,ulong seed,ShopFill __result){
        string product=__1.Id switch {
            "10044-Meitou Kitsune.mod"=>"11606-Meitou Kitsune.mod",
            "10058-Meitou Kitsune.mod"=>"11600-Meitou Kitsune.mod",
            _=>null
        };
        if(product==null)return;
        // Normalize only the dedicated vendor list. Keep the original weapon rolls.
        var stock=__result.Units;
        var bundle=stock.Find(item=>item.Record==product);
        if(bundle==null)return;
        stock.RemoveAll(item=>item.Record==bundle.Record);
        bundle.Quantity=ExportCount(product=="11606-Meitou Kitsune.mod"?seed^1606UL:seed,__0.Fills);
        stock.Insert(0,bundle);
    }

    // Private greeting requires Christina herself. The price also covers her nearby squad.
    static bool RanVisit(World __0, DialogueNode __2, CharacterId __3, CharacterId __4,ref bool __result)
    {
        var key=__2.Record.StringId;
        // Vanilla target-race matching can switch to a nearby squadmate. Only
        // the actual Kitsune speaker may make the discounted counteroffer.
        if(key is "11612-Meitou Kitsune.mod" or "11613-Meitou Kitsune.mod" or "11614-Meitou Kitsune.mod" ||
           key.Length==24 && key.StartsWith("1162",StringComparison.Ordinal) && key.EndsWith("-Meitou Kitsune.mod",StringComparison.Ordinal)){
            if(__0.Characters.TryResolveNext(__4,out int visitorSlot) &&
               __0.Characters.Cold(visitorSlot) is {IsPlayer:true} visitorCold && visitorCold.Race?.StringId=="1-Meitou Kitsune.mod")return true;
            __result=false;
            return false;
        }
        if(key is "11522-Meitou Kitsune.mod" or "11524-Meitou Kitsune.mod" or "11525-Meitou Kitsune.mod" or "11533-Meitou Kitsune.mod"){
            __result=HolyCheckpoint(__0,__3,__4,key is "11524-Meitou Kitsune.mod" or "11533-Meitou Kitsune.mod",
                key is "11522-Meitou Kitsune.mod" or "11524-Meitou Kitsune.mod");
            return false;
        }
        if(key!=SinoriaIds.RanGreeting && key!=SinoriaIds.RanDiscount)return true;
        var chars=__0.Characters;
        __result=false;
        if(!chars.TryResolveNext(__3,out int speaker) || chars.Cold(speaker)?.RecordId!=SinoriaIds.Ran ||
           !chars.TryResolveNext(__4,out int visitor) || chars.Cold(visitor) is not {IsPlayer:true} guest)return false;
        __result=guest.RecordId==SinoriaIds.Christina;
        if(__result || key==SinoriaIds.RanGreeting || __0.Squads.Find(guest.SquadId) is not {} party)return false;
        foreach(var id in party.Members){
            if(chars.TryResolveNext(id,out int slot) && chars.Cold(slot) is {IsPlayer:true,RecordId:SinoriaIds.Christina} ally &&
               ally.Medical?.Dead!=true && System.Numerics.Vector3.DistanceSquared(chars.Next[slot].Position,chars.Next[speaker].Position)<=180*180){
                __result=true;
                break;
            }
        }
        return false;
    }

    static bool HolyCheckpoint(World world,CharacterId guard,CharacterId visitor,bool permit,bool sight){
        var table=world.Characters;
        if(!table.TryResolveNext(guard,out int g) || table.Cold(g) is not {IsPlayer:false} sentry ||
           world.Squads.Find(sentry.SquadId) is not {} post || post.TemplateId is not ("18881-rebirth.mod" or "97858-rebirth.mod") ||
           (sight && post.Leader!=guard) || !table.TryResolveNext(visitor,out int v) ||
           table.Cold(v) is not {IsPlayer:true} fox || fox.Race?.StringId!="1-Meitou Kitsune.mod" ||
           !fox.CarriedBy.IsNone || fox.Medical?.Incapacitated==true || fox.IsImprisoned ||
           world.Squads.Find(fox.SquadId) is not {} squad)return false;
        return HasVouch(world,v,fox)==permit;
    }

    static bool HasVouch(World world,int v,CharacterCold fox){
        var table=world.Characters;
        if(world.Squads.Find(fox.SquadId) is not {} squad)return false;
        foreach(var id in squad.Members){
            if(!table.TryResolveNext(id,out int i) || table.Cold(i) is not {IsPlayer:true} man ||
               man.Faction!=fox.Faction || man.Appearance?.Female!=false || man.Medical?.Incapacitated!=false ||
               man.IsImprisoned || !man.CarriedBy.IsNone || (int)man.InSomething!=0)continue;
            if(CanVouch(man.Race?.StringId,System.Numerics.Vector3.DistanceSquared(table.Next[v].Position,table.Next[i].Position)))
                return true;
        }
        return false;
    }

    public static bool Unescorted(World w,int slot,CharacterCold c)=>
        c is {IsPlayer:true,IsImprisoned:false,Medical.Incapacitated:false} && c.CarriedBy.IsNone &&
        c.Race?.StringId=="1-Meitou Kitsune.mod" && w.Squads.Find(c.SquadId)!=null && !HasVouch(w,slot,c);

    public static bool CanVouch(string race,float distanceSquared)=>
        race is "17-gamedata.quack" or "18019-gamedata.base" && distanceSquared<=60*60;

    static bool InariKind(CharacterCold __3,ref int __result)
    {
        if(__3.RecordId is not (SinoriaIds.Christina or SinoriaIds.Ran))return true;
        __result=11; // PT_WARM_KIND. Peek is also used when saving and must be read-only.
        return false;
    }

    // Snapshot the real members before changing leaders. Never spawn replacements.
    static bool Before(World __0,PopulationData __1,int __2,PlayerSeat __3,CharacterCold __4,
                       ref bool __result,out List<CharacterId> __state)
    {
        __state=null;
        var table=__0.Characters;
        if(__4 is not {IsPlayer:true} || table.Cold(__2) is not {IsPlayer:false,RecordId:SinoriaIds.Christina} inari ||
           __0.Squads.Find(inari.SquadId) is not {TemplateId:SinoriaIds.Escort} party) return true;
        var guards=new List<CharacterId>(3);
        foreach(var id in party.Members)
            if(table.TryResolveNext(id,out int slot) && table.IsAlive(id) &&
               table.Cold(slot) is {IsPlayer:false} member && member.SquadId==inari.SquadId &&
               member.RecordId is SinoriaIds.Kaede or SinoriaIds.Misaki or SinoriaIds.Chihaya)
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
