using System;
using System.Linq;
using Meitou.Data;
using Meitou.Data.Fcs;
using Meitou.Data.Gameplay.Bodies;
using Meitou.Data.Characters;
using HarmonyLib;
using MeitouKitsune;
class Verify {
 static void Main(){
 Console.WriteLine("Meitou API "+Meitou.Modding.ModApi.Version+" supports v2 "+Meitou.Modding.ModApi.Supports(2));
 var db=new GameDatabase();
 var steam=Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)+"/.local/share/Steam/steamapps/";
 foreach(var f in new[]{"common/Kenshi/data/gamedata.base","common/Kenshi/data/Newwworld.mod","common/Kenshi/data/Dialogue.mod","common/Kenshi/data/rebirth.mod","workshop/content/233860/3066628535/Animation - Collection Pack.mod","workshop/content/233860/1630760930/AnimationOverhaul.mod","workshop/content/233860/2692142481/Immersive non-combat animations.mod"}){
 db.Apply(FcsReader.ReadFile(steam+f),System.IO.Path.GetFileName(f));
 }
 db.Apply(FcsReader.ReadFile("mod/Meitou Kitsune/Meitou Kitsune.mod"),"Meitou Kitsune.mod");
 MovementTest.Run(steam,db);
 var rec=db.Find("1-Meitou Kitsune.mod");
 var baseRec=db.Find("17-gamedata.quack");
 foreach(var female in new[]{false,true}){
 var a=AnimationFiles.Of(db,rec,null,female);
 Console.WriteLine(string.Join(",",a));
 if(!a.SequenceEqual(AnimationFiles.Of(db,baseRec,null,female))||a.Count<3)throw new Exception("animation links");
 }
 AccessTools.Method(typeof(Traits),"Install").Invoke(null,new object[]{new Harmony("meitou-kitsune-test")});
 var r=RaceData.From(rec,db);
 if(r.Anatomy.Count!=7||r.Anatomy.Any(x=>x.BaseHp!=125)||r.SpeedMinSkill!=77||r.SpeedMaxSkill!=132)throw new Exception("health/speed");
 foreach(var (i,rate) in new[]{(1,.9f),(10,1.1f),(16,1.1f),(17,1.15f),(18,1.1f),(21,.9f)}){
 Console.WriteLine($"{i} {r.StatMultipliers[i]}");
 if(r.StatMultipliers[i]!=rate||RaceData.From(baseRec,db).StatMultipliers[i]!=1)throw new Exception("rates");
 }
 }
}
