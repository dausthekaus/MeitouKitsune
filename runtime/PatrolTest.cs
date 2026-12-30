using Meitou.Simulation.Player;
using System;
using System.Linq;
using System.Numerics;
using HarmonyLib;
using Meitou.Data;
using Meitou.Data.Fcs;
using Meitou.Data.World;
using Meitou.Data.Gameplay;
using Meitou.Simulation;
using Meitou.Simulation.Bodies;
using Meitou.Simulation.Crime;
using Meitou.Simulation.Dialogue;
using Meitou.Simulation.Kidnap;
using Meitou.Simulation.Population;
using Meitou.Simulation.Factions;
using MeitouKitsune;
static class PatrolTest {
 static int attacks;
 static CharacterId victim;
 static bool ObserveAttack(CharacterId __3){attacks++;victim=__3;return false;}
 public static void Run(GameDatabase db){
    var town=db.OfType(FcsRecordType.Town).Select(TownData.From).First(t=>t.Faction=="1083-gamedata.base" && (int)t.Type==2);
    var data=PopulationData.Create(db,new[]{new TownPlacement("test",town.Id,Vector3.Zero,null)});
    var police=new CrimeSystem(data.Relations);
    var pop=new PopulationSystem(data);
    var walls=new TownDutySystem(data,pop,null);

    using var w=new World(new WorldSettings{Seed=91,Threads=1,PublishSnapshots=false},new OpenGroundWalkability((_,_)=>0),new ITickSystem[]{police,walls});
    var party=new Squad{Id=1,TemplateId="test",Faction=data.PlayerFaction};
    w.Player.Faction=data.PlayerFaction;
    w.Squads.Add(party);
    var race=data.Bodies.Race(db.Find("1-Meitou Kitsune.mod"));
    var fox=new CharacterCold{Name="Visitor",Race=race,IsPlayer=true,SquadId=1,Faction=party.Faction,Medical=MedicalState.Create(race,20)};
    var guard=new CharacterCold{Name="Guard",Race=race,NpcClass=FundamentalType.LawEnforcement,Faction=data.SiteFactions[0],Medical=MedicalState.Create(race,20)};
    var id=w.Characters.Spawn(new CharacterHot{Health=100,Position=new Vector3(0,0,10)},fox,0);
    party.Members.Add(id);
    var g=w.Characters.Spawn(new CharacterHot{Health=100},guard,0);
    var human=data.Bodies.Race(db.Find("17-gamedata.quack"));
    var man=new CharacterCold{Name="Escort",Race=human,IsPlayer=true,Faction=party.Faction,SquadId=1,
        Medical=MedicalState.Create(human,20),Appearance=(Meitou.Data.Characters.CharacterAppearance)
            Activator.CreateInstance(typeof(Meitou.Data.Characters.CharacterAppearance),true)};
    var ally=w.Characters.Spawn(new CharacterHot{Health=100,Position=new Vector3(10,0,10)},man,0);
    w.TellReady(false);
    w.RunTick(false);
    var state=new RoadTalk();
    var attack=AccessTools.Method(typeof(DialogueSystem),"Attack");
    var hook=new Harmony("meitou-kitsune-holy-test");
    hook.Patch(attack,prefix:new HarmonyMethod(typeof(PatrolTest),nameof(ObserveAttack)));
    try{
        var patrol=AccessTools.Method(typeof(RoadTalk),"Patrol");
        string Check(int ticks){
            for(int i=0;i<ticks;i++)w.RunTick(false);
            var current=new DialogueSystem(data);
            patrol.Invoke(state,new object[]{current,w,data});
            return current.PublishSpeech().FirstOrDefault()?.Text??"";
        }
        fox.Orders|=CharacterOrders.Sneak;
        if(Check(1)!="")throw new Exception("Unseen fox challenged");
        fox.Orders&=~CharacterOrders.Sneak;
        if(!Check(20).Contains("custodio") || Check(300)!="")throw new Exception("First warning");
        fox.Orders|=CharacterOrders.Sneak;
        if(Check(180)!="")throw new Exception("Lost sight");
        fox.Orders&=~CharacterOrders.Sneak;
        if(!Check(20).Contains("orejas"))throw new Exception("Detection restart");
        party.Members.Add(ally);
        if(Check(460)!="" || attacks!=0)throw new Exception("Human escort");
        party.Members.Remove(ally);
        if(!Check(20).Contains("orejas") || !Check(460).Contains("Último") || attacks!=0)throw new Exception("Second warning");
        w.Characters.Place(id.Slot,new Vector3(0,0,10000),0);
        if(Check(310)!="" || attacks!=0)throw new Exception("Left town");
        w.Characters.Place(id.Slot,new Vector3(0,0,10),0);
        if(!Check(20).Contains("orejas") || !Check(460).Contains("Último") || attacks!=0)throw new Exception("Return to town");
        if(!Check(310).Contains("Guardias") || attacks!=1 || victim!=id || Check(90)!="" || attacks!=1)
            throw new Exception("Attack on offender only");
        Console.WriteLine("HN patrol OK: "+town.Name+", escort, exit, stealth, sight reset, two warnings, one targeted attack");
    }finally{hook.Unpatch(attack,HarmonyPatchType.Prefix,hook.Id);}
 }
}
