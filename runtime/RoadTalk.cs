using System;
using System.Reflection;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Numerics;
using HarmonyLib;
using Meitou.Simulation;
using Meitou.Simulation.Aggro;
using Meitou.Simulation.Dialogue;
using Meitou.Simulation.Factions;
using Meitou.Simulation.Population;

namespace MeitouKitsune;

public sealed partial class RoadTalk
{
    static readonly ConditionalWeakTable<World,RoadTalk> states=new();
    static MethodInfo start;
    static Func<DialogueSystem,CharacterId,bool> talking;
    static Func<CharacterTable,int,bool> awake;

    public static void Install(Harmony harmony){
        var type=typeof(DialogueSystem);
        start=AccessTools.Method(type,"StartBubbles");
        var busy=AccessTools.Method(type,"Talking");
        var ready=AccessTools.Method(type,"Awake");
        var step=AccessTools.Method(type,"SlowWorld");
        if(start==null || busy==null || ready==null || step==null || start.GetParameters().Length is not (8 or 9 or 10))return;
        talking=(Func<DialogueSystem,CharacterId,bool>)busy.CreateDelegate(typeof(Func<DialogueSystem,CharacterId,bool>));
        awake=(Func<CharacterTable,int,bool>)ready.CreateDelegate(typeof(Func<CharacterTable,int,bool>));
        harmony.Patch(step,postfix:new HarmonyMethod(typeof(RoadTalk),nameof(Update)));
    }
    static readonly Dictionary<string,RoadLine[]> scenes=
        RoadLine.All.GroupBy(l=>l.Scene).ToDictionary(g=>g.Key,g=>g.ToArray());
    long next=-1;
    double quiet,travel,rest,contextAfter;
    readonly Dictionary<int,double> heard=new();
    string Encounter(World w,PopulationData data,int observer){
        if(w.GameHours<contextAfter || Witness==null ||
           w.Systems.OfType<Meitou.Simulation.Crime.CrimeSystem>().FirstOrDefault() is not {} sight)return null;
        int traders=data.FactionIndex("1084-gamedata.base"),hunters=data.FactionIndex("55101-rebirth.mod"),
            manhunters=data.FactionIndex("54587-rebirth.mod");
        var t=w.Characters;
        var at=t.Next[observer].Position;
        var hits=nearby;
        hits.Clear();
        w.Grid.Query(at.X,at.Z,150,ref hits,static (int slot,ref List<int> list)=>list.Add(slot));
        bool slavers=false;
        foreach(int j in hits){
            if(t.Cold(j) is not {IsPlayer:false} npc || npc.Medical?.Dead==true || !t.Next[j].Alive ||
               Vector3.DistanceSquared(at,t.Next[j].Position)>150*150)continue;
            bool slave=npc.SlaveState==1;
            int faction=npc.Faction;
            if(!slave && (npc.SlaveState!=0 || faction<0 || npc.IsImprisoned ||
               (faction!=traders && faction!=hunters && faction!=manhunters)))continue;
            if(!(Witness(sight,w,observer,j,npc,150)>0))continue;
            if(slave)return "slaves";
            slavers=true;
        }
        return slavers?"slavers":null;
    }
    string location;
    Vector3 last;
    int sequence;
    bool preferGuard=true;
    int shoutStart=1;
    bool joined;
    static void Update(DialogueSystem __instance,World __0,PopulationData ____data){
        var state=states.GetOrCreateValue(__0);
        state.Patrol(__instance,__0,____data);
        if(!__instance.Settings.AmbientEvents)return;
        // Wait for loading and the character editor before the first exchange.
        if(state.Alerts(__instance,__0,____data))return;
        if(state.next<0)state.next=__0.Tick+360;
        if(__0.Tick<state.next)return;
        state.next=__0.Tick+90;
        if(__0.GameHours>=state.quiet && __instance.PublishConversation()==null)
            state.TrySpeak(__instance,__0,____data);
    }

