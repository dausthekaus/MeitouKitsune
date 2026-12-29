using System;
using System.IO;
using System.Numerics;
using System.Linq;
using Meitou.Data.Ogre;
using Meitou.Data.Characters;
using Meitou.Modding;
using Meitou.Data;
using HarmonyLib;
using MeitouKitsune;
static class MovementTest {
 public static void Run(string steam,GameDatabase db){
    Tail.Install(new Harmony("meitou-kitsune-motion-test"));
    foreach(var sex in new[]{"female","male"}){
        var baseRig=new SkeletonRig(OgreSkeletonReader.ReadFile(steam+$"common/Kenshi/data/character/meshes/{sex}_skeleton/{sex}_skeleton.skeleton"));
        var rig=Tail.Extend(baseRig);
        bool female=sex=="female";
        var race=db.Find("1-Meitou Kitsune.mod");
        var body=OgreMeshReader.ReadFile(Path.GetFullPath($"mod/Meitou Kitsune/{sex}.mesh"));
        if(body.Poses.Any(p=>p.Name=="inari_smile" && p.Target==1 && p.Vertices.Count>0)!=female)throw new Exception("smile mesh");
        var heads=race.GetReferences("heads "+sex).ToArray();
        if(heads.Length!=(female?11:6))throw new Exception("head count");
        foreach(var h in heads.Skip(4)){
            var appearance=(CharacterAppearance)Activator.CreateInstance(typeof(CharacterAppearance),true);
            AccessTools.Property(typeof(CharacterAppearance),"Race").SetValue(appearance,race);
            AccessTools.Property(typeof(CharacterAppearance),"Female").SetValue(appearance,female);
            var head=db.Find(h.TargetStringId);
            AccessTools.Property(typeof(CharacterAppearance),"Head").SetValue(appearance,head);
            AccessTools.Method(typeof(CharacterAppearance),"AddPoseWeights").Invoke(null,new object[]{appearance,null});
            if(appearance.PoseWeights.ContainsKey("inari_smile") || appearance.PoseWeights.ContainsKey("inari_detail")!=(head.StringId=="13-Meitou Kitsune.mod"))throw new Exception("smile selection");
            Console.WriteLine(head.Name+" eye weight "+appearance.PoseWeights["big_eyes"]);
            if(female) File.WriteAllLines("obj/"+head.Name.Split(' ')[0]+".weights",appearance.PoseWeights.Select(p=>FormattableString.Invariant($"{p.Key} {p.Value}")));
            if(appearance.PoseWeights["big_eyes"]!=(head.Name.Split(' ')[0] switch {"Aoi"=>.18f,"Sumire" or "Ran"=>.26f,"Hotaru"=>.15f,"Akane"=>.11f,"Inari"=>-.24f,_=>.08f}))throw new Exception("head morph");
            if(head.StringId=="31-Meitou Kitsune.mod"){
                var preset=AppearanceFile.Read("mod/Meitou Kitsune/Ran.bod2");
                appearance.PoseWeights.Clear();
                AccessTools.Method(typeof(CharacterAppearance),"AddPoseWeights").Invoke(null,new object[]{appearance,preset});
                File.WriteAllLines("obj/Ran.weights",appearance.PoseWeights.Select(p=>FormattableString.Invariant($"{p.Key} {p.Value}")));
                if(appearance.PoseWeights["inari_smile"]<=0 || preset.HeadId!=head.StringId || preset.HairId!="28-Meitou Kitsune.mod")
                    throw new Exception("Ran face / hair");
            }
            if(head.StringId=="13-Meitou Kitsune.mod"){
                if(appearance.PoseWeights["narrow_eyes"]!=-.10f || appearance.PoseWeights["tiltup_eyes"]!=-.20f)throw new Exception("Inari eyelids");
                var preset=AppearanceFile.Read("mod/Meitou Kitsune/Christina.bod2");
                appearance.PoseWeights.Clear();
                AccessTools.Method(typeof(CharacterAppearance),"AddPoseWeights").Invoke(null,new object[]{appearance,preset});
                File.WriteAllLines("obj/Christina.weights",appearance.PoseWeights.Select(p=>FormattableString.Invariant($"{p.Key} {p.Value}")));
                var slider=AppearanceLimits.Read("mod/Meitou Kitsune/kitsune.xml",true,.3f).Ranges.Single(r=>r.Target=="inari_smile");
                if(slider.Mid!=0 || slider.Variation!=0 || slider.Max!=100)throw new Exception("smile defaults");
                var bodyFile=new AppearanceFile{Record=new Meitou.Data.Fcs.FcsRecord()};
                bodyFile.Record.Floats["inari_smile"]=.4f;
                appearance.PoseWeights.Clear();
                AccessTools.Method(typeof(CharacterAppearance),"AddPoseWeights").Invoke(null,new object[]{appearance,bodyFile});
                if(appearance.PoseWeights["inari_smile"]!=.4f)throw new Exception("smile override");
            }
            var args=new object[]{appearance,baseRig};
            AccessTools.Method(typeof(Tail),"BodyRig").Invoke(null,args);
            if(!ReferenceEquals(args[1],rig))throw new Exception("extended rig");
        }
        if(rig.BoneCount!=36 || baseRig.BoneCount!=30)throw new Exception("rig");
        var sample=Meitou.Data.Fcs.FcsReader.ReadFile("mod/Meitou Kitsune/Mikoto.bod2").Records.Single();
        sample.Bools["sex female"]=female;
        var editor=new CharacterDraft(db,steam+"common/Kenshi/",sample,"Kyuubi");
        const EditorControlKind hair=EditorControlKind.HairStyle;
        var options=editor.Options(hair);
        if(options.Last()?.StringId!="27-Meitou Kitsune.mod" || race.GetReferences("hairs").Any(x=>x.TargetStringId=="27-Meitou Kitsune.mod"))
            throw new Exception("Kyuubi editor / NPC separation");
        editor.SetOption(hair,options.Count-1);
        var exported=editor.Export().Records.Single();
        editor.SetOption(hair,1);
        if(!editor.Import(exported) || editor.OptionIndex(hair)!=options.Count-1)
            throw new Exception("Kyuubi preset import");
        Console.WriteLine("Kyuubi "+sex+" editor and preset OK");
        if(options.Any(r=>r?.StringId=="28-Meitou Kitsune.mod") ||
           !new[]{29,30,32,33}.All(id=>options.Any(r=>r?.StringId==id+"-Meitou Kitsune.mod")))
            throw new Exception("Ran exclusivity / extra cuts");
        foreach(int style in new[]{16,17,18,19,20,22,24,26,28,30,32}){
            var mesh=OgreMeshReader.ReadFile(Path.GetFullPath($"mod/Meitou Kitsune/{sex}{style}.mesh"));
            var weights=mesh.SubMeshes.Single().BoneAssignments;
            var overload=typeof(OgreMeshReader).GetMethod("ReadFile",new[]{typeof(string),typeof(bool)});
            if(overload!=null){
                var path=Path.GetFullPath($"mod/Meitou Kitsune/{sex}{style}.mesh");
                var other=(OgreMesh)overload.Invoke(null,new object[]{path,false});
                if(!weights.SequenceEqual(other.SubMeshes.Single().BoneAssignments))throw new Exception("reader overload");
            }
            if(weights.Max(w=>w.BoneIndex)!=35||weights.GroupBy(w=>w.VertexIndex).Any(g=>Math.Abs(g.Sum(w=>w.Weight)-1)>.001))throw new Exception("weights");
        }
        var tailSlider=editor.Controls(EditorTab.Hair).Single(c=>c.Label=="Colas");
        if(editor.Value(tailSlider)!=9)throw new Exception("Kyuubi default");
        foreach(int count in new[]{1,3,6,9}){
            editor.Set(tailSlider,count);
            foreach(int id in new[]{2,3,4,5,14,29,30,32,33,27}){
                editor.SetOption(hair,options.ToList().FindIndex(r=>r?.StringId==id+"-Meitou Kitsune.mod"));
                var saved=editor.Export().Records.Single();
                if(!editor.Import(saved) || editor.Value(tailSlider)!=count)throw new Exception("tail count import");
                var load=new Loadout{Seed=2,Female=female,Race=race,Appearance=new AppearanceFile{Record=saved}};
                var splitLook=CharacterAppearance.Build(db,steam+"common/Kenshi/",race.StringId,new CharacterOptions{Loadout=load});
                var paths=splitLook.Parts.Select(p=>p.Mesh).ToArray();
                if(paths.Count(p=>p.Contains("InariHair_"+sex))!=1 || paths.Count(p=>p.EndsWith("InariTail_"+count+".mesh"))!=1)
                    throw new Exception("tail count "+count+" "+string.Join(",",paths));
                foreach(var path in paths.Where(p=>p.Contains("Inari"))){
                    var piece=OgreMeshReader.ReadFile(Path.GetFullPath("mod/Meitou Kitsune/"+Path.GetFileName(path))).SubMeshes.Single();
                    if(piece.BoneAssignments.Any(b=>b.BoneIndex==35)!=path.Contains("InariTail_"))throw new Exception("split weights");
                }
            }
        }
        Console.WriteLine("Tail count 1/3/6/9, styles, animation and preset OK "+sex);
        var palette=new Matrix4x4[36];
        var scratch=rig.Rent();
        var sizes=Enumerable.Repeat(Vector3.One,30).ToArray();
        var postures=new System.Collections.Generic.List<(LayerDef Def,float Time)>();
        foreach(var label in new[]{"postures","neck set","shoulder set"}){
            var def=baseRig.Layer(db,label) ?? throw new Exception(label);
            postures.Add((def,def.Clip.Length*.5f));
        }
        var assetType=typeof(ModContext).Assembly.GetType("Meitou.Game.Rendering.Characters.CharacterAsset",true);
        var asset=Activator.CreateInstance(assetType,true);
        AccessTools.Field(assetType,"Rig").SetValue(asset,rig);
        var copy=(System.Collections.Generic.List<(LayerDef Def,float Time)>)AccessTools.Field(assetType,"Fixed").GetValue(asset);
        copy.AddRange(postures);
        var look=(CharacterAppearance)Activator.CreateInstance(typeof(CharacterAppearance),true);
        AccessTools.Property(typeof(CharacterAppearance),"Race").SetValue(look,race);
        AccessTools.Method(typeof(Tail),"FixPostures").Invoke(null,new[]{look,asset});
        if(postures.Any(l=>l.Def.Clip.Tracks.Length!=30)||copy.Any(l=>l.Def.Clip.Tracks.Length!=36))throw new Exception("posture width");
        Console.WriteLine($"{sex}: {copy.Count} postures rebuilt for 36 bones");
        var layers=copy.Select(p=>new ActiveLayer(p.Def,p.Time,1)).ToArray();
        scratch.Pose(new BodyShapeData(sizes,sizes,1),layers,palette);
        var idle=rig.Layer(db,"idle_stand_relax") ?? throw new Exception("idle");
        foreach(float t in new[]{0f,.25f,.5f,.75f,1f}){
            var mixed=copy.Select(p=>new ActiveLayer(p.Def,t*p.Def.Clip.Length,1))
                .Append(new ActiveLayer(idle,t*idle.Clip.Length,1)).ToArray();
            scratch.Pose(new BodyShapeData(sizes,sizes,1),mixed,palette);
            if(palette.Any(m=>!float.IsFinite(m.GetDeterminant())))throw new Exception("pose matrix");
        }
        scratch.Pose(new BodyShapeData(sizes,sizes,1),Array.Empty<ActiveLayer>(),palette);
        rig.Return(scratch);
        var motion=new Tail();
        float distance=0;
        var tip=new Vector3(1.79f,7.63f,-10.58f);
        using var writer=new BinaryWriter(File.Create($"/tmp/{sex}.tail"));
        for(int step=0;step<4;step++){
            float min=100,max=-100;
            for(int frame=0;frame<240;frame++){
                int tick=step*240+frame;
                float speed=new float[]{0,15,74,0}[step];
                distance+=speed/60;
                var ctx=new PoseModifierContext{CharacterKey=71,Rig=rig,World=Matrix4x4.CreateTranslation(0,0,distance),Scale=1,MotionSeconds=tick/60d,Snap=tick==0};
                motion.ModifyPalette(ctx,palette);
                var p=Vector3.Transform(tip,palette[35]);
                if(!float.IsFinite(p.X)||Vector3.Distance(p,tip)>10)throw new Exception("invalid tail");
                if(frame>=60){min=Math.Min(min,p.X);max=Math.Max(max,p.X);}
                if(tick%4==0)foreach(var matrix in palette.AsSpan(30)){
                   foreach(var value in System.Runtime.InteropServices.MemoryMarshal.Cast<Matrix4x4,float>(new[]{matrix}.AsSpan()))writer.Write(value);
                }
            }
            Console.WriteLine($"{sex} phase {step} width {max-min:F2}");
            if(max-min<.3f)throw new Exception("no movement");
        }
    }
 }
}
