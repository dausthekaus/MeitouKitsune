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
    const string Dir="mod/Meitou Kitsune/";
    static string Id(int n)=>SinoriaIds.Id(n);
    public static void Run(GameDatabase db,string game,FcsFile file){
        var town=TownData.From(db.Find(Id(2)));
        var grove=TownData.From(db.Find(Id(92)));
        if(grove.Name!="Santuario de las Nueve Colas" || grove.Id==town.Id ||
           (int)grove.Type!=9 || grove.NumCentrepoints!=1 || grove.Radius!=350 ||
           grove.Faction!=Id(1) || !grove.IsSecret || !grove.IsPublic ||
           grove.Residents.Single().Id!=Id(94) || grove.BarSquads.Count!=0)
            throw new Exception("Hidden Forest shrine definition");
        var markers=LevelFile.ReadFile(Dir+"leveldata/leveldata.level").Data.Records
            .SelectMany(r=>r.Instances).Count(i=>i.Target==grove.Id);
        if(markers!=1)throw new Exception("Duplicate shrine centre");
        Console.WriteLine($"{grove.Name} OK, radius {grove.Radius}, markers {markers}");
        var start=NewGameStart.From(db.Find(Id(61)));
        if(town.Name!="Sinoria" || town.Residents.Count!=15 || town.BarSquads.Count!=7 ||
           start.Towns.Single().Id!=town.Id || start.Money!=30000 || start.ForceRace.Single().Id!="1-Meitou Kitsune.mod")
            throw new Exception("Sinoria town or start");
        if(town.Residents.Single(r=>r.Id==Id(49)).V1<=town.Residents.Single(r=>r.Id==Id(45)).V1)throw new Exception("Storm House priority");
        var party=SquadTemplate.From(db.Find(start.Squad.Single().Id));
        foreach(int id in new[]{30,31,32})
            if(!db.Find(Id(id)).GetBool("unique") || db.Find(Id(id)).GetInt("female chance")!=100)throw new Exception("Escort "+id);
        foreach(var template in new[]{party,SquadTemplate.From(db.Find(Id(52)))})
        foreach(float mult in new[]{.5f,1f,3f}){
            var plan=SquadFactory.Plan(db,template,mult,10,7);
            if(!plan.Members.Select(m=>m.RecordId).SequenceEqual(new[]{Id(6),Id(30),Id(31),Id(32)}))
                throw new Exception("Unexpected escort: "+string.Join(",",plan.Members.Select(m=>m.RecordId)));
        }
        foreach(var entry in town.BarSquads){
            var guest=SquadTemplate.From(db.Find(entry.Id));
            var person=db.Find(guest.Id==Id(52)?Id(6):guest.Squad.Single().Id);
            if(person.GetBool("unique")!=(person.StringId==Id(6)) || person.GetInt("combat stats")>=25 ||
                person.GetInt("NPC class")!=9 || entry.V0!=1 || entry.V1!=100)
                throw new Exception("Recruit "+person.Name);
        }
        foreach(var (name,head) in new[]{("Kiria",12),("Christina",13)}){
            var body=AppearanceFile.Read(Dir+name+".bod2");
            if(!body.Female || body.HeadId!=head+"-Meitou Kitsune.mod" || body.HairId!="14-Meitou Kitsune.mod")throw new Exception(name);
        }
        if(Meitou.Data.Gameplay.Bodies.StatsData.Read(db.Find(Id(87)))[9]!=55 ||
           !db.Find(Id(81)).GetReferences("clothing").Any(r=>r.TargetStringId=="18-Meitou Kitsune.mod"))
            throw new Exception("Miko healer");
        var dialogues=new DialogueDatabase(db);
        foreach(var greeting in dialogues.Node(Id(120)).Children)
            if(!greeting.Children.Any(child=>child.StringId==Id(1500)))throw new Exception("Missing temple offer");
        if(start.FactionRelations.Single(r=>r.Id==Id(1)).V0!=75)
            throw new Exception("Sinoria alliance");
        foreach(var (n,cost,gain) in new[]{(1504,1000,2),(1506,5000,10),(1508,15000,30)}){
            var offer=dialogues.Node(Id(n));
            var paid=offer.Children.Single();
            foreach(var line in new[]{offer,paid})
                if(!line.Conditions.Any(c=>c.Condition==2 && c.CompareBy==2 && c.Value==cost))
                    throw new Exception("Kiria funds");
            if(paid.Cost!=cost || paid.Effects.Single().Action!=8 || paid.ChangeRelations.Single()!=(Id(1),gain))
                throw new Exception("Kiria donation");
        }
        foreach(string template in new[]{"18881-rebirth.mod","97858-rebirth.mod"}){
            var guardTalk=dialogues.SetFor("18880-rebirth.mod",template,true,false,false);
            if(!guardTalk.For(3).Any(d=>d.StringId==Id(1520)) || !guardTalk.For(1).Any(d=>d.StringId==Id(1521))
                || !guardTalk.For(3).Any(d=>d.StringId=="53178-Dialogue.mod"))
                throw new Exception("Holy guard dialogue "+template);
        }
        if(!MeitouKitsune.Escort.CanVouch("17-gamedata.quack",3600) ||
           !MeitouKitsune.Escort.CanVouch("18019-gamedata.base",20) ||
           MeitouKitsune.Escort.CanVouch("1-Meitou Kitsune.mod",1) ||
           MeitouKitsune.Escort.CanVouch("17-gamedata.quack",3601) ||
           dialogues.Node(Id(1522)).Effects.Single().Action!=2 || dialogues.Node(Id(1531)).Effects.Single().Action!=55)
            throw new Exception("Holy gate policy");
        Console.WriteLine("Kiria, start alliance and holy gate events OK");
        var hub=TownData.From(db.Find(RoadLine.Hub));
        if(hub.BarSquads.Count(s=>s.Id==Id(91))!=1 || !hub.BarSquads.Any(s=>s.Id=="58290-Dialogue.mod") ||
           !db.Find(Id(90)).GetBool("unique") || SquadTemplate.From(db.Find(Id(91))).Squad.Single().Id!=Id(90))
            throw new Exception("Mikoto / The Hub");
        var traveller=AppearanceFile.Read(Dir+"Mikoto.bod2");
        if(!traveller.Female || traveller.HeadId!="6-Meitou Kitsune.mod" || traveller.HairId!="2-Meitou Kitsune.mod")
            throw new Exception("Mikoto appearance");
        var intro=dialogues.SetFor(Id(90),Id(91),false,false,false).For(1).Single();
        if(intro.Children.Count!=2 || intro.Children.Any(c=>c.Children.Count!=4))throw new Exception("Mikoto greetings");
        var pay=dialogues.Node(Id(1211));
        var hired=pay.Children.Single();
        foreach(var node in new[]{pay,hired})
            if(!node.Conditions.Any(c=>c.Condition==2 && c.CompareBy==2 && c.Value==6000) ||
               !node.Conditions.Any(c=>c.Condition==77 && c.Value==1))throw new Exception("Mikoto price or cap");
        if(!hired.Effects.Select(e=>e.Action).SequenceEqual(new[]{18,8}) || hired.Cost!=6000)
            throw new Exception("Mikoto join and payment");
        const string mask="25-Meitou Kitsune.mod";
        if(db.Find(mask).GetInt("slot")!=3 || db.Find(mask).GetBool("hide hair",true) ||
           !file.Records.Where(r=>r.References.Values.SelectMany(t=>t).Any(t=>t.TargetStringId==mask))
            .Select(r=>r.StringId).ToHashSet().SetEquals(new[]{Id(6),Id(75),Id(79),Id(80),Id(81)}))
            throw new Exception("Ceremonial mask distribution");
        Console.WriteLine("Mikoto OK, The Hub, preset, recruitment, ceremonial mask");
        var visit=dialogues.SetFor(Id(93),Id(94),false,false,false).For(1).Single();
        if(visit.Children.Count!=2 || dialogues.Node(Id(1301)).Children.Count!=6 ||
            dialogues.Node(Id(1302)).Children.Count!=7 || !dialogues.Node(Id(1302)).IsCharacter.SetEquals(new[]{Id(6)}))
            throw new Exception("Ran dialogue");
        foreach(var (n,price) in new[]{(1345,100000),(1350,50000)}){
            var agree=dialogues.Node(Id(n));
            var recruited=agree.Children.Single();
            foreach(var node in new[]{agree,recruited})
                if(!node.Conditions.Any(c=>c.Condition==2 && c.CompareBy==2 && c.Value==price))
                    throw new Exception("Ran funds");
            if(!recruited.Effects.Select(e=>e.Action).SequenceEqual(new[]{18,8}) || recruited.Cost!=price)
                throw new Exception("Ran join and payment");
        }
        var abilities=Meitou.Data.Gameplay.Bodies.StatsData.Read(db.Find(Id(95)));
        if(abilities[25]!=84 || abilities[19]!=84 || abilities[9]!=80 || abilities[2]!=78 || abilities[18]!=82 ||
           db.Find(Id(93)).GetReferences("stats").Single().TargetStringId!=Id(95))
            throw new Exception("Ran stats");
        for(ulong seed=0;seed<256;seed++)
            if(Meitou.Simulation.Dialogue.Personality.Roll(db,Id(93),Id(1),seed*7193)!=11)
                throw new Exception("Ran personality");
        Console.WriteLine("Ran dialogue, Warm/Kind and skills OK");
        foreach(var scene in RoadLine.All){
            var root=dialogues.Node(Id(scene.Id));
            if(root.OnceOnly || root.CooldownHours!=6)throw new Exception("Road dialogue replay "+scene.Id);
            var first=root.Children.Single();
            var reply=first.Children.Single();
            if(!root.Monologue || !root.IsCharacter.Contains(Id(scene.Speaker)) || first.Speaker!=Talker.Me || reply.Speaker!=Talker.Target || reply.Children.Single().Speaker!=Talker.Me || reply.Texts.Single()!=scene.Reply)throw new Exception("Road dialogue "+scene.Id);
        }
        foreach(var alert in RoadLine.Alerts)
            if(dialogues.Node(Id(alert.Id)).Children.Single().Texts.Count!=2)throw new Exception("Combat alert");
        for(ulong seed=0;seed<256;seed++)
            if(Meitou.Simulation.Dialogue.Personality.Roll(db,Id(6),seed%2==0?Id(1):null,seed*7193)!=11)
                throw new Exception("Christina personality");
        foreach(int number in new[]{6,30,31,32}){
            var saved=new Meitou.Simulation.CharacterCold{RecordId=Id(number),Personality=2};
            var expected=number==6?11:2;
            if(Meitou.Simulation.Dialogue.Personality.Of(null,db,default,saved,null)!=expected ||
               Meitou.Simulation.Dialogue.Personality.Peek(null,db,default,saved,null)!=expected)
                throw new Exception("Saved personality "+number);
            var set=dialogues.SetFor(Id(number),Id(60),number==6,true,false);
            int package=number==6?640:650+10*(number-30);
            if(!set.For(18).Any(d=>d.Record.StringId==Id(package+1)) ||
               !set.For(21).Any(d=>d.Record.StringId==Id(package+3)))
                throw new Exception("Companion dialogue "+number);
        }
        foreach(var opening in dialogues.SetFor(Id(6),Id(52),true,false,false).For(1).Single().Children){
            if(opening.Children.Count!=5)throw new Exception("Christina questions");
            for(int i=0;i<3;i++){
                var question=opening.Children[i+1];
                var aside=question.Children.First();
                if(!aside.Interjection || !aside.IsCharacter.Contains(Id(30+i)) ||
                   aside.Children.Single().Children.Single()!=question.Children.Last() ||
                   !question.Children.Last().Children.Contains(opening.Children.First()))
                    throw new Exception("Guard interjection "+i);
            }
        }
        const string fox="1-Meitou Kitsune.mod";
        var selection=PlayableRaces.Of(db).Single(g=>g.Races.Any(r=>r.StringId==fox));
        if(selection.Group.StringId!="24-Meitou Kitsune.mod" || selection.Races.Count!=1 ||
           dialogues.RaceMatches("17-gamedata.quack",fox) || dialogues.RaceMatches(fox,"17-gamedata.quack"))
            throw new Exception("Race group");
        foreach(var token in new[]{"RACENAME","RACENAMEHIVE","MERACE"}){
            var lines=dialogues.WordSwap(token).Children;
            string Resolve(string speaker,string listener)=>lines.First(line=>
                (line.MyRace.Count==0 || dialogues.RaceMatches(speaker,line.MyRace)) &&
                (line.TargetRace.Count==0 || dialogues.RaceMatches(listener,line.TargetRace))).Texts.First();
            const string human="17-gamedata.quack";
            bool self=token=="MERACE";
            if(Resolve(self?fox:human,self?human:fox)!="Kitsune" ||
               !Resolve(self?human:fox,self?fox:human).Equals("human",StringComparison.OrdinalIgnoreCase) ||
               !lines.Any(l=>l.Texts.Any(t=>t.Equals("shek",StringComparison.OrdinalIgnoreCase))))
                throw new Exception("Race word swap "+token);
        }
        Console.WriteLine("Kitsune, Human and Shek word swaps OK");
        foreach(int person in new[]{6,79,80,81}){
            int first=person==6?21:18;
            var gear=db.Find(Id(person)).GetReferences("clothing").Select(r=>r.TargetStringId);
            if(!gear.Take(2).SequenceEqual(new[]{first+"-Meitou Kitsune.mod",(first+1)+"-Meitou Kitsune.mod"}))
                throw new Exception("Miko outfit");
        }
        foreach(var (person,group,action) in new[]{(7,44,1),(62,50,1),(63,56,1),(64,57,1),(65,58,1),(8,43,1),(9,45,1),(6,52,18),(15,53,18),(16,54,18),(17,55,18),(81,84,18),(82,85,18),(83,86,18)}){
            var talk=dialogues.SetFor(Id(person),Id(group),action==1,false,false).For(1).Single();
            if(talk.Children.Count!=2 || !talk.Children.First().TargetRace.SetEquals(new[]{"1-Meitou Kitsune.mod"}) || talk.Children.Last().TargetRace.Count!=0) throw new Exception("Greetings");
            foreach(var opening in talk.Children){
                var choice=opening.Children.First();
                var answer=action==1 ? choice : choice.Children.Single();
                if(choice.Speaker!=Talker.Target || answer.Effects.Single().Action!=action ||
                   (action==18 && talk.Conditions.Single().Condition!=77))throw new Exception("Dialogue: "+person);
            }
        }
        if(Environment.GetEnvironmentVariable("CHECK_INSTALLED")=="1"){
            foreach(int id in new[]{30,31,32})
                foreach(int seed in new[]{1,53,771}){
                    var look=CharacterAppearance.Build(db,game,Id(id),new CharacterOptions{Seed=seed,Faction=Id(1)});
                    if(!look.Female || look.Race.StringId!=fox)throw new Exception("Escort appearance "+id);
                }
            foreach(int person in new[]{6,79,80,81}){
                var dressed=CharacterAppearance.Build(db,game,Id(person),new CharacterOptions{Seed=77,Faction=Id(1)});
                int first=person==6?21:18;
                var worn=dressed.Parts.Select(p=>p.Record.StringId).ToArray();
                Console.WriteLine("Dressed "+person+" "+string.Join(",",worn));
                if(!worn.Contains(mask) || dressed.Hair==null || !worn.Contains(first+"-Meitou Kitsune.mod") || !worn.Contains((first+1)+"-Meitou Kitsune.mod"))
                    throw new Exception("Missing rendered clothing");
            }
            foreach(var (person,face) in new[]{(5,12),(6,13),(90,6),(93,31)}){
                var look=CharacterAppearance.Build(db,game,Id(person),new CharacterOptions{Seed=77,Faction=Id(1)});
                Console.WriteLine($"{look.Head?.Name} hair {look.Hair?.Name} {look.HairColour}");
                if(look.Head?.StringId!=face+"-Meitou Kitsune.mod" || look.Hair?.StringId!=(person==90?2:person==93?28:14)+"-Meitou Kitsune.mod" ||
                    !look.Female || (person==6 && look.HairColour.Z<2*look.HairColour.X) || (person==5 && look.HairColour.X<3*look.HairColour.Y)) throw new Exception("NPC appearance");
            }
        }
        var shop=VendorList.From(db,db.Find(Id(75)));
        if(!db.Find(Id(58)).GetReferences("vendors").Any(v=>v.TargetStringId==shop.Id) ||
            !shop.Entries.Where(e=>e.Type==FcsRecordType.Armour && e.Weight>0).Select(e=>e.Id)
                .ToHashSet().SetEquals(new[]{18,19,21,22,25}.Select(i=>i+"-Meitou Kitsune.mod")))
            throw new Exception("Emi ceremonial stock");
        Console.WriteLine("Emi stocks both Miko outfits and ceremonial mask");
        foreach(var (seller,list,item,opening,question,unit,uc,shek) in new[]{
            (58,1601,1600,210,1608,900,2025,2250),(44,1607,1606,130,1604,1800,3600,4500)}){
            var goods=Id(item);
            var trader=SquadTemplate.From(db.Find(Id(seller)));
            if(trader.VendorsRefreshTime!=24 || trader.Vendors.Count!=2 || !trader.Vendors.Any(v=>v.Id==Id(list)) ||
               VendorList.From(db,db.Find(Id(list))).Entries.Single().Id!=goods || !db.Find(goods).GetBool("trade item") ||
               trader.Vendors.SelectMany(v=>VendorList.From(db,db.Find(v.Id)).Entries).Any(e=>e.Id==Id(item==1600?1606:1600)))
                throw new Exception("Export stock "+seller);
            if(dialogues.Node(Id(opening)).Children.Any(g=>!g.Children.Any(c=>c.StringId==Id(question))))
                throw new Exception("Missing route dialogue "+seller);
            int priceBase=ItemValue.Of(db,db.Find(goods),0,true,PriceConstants.FromDatabase(db));
            foreach(var (owner,target) in new[]{("defaultEmpireFactionSID",uc),("11624-Dialogue (10).mod",shek)}){
                var culture=TradeCulture.From(db,FactionData.From(db.Find(owner)).TradeCulture);
                if(culture==null || !culture.TryPrice(goods,out float mult) || priceBase!=unit || priceBase*mult!=target)
                    throw new Exception("Cargo price "+owner);
                Console.WriteLine($"{db.Find(goods).Name} {owner} {priceBase} -> {priceBase*mult}");
            }
        }
        var counts=Enumerable.Range(1,512).Select(i=>MeitouKitsune.Escort.ExportCount(16,i)).ToHashSet();
        if(!counts.SetEquals(Enumerable.Range(5,16)))throw new Exception("Export range");
        var samurai=dialogues.SetFor("52328-rebirth.mod","1196-gamedata.base",true,false,false);
        if(!samurai.For(3).Any(d=>d.StringId==Id(1610)) || !samurai.For(3).Any(d=>d.StringId=="9657-Dialogue.mod"))
            throw new Exception("Empire searches");
        foreach(var (parent,n,price) in new[]{(6698,1620,1500),(52154,1621,1500),(9473,1622,1500),(52164,1623,1500),
                (9499,1624,1500),(9490,1625,1500),(52457,1626,1875),(52503,1627,2250),(53950,1628,375),(53952,1629,375)}){
            var deal=dialogues.Node(parent+"-Dialogue.mod").Children.Single(c=>c.StringId==Id(n));
            if(!deal.TargetRace.SetEquals(new[]{fox}) || !deal.MyFaction.Contains("defaultEmpireFactionSID") ||
               !deal.Conditions.Any(c=>c.Condition==2 && c.CompareBy==2 && c.Value==price) ||
               !deal.Children.Any(c=>c.Cost==price) || deal.Children.Any(c=>c.Cost>0 && c.Cost!=price))
                throw new Exception("Counteroffer "+n);
            if(n==1620 && !deal.Children.Any(c=>c.StringId=="9479-Dialogue.mod"))
                throw new Exception("Missing honest guard");
        }
        Console.WriteLine("UC counteroffers and gate searches OK");
        var stock=VendorList.From(db,db.Find(Id(40)));
        if(stock.Entries.Count!=9 || stock.Manufacturers.Single().Id!="1070-gamedata.base")
            throw new Exception("Katana inventory");
        var ranged=VendorList.From(db,db.Find(Id(74)));
        if(ranged.Entries.Count(e=>e.Type==FcsRecordType.Crossbow)!=6 ||
           ranged.Entries.Count(e=>e.Type==FcsRecordType.Item)!=4 ||
           SquadTemplate.From(db.Find(Id(50))).CrossbowLevels!=4 ||
           SquadTemplate.From(db.Find(Id(56))).RoboticsLevels!=4)throw new Exception("Shop grades or bolts");
        var guard=SquadTemplate.From(db.Find(Id(51)));
        if(guard.Squad2.Count!=4 || guard.AiPackages.Single().Id!=Id(77) ||
           db.Find(Id(77)).GetReferences("Squad2 AI Goals").First().TargetStringId!="5219-gamedata.base")
            throw new Exception("Turret crew");
        var interiors=new GameDatabase();
        foreach(var layer in new[]{"","Newwworld/","Dialogue/","rebirth/"}){
            var path=game+"data/newland/leveldata/"+layer+"interiors.level";
            interiors.Apply(LevelFile.ReadFile(path).Data,path);
        }
        var layouts=new BuildingLayouts(db,interiors);
        var sanctuary=LevelFile.ReadFile(Dir+"leveldata/leveldata.level").Data.Records.SelectMany(r=>r.Instances).Single(x=>x.Target==grove.Id);
        var clearing=LevelFile.ReadFile(Dir+"leveldata/zone.24.14.zone").Data.Records.SelectMany(r=>r.Instances)
            .Where(p=>Math.Pow(p.Position.X-sanctuary.Position.X,2)+Math.Pow(p.Position.Z-sanctuary.Position.Z,2)<grove.Radius*grove.Radius)
            .Select(p=>p.Target).OrderBy(x=>x).ToArray();
        if(!clearing.SequenceEqual(new[]{"15-Meitou Kitsune.mod","4092-TwoStorey.mod","4104-D-TwoStorey.mod"}))
            throw new Exception("Hidden Forest buildings");
        var resident=SquadTemplate.From(db.Find(Id(94)));
        foreach(float multiplier in new[]{.5f,1f,3f})
            if(SquadFactory.Plan(db,resident,multiplier,10,7).Members.Single().RecordId!=Id(93) ||
               !db.Find(Id(93)).GetBool("unique") || resident.Buildings.Single().Id!="4092-TwoStorey.mod")
                throw new Exception("Ran residence");
        var house=layouts.Find(db.Find(resident.Buildings.Single().Id),resident.LayoutInterior,false);
        var contentsRan=layouts.Items(house).Select(i=>i.Building.Name).ToArray();
        Console.WriteLine("Ran furniture: "+string.Join(", ",contentsRan));
        if(!contentsRan.Any(x=>x.Contains("Bed",StringComparison.OrdinalIgnoreCase)))throw new Exception("No bed for Ran");
        var center=LevelFile.ReadFile(Dir+"leveldata/leveldata.level").Data.Records.SelectMany(r=>r.Instances).Single(x=>x.Target==town.Id);
        var placed=Directory.GetFiles(Dir+"leveldata","*.zone").SelectMany(path=>LevelFile.ReadFile(path).Data.Records)
            .SelectMany(r=>r.Instances).Where(p=>Math.Pow(p.Position.X-center.Position.X,2)+Math.Pow(p.Position.Z-center.Position.Z,2)<town.Radius*town.Radius)
            .Select(p=>p.Target).ToList();
        var west=LevelFile.ReadFile(Dir+"leveldata/zone.28.7.zone").Data.Records;
        if(west.Any(r=>r.StringId=="1-zone28.7-INGAME-S23"||r.StringId=="2-zone28.7-INGAME-S23") ||
           west.SelectMany(r=>r.Instances).Single(p=>p.Target=="56171-Newwworld.mod").Id!="38-zone28.7-INGAME" ||
           placed.Count(x=>x=="47752-rebirth.mod")!=4 || placed.Count(x=>x=="2829-Walls.mod")!=2)
            throw new Exception("West zone");
        if(placed.Count!=71)throw new Exception("Sinoria radius or zone contents");
        if(!placed.Contains("15-Meitou Kitsune.mod"))throw new Exception("Shrine missing");
        foreach(var home in town.Residents){
            var squad=SquadTemplate.From(db.Find(home.Id));
            if(new[]{43,44,45,50,56,57,58}.Any(n=>home.Id==Id(n))){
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
        Console.WriteLine("Sinoria OK, four starting characters, six common recruits plus Christina, shop stock, interiors and power");
    }
}
