using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Meitou.Simulation;
using Meitou.Simulation.Bodies;
using Meitou.Simulation.Production;

namespace MeitouKitsune;

// Derived from player buildings on each load. No saved multipliers or stat edits.
public sealed class Blessing : IWorldReady, IExperienceFilter
{
    public const string Shrine="15-Meitou Kitsune.mod";
    const float Work=1.20f, Learning=1.10f;
    static readonly ConditionalWeakTable<World,Blessing> worlds=new();
    readonly HashSet<int> active=new();
    long version=-1;
    int owner=-1;

    public static void Install(Harmony harmony){
        // Scale the skill contribution, never the elapsed time used for operating XP.
        foreach(string name in new[]{"CraftStep","ResearchStep","ProduceStep","HarvestStep","FurnaceStep"}){
            var method=AccessTools.Method(typeof(ProductionSystem),name);
            var arg=name=="FurnaceStep"?"dt":"s";
            if(method==null || !System.Array.Exists(method.GetParameters(),p=>p.Name==arg && p.ParameterType==typeof(float)))
                continue;
            harmony.Patch(method,prefix:new HarmonyMethod(typeof(Blessing),arg=="s"?nameof(Operate):nameof(Smelt)));
        }
    }

    public void Ready(World world,bool fromSave){
        worlds.Remove(world);
        worlds.Add(world,this);
        version=-1;
        Refresh(world);
    }

    // Refresh at serial boundaries only. Workers and XP filters only read the set.
    public void Inputs(World world,IReadOnlyList<SimCommand> commands)=>Refresh(world);
    public void SlowWorld(World world)=>Refresh(world);
    void Refresh(World world){
        var registry=world.Buildings;
        if(version==registry.Version && owner==world.Player.Faction)return;
        version=registry.Version;
        owner=world.Player.Faction;
        active.Clear();
        var sites=registry.All;
        for(int i=0;i<sites.Count;i++){
            var site=sites[i];
            if(site.Record!=Shrine || site.Owner!=owner || site.Town<=0 ||
               !site.Complete || site.Destroyed || site.Dismantling || site.Upgrading)continue;
            if(registry.FindTown(site.Town)?.Owner==owner)active.Add(site.Town);
        }
    }

    static bool Blessed(World world,Machine machine)=>
        worlds.TryGetValue(world,out var aura) && aura.active.Count!=0 &&
        world.Buildings.Find(machine.Site) is {} site && site.Owner==aura.owner && aura.active.Contains(site.Town);
    static void Operate(World __0,Machine m,ref float s){
        if(Blessed(__0,m))s*=Work;
    }
    static void Smelt(World __0,Machine m,ref float dt){
        if(Blessed(__0,m))dt*=Work;
    }

    public float Gain(World world,in ExperienceGain gain){
        var people=world.Characters;
        if(active.Count==0 || gain.Amount<=0 || !people.IsAlive(gain.Character) ||
           people.Cold(gain.Character.Slot)?.IsPlayer!=true)return gain.Amount;
        // The previous frame stays stable while parallel simulation tasks run.
        var position=people.Previous[gain.Character.Slot].Position;
        var towns=world.Buildings.Towns;
        float best=float.MaxValue;
        int nearest=0;
        for(int i=0;i<towns.Count;i++){
            var town=towns[i];
            if(town.Owner!=owner)continue;
            float x=position.X-town.Position.X,z=position.Z-town.Position.Z;
            float d=x*x+z*z;
            if(d<=town.Radius*town.Radius && d<best){best=d;nearest=town.Number;}
        }
        return active.Contains(nearest)?gain.Amount*Learning:gain.Amount;
    }
}
