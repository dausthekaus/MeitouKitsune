using System;
using System.Linq;
using System.Numerics;
using HarmonyLib;
using Meitou.Data;
using Meitou.Data.World;
using Meitou.Simulation;
using Meitou.Simulation.Bodies;
using Meitou.Simulation.Crime;
using Meitou.Simulation.Dialogue;
using Meitou.Simulation.Population;
using Meitou.Simulation.Factions;
using MeitouKitsune;

static class RoadTest {
 public static void Run(GameDatabase db){
    var data=PopulationData.Create(db,new[]{new TownPlacement("test",RoadLine.Lagoon,Vector3.Zero,null)});
    var police=new CrimeSystem(data.Relations);
    using var w=new World(new WorldSettings{Seed=91,Threads=1,PublishSnapshots=false},new OpenGroundWalkability((_,_)=>0),new ITickSystem[]{police});
    var party=new Squad{Id=1,TemplateId="test",Faction=data.PlayerFaction};
    w.Player.Faction=data.PlayerFaction;
    w.Squads.Add(party);
    var race=data.Bodies.Race(db.Find("1-Meitou Kitsune.mod"));
    CharacterCold Person(string id,bool player,int faction)=>new CharacterCold{Name=id,RecordId=id,Race=race,IsPlayer=player,SquadId=player?1:-1,Faction=faction,Medical=MedicalState.Create(race,20)};
    foreach(var id in new[]{SinoriaIds.Christina,SinoriaIds.Kaede,SinoriaIds.Misaki,SinoriaIds.Chihaya})
        party.Members.Add(w.Characters.Spawn(new CharacterHot{Health=100},Person(id,true,party.Faction),0));
    var npc=Person("witness",false,data.FactionIndex("58229-Dialogue.mod"));
    w.Characters.Spawn(new CharacterHot{Health=100,Position=new Vector3(0,0,10)},npc,0);
    w.TellReady(false);
    w.RunTick(false);
    var state=new RoadTalk();
    var alerts=AccessTools.Method(typeof(RoadTalk),"Alerts");
    var talk=AccessTools.Method(typeof(RoadTalk),"TrySpeak");
    string Speak(double hours){
        w.GameHours+=hours;
        var speech=new DialogueSystem(data);
        var args=new object[]{speech,w,data};
        alerts.Invoke(state,args);
        talk.Invoke(state,args);
        return speech.PublishSpeech().FirstOrDefault()?.Text??"";
    }
    bool Is(string text,string scene)=>RoadLine.All.Any(l=>l.Scene==scene && l.First==text);
    var lagoon=new[]{Speak(0),Speak(6.1),Speak(6.1),Speak(6.1)};
    if(lagoon.Any(t=>!Is(t,RoadLine.Lagoon)) || lagoon.Distinct().Count()!=3 || lagoon[0]!=lagoon[3])
        throw new Exception("Lagoon replay "+string.Join(" / ",lagoon));
    if(Speak(1)!="")throw new Exception("Anti-Slaver misidentified");
    npc.Faction=data.FactionIndex("1084-gamedata.base");
    if(!Is(Speak(1),"slavers") || Speak(1)!="")throw new Exception("Slave trader encounter or cooldown");
    npc.SlaveState=1;
    if(!Is(Speak(2.1),"slaves"))throw new Exception("Enslaved NPC encounter");
    Console.WriteLine("Replay OK: three Lagoon scenes rotate and repeat, slavers, slaves and Anti-Slavers");
 }
}