    static bool Free(DialogueSystem system,World w,int slot,CharacterCold c)=>
        !c.InCombat && !c.RangedCombatMode && c.CarriedBy.IsNone && (int)c.InSomething==0 &&
        awake(w.Characters,slot) && !talking(system,w.Characters.IdOf(slot));

    static bool Say(DialogueSystem system,World w,PopulationData data,int speaker,CharacterId partner,int rootId){
        if(data.Dialogue.Node(SinoriaIds.Id(rootId)) is not {} root)return false;
        object[] args={w,w.Characters.IdOf(speaker),partner,root,0,true,false,true};
        Array.Resize(ref args,start.GetParameters().Length);
        return (bool)start.Invoke(system,args);
    }

    static int Member(CharacterCold c)=>c?.RecordId switch {
        SinoriaIds.Christina=>6,SinoriaIds.Kaede=>30,SinoriaIds.Misaki=>31,SinoriaIds.Chihaya=>32,_=>0
    };
    static readonly int[] companions={6,30,31,32};
    int fallen;
    bool fighting;
    long checkAt,shoutAt,rescueAt;
    readonly int[] slots=new int[33];
    bool Alerts(DialogueSystem system,World w,PopulationData data){
        if(w.Tick<checkAt)return fighting || fallen!=0;
        checkAt=w.Tick+15;
        var table=w.Characters;
        Array.Fill(slots,-1);
        int down=0;
        bool combat=false;
        foreach(var squad in SquadManagement.PlayerSquads(w))
        foreach(var id in squad.Members){
            if(!table.TryResolveNext(id,out int slot) || table.Cold(slot) is not {IsPlayer:true} c)continue;
            int who=Member(c);
            if(who==0 || c.Medical?.Dead==true)continue;
            slots[who]=slot;
            if(c.Medical?.Unconscious==true)down|=1<<(who-1);
            combat|=c.InCombat || c.RangedCombatMode;
        }
        int newlyDown=down & ~fallen;
        bool entering=combat && !fighting;
        fighting=combat;
        fallen=down;
        if(!combat && down==0)return false;
        quiet=Math.Max(quiet,w.GameHours+.15);
        if(system.PublishConversation()!=null)return true;
        if(!entering && newlyDown==0)return true;
        for(int n=0;n<RoadLine.Alerts.Length;n++){
            var alert=RoadLine.Alerts[(shoutStart+n)%RoadLine.Alerts.Length];
            bool rescue=alert.Fallen!=0;
            if(rescue ? (newlyDown & (1<<(alert.Fallen-1)))==0 || w.Tick<rescueAt
                      : !entering || newlyDown!=0 || w.Tick<shoutAt)continue;
            // Prefer the authored responder, then a conscious squadmate close to the casualty.
            for(int k=0;k<(rescue?companions.Length+1:1);k++){
                int slot=slots[k==0?alert.Speaker:companions[k-1]];
                if(slot<0 || !awake(table,slot) || talking(system,table.IdOf(slot)))continue;
                var c=table.Cold(slot);
                if(!c.CarriedBy.IsNone || (int)c.InSomething!=0)continue;
                if(rescue){
                    int victim=slots[alert.Fallen];
                    if(victim<0 || table.Cold(victim).SquadId!=c.SquadId ||
                       Vector3.DistanceSquared(table.Next[slot].Position,table.Next[victim].Position)>180*180)continue;
                }else if(!c.InCombat && !c.RangedCombatMode)continue;
                if(!Say(system,w,data,slot,CharacterId.None,alert.Id))continue;
                if(rescue)rescueAt=w.Tick+150;
                else {
                    shoutAt=w.Tick+1800;
                    shoutStart=(Array.IndexOf(companions,alert.Speaker)+1)%companions.Length;
                }
                return true;
            }
        }
        return true;
    }

