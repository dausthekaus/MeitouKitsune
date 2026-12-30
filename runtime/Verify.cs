using Meitou.Data.Gameplay.Construction;
using System;
using System.IO;
using System.Linq;
using Meitou.Data;
using Meitou.Data.Fcs;
using Meitou.Data.Gameplay.Bodies;
using Meitou.Data.Characters;
using HarmonyLib;
using MeitouKitsune;
class Verify {
 static void WorldTest(GameDatabase db,string game){
    const string id="15-Meitou Kitsune.mod",folder="mod/Meitou Kitsune/";
    foreach(string part in new[]{"Kosode","Hakama","KitsuneMask"})
    foreach(string suffix in new[]{"","_F"}){
        var mesh=Meitou.Data.Ogre.OgreMeshReader.ReadFile(folder+part+suffix+".mesh");
        if(mesh.SubMeshes.Single().BoneAssignments.Count()==0)throw new Exception("Missing garment weights");
    }
    var building=BuildingBuildData.From(db.Find(id),db);
    if(!ResearchGate.Unlocked(db,new[]{"5359-gamedata.base"}).Contains(id) ||
       !building.IsExteriorFurniture || !building.Materials.Select(m=>m.Required).SequenceEqual(new float[]{16,8,2}))
        throw new Exception("Shrine unlock or recipe");
    Meitou.Data.Ogre.OgreMeshReader.ReadFile(folder+"Inari.mesh");
    if(Meitou.Data.Physics.CollisionFile.ReadFile(folder+"Inari.xml").Shapes.Count!=6)
        throw new Exception("Shrine collision");
    var merged=FcsReader.ReadFile(Environment.GetEnvironmentVariable("CHECK_FCS") ?? folder+"Meitou Kitsune.mod");
    Escort.Install(new Harmony("meitou-kitsune-escort-test"));
    RoadTalk.Install(new Harmony("meitou-kitsune-road-test"));
    SinoriaTest.Run(db,game,merged);
    BlessingTest.Run(db);
    PatrolTest.Run(db);
    RoadTest.Run(db);
    // Workshop can reorder records. Optional animation links are checked against Greenlander below.
    foreach(var record in merged.Records)
        foreach(var link in record.References.Where(x=>record.StringId!="1-Meitou Kitsune.mod" || x.Key!="animation files").SelectMany(x=>x.Value))
            if(db.Find(link.TargetStringId)==null)throw new Exception($"Missing {link.TargetStringId} on {record.Name}");
    Console.WriteLine("Inari OK: initial research, construction, mesh, collision, village references");
 }
 static void Main(){
 Console.WriteLine("Meitou API "+Meitou.Modding.ModApi.Version+" supports v2 "+Meitou.Modding.ModApi.Supports(2));
 var db=new GameDatabase();
 var steam=Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)+"/.local/share/Steam/steamapps/";
 string game=steam+"common/Kenshi/";
 foreach(var f in new[]{"gamedata.base","Newwworld.mod","Dialogue.mod","rebirth.mod"})
     db.Apply(FcsReader.ReadFile(game+"data/"+f),f);
 var active=Environment.GetEnvironmentVariable("CHECK_ACTIVE")=="1";
 var files=active ? File.ReadAllLines(game+"data/mods.cfg") :
     new[]{"Animation - Collection Pack.mod","AnimationOverhaul.mod","Immersive non-combat animations.mod","Meitou Kitsune.mod"};
 bool fullAnimationPack=new[]{"Animation - Collection Pack.mod","AnimationOverhaul.mod","Immersive non-combat animations.mod"}.All(mod=>files.Any(f=>f.Trim()==mod));
 var workshop=Directory.GetDirectories(steam+"workshop/content/233860");
 foreach(var name in files.Select(f=>f.Trim()).Where(f=>f.EndsWith(".mod"))){
     if(name=="Meitou Kitsune Village.mod")continue; // pre-migration config
     var local=Path.Combine(game,"mods",Path.GetFileNameWithoutExtension(name),name);
     var path=name=="Meitou Kitsune.mod" ? (Environment.GetEnvironmentVariable("CHECK_FCS") ?? "mod/Meitou Kitsune/"+name) :
         File.Exists(local) ? local : workshop.Select(dir=>Path.Combine(dir,name)).Single(File.Exists);
     Console.WriteLine("FCS "+name);
     db.Apply(FcsReader.ReadFile(path),name);
 }
 WorldTest(db,game);
 MovementTest.Run(steam,db);
 var rec=db.Find("1-Meitou Kitsune.mod");
 var baseRec=db.Find("17-gamedata.quack");
 foreach(var female in new[]{false,true}){
 var a=AnimationFiles.Of(db,rec,null,female);
 Console.WriteLine($"Animation links Kitsune {a.Count}, Greenlander {AnimationFiles.Of(db,baseRec,null,female).Count}");
 if(!a.SequenceEqual(AnimationFiles.Of(db,baseRec,null,female))||(fullAnimationPack && a.Count<3))throw new Exception("animation links");
 }
 var original=RaceData.From(baseRec,db).StatMultipliers;
 AccessTools.Method(typeof(Traits),"Install").Invoke(null,new object[]{new Harmony("meitou-kitsune-test")});
 var r=RaceData.From(rec,db);
 if(r.Anatomy.Count!=7||r.Anatomy.Any(x=>x.BaseHp!=125)||r.SpeedMinSkill!=77||r.SpeedMaxSkill!=132)throw new Exception("health/speed");
 foreach(var (i,rate) in new[]{(1,.9f),(10,1.25f),(25,1.20f),(3,.85f),(12,.85f),(16,1.1f),(17,1.15f),(18,1.1f),(21,.9f)}){
 Console.WriteLine($"{i} {r.StatMultipliers[i]}");
 if(r.StatMultipliers[i]!=rate||RaceData.From(baseRec,db).StatMultipliers[i]!=original[i])throw new Exception("rates");
 }
 }
}
