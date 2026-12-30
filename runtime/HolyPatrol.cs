using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using HarmonyLib;
using Meitou.Simulation;
using Meitou.Simulation.Crime;
using Meitou.Simulation.Dialogue;
using Meitou.Simulation.Factions;
using Meitou.Simulation.Kidnap;
using Meitou.Simulation.Population;

namespace MeitouKitsune;

public sealed partial class RoadTalk
{
    delegate float View(CrimeSystem crime,World world,int guard,int target,CharacterCold visitor,float range);
    delegate void Assault(World world,CharacterId guard,CharacterCold actor,CharacterId target,bool nearHome);
    static readonly View Witness=AccessTools.Method(typeof(CrimeSystem),"SuspectView")?.CreateDelegate<View>();
    static readonly Assault Attack=AccessTools.Method(typeof(DialogueSystem),"Attack",
        new[]{typeof(World),typeof(CharacterId),typeof(CharacterCold),typeof(CharacterId),typeof(bool)})?.CreateDelegate<Assault>();
    const float Range=180;
    long patrolAt;
    readonly List<int> nearby=new();
    readonly Dictionary<CharacterId,Warning> warnings=new();
    readonly HashSet<CharacterId> seen=new();

    // Only advance when a guard actually issued the line. Existing fights belong to the game's AI.
    public sealed class Warning {
        public int Town=-1, Stage;
        public long Due;
        public int Check(int town,long tick){
            if(Town!=town){Town=town;Stage=0;Due=0;}
            return tick<Due || Stage>=3 ? -1 : Stage;
        }
        public void Issued(long tick,float seconds){
            Stage++;
            Due=tick+(long)Math.Ceiling((Stage==1?15:10)/seconds);
        }
    }

    void Patrol(DialogueSystem speech,World w,PopulationData data){
        if(w.Tick<patrolAt || Witness==null || Attack==null)return;
        patrolAt=w.Tick+Math.Max(1,(long)(.5f/w.TickSeconds));
        if(speech.PublishConversation()!=null)return;
        int holy=data.FactionIndex("1083-gamedata.base");
        if(holy<0 || w.Systems.OfType<TownDutySystem>().FirstOrDefault() is not {} walls ||
           w.Systems.OfType<CrimeSystem>().FirstOrDefault() is not {} police)return;
        var table=w.Characters;
        seen.Clear();
        foreach(var squad in SquadManagement.PlayerSquads(w))
        foreach(var id in squad.Members){
            if(!table.TryResolveNext(id,out int v) || table.Cold(v) is not {} fox ||
               fox.Race?.StringId!="1-Meitou Kitsune.mod" || fox.InCombat || fox.RangedCombatMode)continue;
            var at=table.Next[v].Position;
            int town=data.TownAt(at);
            if(town<0 || town>=data.SiteFactions.Count || data.SiteFactions[town]!=holy ||
               (int)data.Sites[town].Town.Type is not (2 or 3) || !walls.AmInsideTownWalls(w,at) ||
               !Escort.Unescorted(w,v,fox))continue;
            nearby.Clear();
            var list=nearby;
            w.Grid.Query(at.X,at.Z,Range,ref list,static (int slot,ref List<int> hits)=>hits.Add(slot));
            int best=-1;
            float distance=Range*Range;
            foreach(int g in nearby){
                if(table.Cold(g) is not {IsPlayer:false,IsImprisoned:false,Medical.Incapacitated:false} guard ||
                   guard.Faction!=holy || guard.InCombat || guard.RangedCombatMode || !guard.CarriedBy.IsNone ||
                   !awake(table,g) || !police.IsPoliceLike(w,guard))continue;
                var pos=table.Next[g].Position;
                float d=Vector3.DistanceSquared(at,pos);
                if(d>distance || data.TownAt(pos)!=town || !walls.AmInsideTownWalls(w,pos) ||
                   !(Witness(police,w,g,v,fox,Range)>0))continue;
                seen.Add(id);
                if(talking(speech,table.IdOf(g)))continue;
                best=g;
                distance=d;
            }
            if(best<0)continue;
            if(!warnings.TryGetValue(id,out var warning))warnings[id]=warning=new Warning();
            int stage=warning.Check(town,w.Tick);
            if(stage<0 || !Say(speech,w,data,best,id,1700+stage*2))continue;
            warning.Issued(w.Tick,w.TickSeconds);
            if(stage==2)Attack(w,table.IdOf(best),table.Cold(best),id,false);
        }
        if(warnings.Count!=0)
            foreach(var id in warnings.Keys.Where(k=>!seen.Contains(k)).ToArray())warnings.Remove(id);
    }
}