    void TrySpeak(DialogueSystem system,World w,PopulationData data){
        var t=w.Characters;
        for(int i=0;i<t.HighWater;i++){
            if(t.Cold(i) is not {} c || Member(c)==0 || !Free(system,w,i,c))continue;
            if(Member(c)!=6 && (!c.IsPlayer || slots[6]>=0))continue;
            bool own=w.Players.StartId==SinoriaIds.Id(61);
            if(!c.IsPlayer && own)return;
            var pos=t.Next[i].Position;
            int site=data.TownAt(pos);
            string town=site<0?"":data.Sites[site].Town.Id;
            bool arrival=location!=town || joined!=c.IsPlayer;
            if(!c.IsPlayer && town!=RoadLine.Home)return;
            bool moved=Vector3.DistanceSquared(pos,last)>450*450;
            var encounter=c.IsPlayer && Member(c)==6 ? Encounter(w,data,i) : null;
            bool routine=arrival || w.GameHours>=travel && (!c.IsPlayer || moved || w.GameHours>=rest);
            if(!routine && encounter==null)return;
            bool Run(string scene){
                if(!scenes.TryGetValue(scene,out var lines))return false;
                int offset=(int)((w.Seed+(ulong)sequence*7+(ulong)(w.GameHours/3))%(ulong)lines.Length);
                // Keep a rotation within each scene while alternating who opens.
                var rotation=lines.Skip(offset).Concat(lines.Take(offset))
                    .OrderBy(l=>heard.TryGetValue(l.Id,out double time)?time:double.NegativeInfinity).ToArray();
                for(int pass=0;pass<2;pass++)
                for(int n=0;n<lines.Length;n++){
                    var line=rotation[n];
                    if(heard.TryGetValue(line.Id,out double when) && w.GameHours-when<6)continue;
                    if((line.Speaker!=6)!=(pass==0?preferGuard:!preferGuard))continue;
                    if(own && line.Partner==0)continue;
                    int speaker=c.IsPlayer?slots[line.Speaker]:i;
                    if(speaker<0 || t.Cold(speaker).SquadId!=c.SquadId || !Free(system,w,speaker,t.Cold(speaker)))continue;
                    var at=t.Next[speaker].Position;
                    if(Vector3.DistanceSquared(pos,at)>100*100)continue;
                    int partner=-1;
                    float best=100*100;
                    for(int j=0;j<t.HighWater;j++){
                        if(speaker==j || t.Cold(j) is not {IsPlayer:true} other || (c.IsPlayer && c.SquadId!=other.SquadId))continue;
                        if(line.Partner==0){
                            if(other.RecordId is SinoriaIds.Christina or SinoriaIds.Kaede or SinoriaIds.Misaki or SinoriaIds.Chihaya ||
                               SquadRegistry.IsAnimal(other) || AggroSystem.IsEnemy(data.Relations,c.Faction,other.Faction))continue;
                        }else if(other.RecordId!=SinoriaIds.Id(line.Partner))continue;
                        float distance=Vector3.DistanceSquared(at,t.Next[j].Position);
                        if(distance<best && Math.Abs(at.Y-t.Next[j].Position.Y)<22 && Free(system,w,j,other)){
                            best=distance;partner=j;
                        }
                    }
                    if(partner>=0 && Say(system,w,data,speaker,t.IdOf(partner),line.Id)){
                        heard[line.Id]=w.GameHours;
                        preferGuard=line.Speaker==6;
                        return true;
                    }
                }
                return false;
            }
            bool spoke;
            if(!c.IsPlayer)spoke=Run("visitor");
            else {
                bool company=!own && (!joined || sequence%3==1);
                spoke=encounter!=null && Run(encounter);
                if(spoke)contextAfter=w.GameHours+3;
                else if(!routine)return;
                else spoke=(company && !joined && Run("company")) || (town!="" && (arrival || w.GameHours>=rest) && Run(town)) ||
                      (company && joined && Run("company")) ||
                      Run(town==""?"road":"town") || (!company && !own && Run("company"));
            }
            if(spoke){
                sequence++;
                last=pos;
                location=town;
                joined=c.IsPlayer;
                quiet=w.GameHours+.6;
                rest=w.GameHours+6;
                travel=w.GameHours+(c.IsPlayer?3:6);
            }else next=w.Tick+300;
            return;
        }
    }
}
