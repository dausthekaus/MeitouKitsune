using Meitou.Data.Fcs;
var data=Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)+"/.local/share/Steam/steamapps/common/Kenshi/data/";
var records=new[]{"gamedata.base","Newwworld.mod","Dialogue.mod","rebirth.mod"}.SelectMany(path=>FcsReader.ReadFile(data+path).Records.Where(r=>r.RecordType is FcsRecordType.Race or FcsRecordType.Attachment or FcsRecordType.RaceGroup or FcsRecordType.Head)).ToArray();
const string mod="Meitou Kitsune";
const string folder="mod/"+mod+"/";
const string prefix="./mods/"+mod+"/";
var file=new FcsFile{Author="Meitou",Description="Kitsune | Personal build 0.8.0",NextId=18};
file.Dependencies.AddRange(["gamedata.base","Newwworld.mod","Dialogue.mod","rebirth.mod"]);
FcsRecord Clone(string original,int index,string name){
    var layers=records.Where(r=>r.StringId==original).ToArray();
    var record=new FcsRecord{StringId=$"{index}-{mod}.mod",Type=layers.First().Type,Flags=16,Name=name};
    foreach(var r in layers){
        foreach(var (k,v) in r.Bools) record.Bools[k]=v;
        foreach(var (k,v) in r.Ints) record.Ints[k]=v;
        foreach(var (k,v) in r.Floats) record.Floats[k]=v;
        foreach(var (k,v) in r.Strings) record.Strings[k]=v;
        foreach(var (k,v) in r.Filenames) record.Filenames[k]=v;
        foreach(var (k,v) in r.Vector3S) record.Vector3S[k]=v;
        foreach(var (k,v) in r.Vector4S) record.Vector4S[k]=v;
        foreach(var (key,links) in r.References){
            if(!record.References.ContainsKey(key))record.References[key]=[];
            var list=record.References[key];
            foreach(var link in links){
                list.RemoveAll(x=>x.TargetStringId==link.TargetStringId);
                if(!link.IsRemoved)list.Add(link);
            }
        }
    }
    file.Records.Add(record);
    return record;
}
var race=Clone("17-gamedata.quack",1,"Kitsune");
race.Strings["description"]="Las Kitsune son rápidas y sigilosas. Aprenden con facilidad a robar y a luchar con katanas. Les cuesta más desarrollar fuerza y dureza, trabajar la tierra y realizar labores manuales.";
race.Floats["strength"]=.9f;
race.Floats["dexterity"]=1.1f;
race.Ints["speed min skill"]=77;
race.Ints["speed max skill"]=132;
// The native engine uses fixed 1.2 / 0.8 steps. Meitou refines those rates at load time.
race.Ints["stats good0"]=16;
race.Ints["stats good1"]=10;
race.Ints["stats good2"]=17;
race.Ints["stats bad0"]=21;
race.Ints["stats good3"]=25;
race.Ints["stats bad1"]=3;
race.Ints["stats bad2"]=12;
race.References["combat anatomy"]=race.References["combat anatomy"].Select(x=>x with {Value1=125}).ToList();
var workshop=Path.GetFullPath(data+"../../../workshop/content/233860");
var animations=new List<FcsReference>();
foreach(var (id,name) in new[]{("3066628535","Animation - Collection Pack"),("1630760930","AnimationOverhaul"),("2692142481","Immersive non-combat animations")}){
    var source=FcsReader.ReadFile(Path.Combine(workshop,id,name+".mod"));
    var links=source.Records.Single(r=>r.StringId=="17-gamedata.quack").References["animation files"];
    Console.WriteLine($"{name}: {links.Count} links");
    foreach(var link in links){
        if(link.IsRemoved)animations.RemoveAll(x=>x.TargetStringId==link.TargetStringId);
        else if(!animations.Contains(link))animations.Add(link);
    }
    file.References.Add(name+".mod");
}
race.References["animation files"]=animations;
Console.WriteLine($"Unique links: {animations.Count}");
race.Filenames["male mesh"]=prefix+"male.mesh";
race.Filenames["female mesh"]=prefix+"female.mesh";
race.Filenames["editor limits"]=prefix+"kitsune.xml";
var hairs=race.References["hairs"];
hairs.RemoveAll(x=>records.Any(r=>r.StringId==x.TargetStringId && r.Ints.GetValueOrDefault("attach slot")==2));
foreach(int style in new[]{16,17,18,19,20}){
    var hair=Clone($"{2644+style%2}-clothes_v2.mod",style==20?14:style-14,"Kitsune "+new[]{"Aki","Yuki","Kaede","Sora","Inari"}[style-16]);
    hair.Filenames["mesh"]=prefix+$"male{style}.mesh";
    hair.Filenames["mesh female"]=prefix+$"female{style}.mesh";
    hairs.Add(new(hair.StringId,100,0,0));
}
foreach(var sex in new[]{"female","male"}){
    var female=sex=="female";
    var dir=$"character/skins/human_{sex}/human_{sex}_head";
    Iris.Build(data+dir+"_diffuse_HI.dds",folder+sex+"-aoi.dds",female);
    for(int j=0;j<2;j++){
        var head=Clone(female?"5348-chareditor.mod":"5339-chareditor.mod",(female?6:8)+j,(j==0?"Aoi":"Kohaku")+" "+sex);
        head.Bools["playable"]=true;
        head.Filenames["mask map"]="./data/"+dir+"_mask.dds";
        head.Filenames["normal map"]="./data/"+dir+"_normal_HI.dds";
        head.Filenames["texture map"]=j==0?prefix+sex+"-aoi.dds":"./data/"+dir+"_variant3_diffuse_HI.dds";
        race.References["heads "+sex].Add(new(head.StringId,100,0,0));
    }
}
// Keep all previously issued IDs and editor positions stable.
foreach(var (id,name,variant,colour) in new[]{
    (10,"Sumire","_variant6",0xc4ff),
    (11,"Hotaru","_variant3",0xfe26),
    (12,"Akane","_variant5",0xfaab),
    (13,"Inari","_variant6",0x74f7)}){
    const string dir="character/skins/human_female/human_female_head";
    string texture="female-"+name.ToLowerInvariant()+".dds";
    Iris.Build(data+dir+variant+"_diffuse_HI.dds",folder+texture,true,(ushort)colour);
    var head=Clone("5348-chareditor.mod",id,name+" female");
    head.Bools["playable"]=true;
    head.Filenames["mask map"]="./data/"+dir+"_mask.dds";
    head.Filenames["normal map"]="./data/"+dir+(variant=="_variant5"?variant:"")+"_normal_HI.dds";
    head.Filenames["texture map"]=prefix+texture;
    race.References["heads female"].Add(new(head.StringId,100,0,0));
}
World.Shrine(file,prefix);
Sinoria.Build(file);
var human=records.Single(r=>r.RecordType==FcsRecordType.RaceGroup && r.Name=="Human");
var patch=new FcsRecord{StringId=human.StringId,Name=human.Name,Type=human.Type,Flags=17};
patch.References["races"]=[new(race.StringId,0,0,0)];
file.Records.Add(patch);
var path=folder+mod+".mod";
FcsWriter.WriteFile(file,path);
var check=FcsReader.ReadFile(path);
if(check.Records.Count!=19 || !check.Records[0].Bools["playable"] || check.Records[^1].References["races"].Single().TargetStringId!=race.StringId)throw new InvalidDataException();
foreach(var r in check.Records){
    Console.WriteLine(r);
    foreach(var f in r.Filenames.Values.Where(f=>f.StartsWith(prefix)))
        if(!File.Exists(folder+f[prefix.Length..]))throw new FileNotFoundException(f);
}
foreach(var link in hairs)Console.WriteLine(records.FirstOrDefault(r=>r.StringId==link.TargetStringId)?.Name??link.TargetStringId);
