using System;
using System.Linq;
using System.Numerics;
using HarmonyLib;
using Meitou.Data;
using Meitou.Data.Gameplay;
using Meitou.Data.Gameplay.Bodies;
using Meitou.Data.Gameplay.Construction;
using Meitou.Simulation;
using Meitou.Simulation.Bodies;
using Meitou.Simulation.Construction;
using Meitou.Simulation.Items;
using Meitou.Simulation.Production;
using MeitouKitsune;

static class BlessingTest {
    static void Equal(float actual,float expected,string label){
        if(!float.IsFinite(actual) || Math.Abs(actual-expected)>0.00001f)
            throw new Exception($"{label}: {actual} vs {expected}");
    }
    public static void Run(GameDatabase db){
        var patch=new Harmony("kitsune.blessing.test");
        Blessing.Install(patch);
        foreach(string step in new[]{"CraftStep","ProduceStep","ResearchStep","HarvestStep","FurnaceStep"})
            if(!Harmony.GetPatchInfo(AccessTools.Method(typeof(ProductionSystem),step)).Owners.Contains(patch.Id))
                throw new Exception("Missing hook "+step);
        var aura=new Blessing();
        using var w=new World(new WorldSettings{Seed=93,Threads=1,PublishSnapshots=false},new OpenGroundWalkability((_,_)=>0),new ITickSystem[]{aura});
        var owner=w.Player.Faction;
        var home=w.Buildings.AddTown(Vector3.Zero,owner);
        var away=w.Buildings.AddTown(new Vector3(7000,0,0),owner);
        BuildSite Place(string id,string record,PlayerTown town){
            var b=new BuildSite{Id=id,Record=record,Owner=owner,Position=town.Position,Town=town.Number,Complete=true,Materials=Array.Empty<MaterialSlot>()};
            w.Buildings.Add(b);
            return b;
        }
        var bench=Place("test-bench","work",home);
        var shrine=Place("test-temple",Blessing.Shrine,home);
        shrine.Complete=false;
        CharacterStats Worker(Vector3 at,bool player){
            var stats=new CharacterStats();
            w.Characters.Spawn(new CharacterHot{Health=100,Position=at},new CharacterCold{Name="Worker",IsPlayer=player,Stats=stats},0);
            return stats;
        }
        var inside=Worker(Vector3.Zero,true);
        var outside=Worker(new Vector3(home.Radius+10,0,0),true);
        var npc=Worker(Vector3.Zero,false);
        w.TellReady(true);
        var constants=GameConstants.Default;
        var system=new ProductionSystem(db,constants,new BodyOptions(),new ItemFactory(db,constants),null);
        var recipe=new RecipeOutput("584-gamedata.base",20);
        var machine=new Machine{Site=bench.Id,Data=new MachineData{Id=bench.Record,Name="fixture",Rate=.1f,Output=recipe},Output=new OutputSlot(recipe)};
        var production=AccessTools.Method(typeof(ProductionSystem),"ProduceStep");
        float Progress(){
            machine.Output.Progress=0;
            object[] args={w,machine,1f,.25f};
            if(production.GetParameters().Length==5)args=args.Append(null).ToArray();
            production.Invoke(system,args);
            return machine.Output.Progress;
        }
        float baseline=Progress();
        if(baseline<=0)throw new Exception("No production");
        void Check(bool enabled,string label){
            w.Buildings.Touch();
            aura.SlowWorld(w);
            Equal(Progress()/baseline,enabled?1.2f:1f,label+" speed");
            foreach(var stats in new[]{inside,outside,npc}){
                stats[StatsEnumerated.Science]=10;
                var expected=CharacterStats.CoreGain(10,enabled && stats==inside?1.1f:1f);
                Equal(stats.Gain(StatsEnumerated.Science,1),expected,label+" learning");
            }
        }
        Check(false,"incomplete");
        shrine.Complete=true;
        Check(true,"complete");
        var second=Place("test-second",Blessing.Shrine,home);
        Check(true,"non-stacking");
        w.Buildings.Remove(second);
        bench.Town=away.Number;
        Equal(Progress()/baseline,1,"other town");
        bench.Town=home.Number;
        shrine.Dismantling=true;
        Check(false,"dismantling");
        shrine.Dismantling=false;
        shrine.Destroyed=true;
        Check(false,"destroyed");
        shrine.Destroyed=false;
        shrine.Owner=owner+1;
        Check(false,"foreign");
        shrine.Owner=owner;
        aura.Ready(w,true);
        Check(true,"reloaded");
        w.Buildings.Remove(shrine);
        Check(false,"removed");
        Console.WriteLine("Inari: production x1.20, actual XP x1.10, range, owner, reload and removal OK");
    }
}
