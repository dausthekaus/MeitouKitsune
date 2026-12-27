using System;
using System.Linq;
using System.IO;
using Meitou.Data;
using Meitou.Data.Gameplay;
using Meitou.Data.Gameplay.Economy;
using Meitou.Data.World;
using Meitou.Data.Fcs;
using Meitou.Data.Characters;
using Meitou.Data.Gameplay.Dialogue;
using Meitou.Simulation.Factions;

static class SinoriaTest {
    const string Dir="mod/Meitou Kitsune Village/";
    static string Id(int n)=>n+"-Meitou Kitsune Village.mod";
    public static void Run(GameDatabase db,string game,FcsFile file){
        var town=TownData.From(db.Find(Id(2)));
        var start=NewGameStart.From(db.Find(Id(61)));
        if(town.Name!="Sinoria" || town.Residents.Count!=11 || town.BarSquads.Count!=4 ||
           start.Towns.Single().Id!=town.Id || start.Money!=30000 || start.ForceRace.Single().Id!="1-Meitou Kitsune.mod")
            throw new Exception("Sinoria town or start");
        var party=SquadTemplate.From(db.Find(start.Squad.Single().Id));
        foreach(float mult in new[]{.5f,1f,3f}){
            var plan=SquadFactory.Plan(db,party,mult,10,7);
            if(!plan.Members.Select(m=>m.RecordId).SequenceEqual(new[]{Id(6),Id(30),Id(31),Id(32)}))
                throw new Exception("Unexpected escort: "+string.Join(",",plan.Members.Select(m=>m.RecordId)));
        }
        foreach(var entry in town.BarSquads){
            var guest=SquadTemplate.From(db.Find(entry.Id));
            var person=db.Find(guest.Squad.Single().Id);
            if(person.GetBool("unique")!=(person.StringId==Id(6)) || person.GetInt("combat stats")>=25 ||
                person.GetInt("NPC class")!=9 || entry.V0!=1 || entry.V1!=100)
                throw new Exception("Recruit "+person.Name);
        }
        foreach(var (name,head) in new[]{("Kiria",12),("Christina",13)}){
            var body=AppearanceFile.Read(Dir+name+".bod2");
            if(!body.Female || body.HeadId!=head+"-Meitou Kitsune.mod" || body.HairId!="14-Meitou Kitsune.mod")throw new Exception(name);
        }
        var dialogues=new DialogueDatabase(db);
        foreach(var (person,group,action) in new[]{(7,44,1),(8,43,1),(9,45,1),(6,52,18),(15,53,18),(16,54,18),(17,55,18)}){
            var talk=dialogues.SetFor(Id(person),Id(group),action==1,false,false).For(1).Single();
            var choice=talk.Children.Single().Children.First();
            var answer=action==1 ? choice : choice.Children.Single();
            if(choice.Speaker!=Talker.Target || answer.Effects.Single().Action!=action ||
               (action==18 && talk.Conditions.Single().Condition!=77))throw new Exception("Dialogue: "+person);
        }
        if(Environment.GetEnvironmentVariable("CHECK_INSTALLED")=="1"){
            foreach(var (person,face) in new[]{(5,12),(6,13)}){
                var look=CharacterAppearance.Build(db,game,Id(person),new CharacterOptions{Seed=77,Faction=Id(1)});
                Console.WriteLine($"{look.Head?.Name} hair {look.Hair?.Name} {look.HairColour}");
                if(look.Head?.StringId!=face+"-Meitou Kitsune.mod" || look.Hair?.StringId!="14-Meitou Kitsune.mod" ||
                    !look.Female || (person==5 && look.HairColour.X<3*look.HairColour.Y)) throw new Exception("NPC appearance");
            }
        }
        var stock=VendorList.From(db,db.Find(Id(40)));
        if(stock.Entries.Count!=9 || stock.Manufacturers.Single().Id!="1070-gamedata.base")
            throw new Exception("Katana inventory");
        var interiors=new GameDatabase();
        foreach(var layer in new[]{"","Newwworld/","Dialogue/","rebirth/"}){
            var path=game+"data/newland/leveldata/"+layer+"interiors.level";
            interiors.Apply(LevelFile.ReadFile(path).Data,path);
        }
        var layouts=new BuildingLayouts(db,interiors);
        var center=LevelFile.ReadFile(Dir+"leveldata/leveldata.level").Data.Records.SelectMany(r=>r.Instances).Single(x=>x.Target==town.Id);
        var placed=Directory.GetFiles(Dir+"leveldata","*.zone").SelectMany(path=>LevelFile.ReadFile(path).Data.Records)
            .SelectMany(r=>r.Instances).Where(p=>Math.Pow(p.Position.X-center.Position.X,2)+Math.Pow(p.Position.Z-center.Position.Z,2)<town.Radius*town.Radius)
            .Select(p=>p.Target).ToList();
        if(!placed.Contains("15-Meitou Kitsune.mod"))throw new Exception("Shrine missing");
        foreach(var home in town.Residents){
            var squad=SquadTemplate.From(db.Find(home.Id));
            if(home.Id==Id(43)||home.Id==Id(44)||home.Id==Id(45)){
                if(!squad.HasShop || squad.VendorMoney<35000) throw new Exception("Shop "+squad.Name);
            }
            var building=db.Find(squad.Buildings.Single().Id);
            if(!placed.Remove(building.StringId))throw new Exception("No building for "+squad.Name);
            if(building.StringId=="3006-Walls.mod")continue;
            var layout=layouts.Find(building,squad.LayoutInterior,false);
            if(layout==null)throw new Exception("No layout "+building.Name+"/"+squad.LayoutInterior+" available: "+string.Join(",",layouts.Names(building,false)));
            var contents=layouts.Items(layout).ToList();
            Console.WriteLine($"{squad.Name} / {building.Name} / {layout.Name} / {contents.Count}");
            if(contents.Count==0 || (home.Id==Id(46) && !contents.Any(c=>c.Building.Name.Contains("Generator"))))throw new Exception("Missing furniture");
        }
        Console.WriteLine("Sinoria OK, four starting characters, four recruits, shop stock, interiors and power");
    }
}
