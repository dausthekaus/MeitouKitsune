using System.Collections.Generic;
using System;
using System.Collections.Concurrent;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.IO;
using HarmonyLib;
using Meitou.Data;
using Meitou.Data.Characters;
using Meitou.Data.Ogre;
using Meitou.Modding;
using static System.MathF;

namespace MeitouKitsune;

public sealed class Tail : IPoseModifier
{
    const int Start=30, Count=6;
    const string Marker="Meitou.Kitsune.Tail.";
    static readonly ConditionalWeakTable<SkeletonRig,SkeletonRig> Extended=new();
    readonly ConcurrentDictionary<long,Motion> states=new();

    public static void Install(Harmony harmony)
    {
        harmony.Patch(AccessTools.Method(typeof(CharacterDraft),"Controls"),postfix:new HarmonyMethod(typeof(Tail),nameof(Controls)));
        harmony.Patch(AccessTools.Method(typeof(CharacterDraft),"Set",new[]{typeof(EditorControl),typeof(int)}),prefix:new HarmonyMethod(typeof(Tail),nameof(Snap)));
        harmony.Patch(AccessTools.Method(typeof(CharacterAppearance),"AddHairAndBeard"),postfix:new HarmonyMethod(typeof(Tail),nameof(Parts)));
        // Keep Kyuubi out of random hair rolls. OptionsFor also validates imported presets.
        var picker=AccessTools.Method(typeof(CharacterDraft),"OptionsFor");
        if(picker?.ReturnType==typeof(IReadOnlyList<GameRecord>) && picker.GetParameters().Length==4)
            harmony.Patch(picker,postfix:new HarmonyMethod(typeof(Tail),nameof(EditorHair)));
        var content=typeof(ModContext).Assembly.GetType("Meitou.Game.Rendering.Characters.CharacterContent",true);
        harmony.Patch(AccessTools.Method(content,"BodyRig"),postfix:new HarmonyMethod(typeof(Tail),nameof(BodyRig)));
        var build=AccessTools.Method(content,"Build",new[]{typeof(CharacterAppearance),typeof(bool)})
            ?? AccessTools.Method(content,"Build",new[]{typeof(CharacterAppearance)})
            ?? throw new MissingMethodException(content.FullName,"Build");
        harmony.Patch(build,postfix:new HarmonyMethod(typeof(Tail),nameof(FixPostures)));
        var skin=new HarmonyMethod(typeof(Tail),nameof(Skin));
        harmony.Patch(AccessTools.Method(typeof(OgreMeshReader),"ReadFile",new[]{typeof(string)}),postfix:skin);
        var reader=AccessTools.Method(typeof(OgreMeshReader),"ReadFile",new[]{typeof(string),typeof(bool)});
        if(reader!=null)harmony.Patch(reader,postfix:skin);
        harmony.Patch(AccessTools.Method(typeof(CharacterAppearance),"AddPoseWeights"),postfix:new HarmonyMethod(typeof(Tail),nameof(Face)));
    }

    const string Slider="Colas";
    static int SnapCount(float n)=>n<2?1:n<4.5f?3:n<7.5f?6:9;
    static void Controls(CharacterDraft __instance,EditorTab __0,ref IReadOnlyList<EditorControl> __result)
    {
        if(__0!=EditorTab.Hair || __instance.Race?.StringId!="1-Meitou Kitsune.mod")return;
        int initial=__instance.Record.Strings.GetValueOrDefault("hair style") is "27-Meitou Kitsune.mod" or "28-Meitou Kitsune.mod"?9:1;
        __result=new List<EditorControl>(__result){new EditorControl(Slider,EditorControlKind.Slider,1,9,initial)};
    }
    static void Snap(CharacterDraft __instance,EditorControl __0,ref int __1)
    {
        if(__0.Label!=Slider || __instance.Race?.StringId!="1-Meitou Kitsune.mod")return;
        int old=__instance.Value(__0);
        __1=(old,__1) switch{(3,2)=>1,(3,4)=>6,(6,5)=>3,(6,7)=>9,(9,8)=>6,_=>SnapCount(__1)};
    }
    static void Parts(GameDatabase __0,CharacterAppearance __1,AppearanceFile __2)
    {
        // Old presets retain their original count. A helmet may hide the hair independently.
        if(__1.Race?.StringId!="1-Meitou Kitsune.mod" || __2==null ||
           !__2.Floats.TryGetValue(Slider,out float value))return;
        const string folder="./mods/Meitou Kitsune/";
        var tailPath=folder+"InariTail_"+SnapCount(value)+".mesh";
        if(__1.Hair==null){
            if(__0.Find("2-Meitou Kitsune.mod") is {} tint)
                __1.Parts.Add(new CharacterPart{Record=tint,Mesh=tailPath,Field=__1.Female?"mesh female":"mesh",
                    Mode=AttachMode.SharedSkeleton,Slot=AttachSlot.Hair});
            return;
        }
        int index=__1.Parts.FindIndex(p=>p.Record==__1.Hair);
        if(index<0)return;
        var part=__1.Parts[index];
        var path=part.Mesh.Replace('\\','/');
        if(!path.StartsWith(folder,StringComparison.OrdinalIgnoreCase))return;
        __1.Parts[index]=part with {Mesh=folder+"InariHair_"+Path.GetFileName(path)};
        __1.Parts.Add(part with {Mesh=tailPath});
    }

    static void EditorHair(GameDatabase __0, GameRecord __1, EditorControlKind __3, ref IReadOnlyList<GameRecord> __result)
    {
        if(__3!=EditorControlKind.HairStyle || __1.StringId!="1-Meitou Kitsune.mod" ||
           __0.Find("27-Meitou Kitsune.mod") is not {} hair)return;
        __result=new List<GameRecord>(__result){hair};
    }

    static void Face(CharacterAppearance __0)
    {
        if (__0.Race?.StringId!="1-Meitou Kitsune.mod") return;
        var head=__0.Head?.StringId;
        bool blue=head is "6-Meitou Kitsune.mod" or "8-Meitou Kitsune.mod";
        var w=__0.PoseWeights;
        void Add(string key,float amount)=>w[key]=Math.Clamp(w.GetValueOrDefault(key)+amount,-1f,1f);
        if(__0.Female){
            switch(head){
                case "13-Meitou Kitsune.mod": // Inari
                    Add("big_eyes",-.24f); Add("narrow_eyes",-.10f); Add("tiltup_eyes",-.20f);
                    Add("high_eyes",-.14f); Add("high_brows",.18f); Add("close_eyes",-.10f);
                    Add("long_nose",-.18f); Add("wide_nose",-.12f); Add("tiltup_nose",.16f);
                    Add("wide_cheeks",.29f); Add("wide_cheekbones",-.1f);
                    Add("narrow_jaw",.16f); Add("up_chin",.25f); Add("wide_chin",-.13f);
                    Add("inari_detail",1f);
                    return;
                case "31-Meitou Kitsune.mod": // Ran uses the Sumire base with amber eyes
                case "10-Meitou Kitsune.mod": // Sumire
                    Add("big_eyes",.26f); Add("narrow_eyes",-.46f); Add("tiltup_eyes",-.24f);
                    Add("high_eyes",-.12f); Add("high_brows",.18f); Add("close_eyes",-.11f);
                    Add("long_nose",-.19f); Add("wide_nose",-.11f); Add("tiltup_nose",.11f);
                    Add("wide_mouth",-.18f); Add("big_mouth",-.09f); Add("wide_cheeks",.23f);
                    Add("wide_cheekbones",-.12f); Add("narrow_jaw",.19f); Add("up_chin",.32f);
                    Add("wide_chin",-.18f);
                    return;
                case "11-Meitou Kitsune.mod": // Hotaru
                    Add("big_eyes",.15f); Add("narrow_eyes",-.18f); Add("tiltup_eyes",.10f);
                    Add("high_brows",.09f); Add("tiltup_brow",.13f); Add("long_nose",-.1f);
                    Add("wide_mouth",-.08f); Add("wide_cheekbones",.12f); Add("narrow_jaw",.24f);
                    Add("up_chin",.09f); Add("wide_chin",-.16f);
                    return;
                case "12-Meitou Kitsune.mod": // Akane
                    Add("big_eyes",.11f); Add("tiltup_eyes",.24f); Add("narrow_eyes",.05f);
                    Add("high_brows",-.14f); Add("arch_nose",.14f); Add("close_eyes",.1f);
                    Add("wide_mouth",.13f); Add("wide_cheekbones",.2f); Add("narrow_jaw",.1f);
                    Add("wide_chin",-.08f); Add("up_chin",-.08f);
                    return;
            }
        }
        if(!blue && head is not ("7-Meitou Kitsune.mod" or "9-Meitou Kitsune.mod"))return;
        Add("big_eyes",blue?.18f:.08f);
        Add("long_nose",blue?-.12f:-.05f);
        Add("wide_mouth",blue?-.12f:.05f);
        Add("tiltup_eyes",blue?-.10f:.19f);
        Add("narrow_eyes",blue?-.23f:.12f);
        Add("wide_cheekbones",blue?-.08f:.17f);
        if(__0.Female){Add("narrow_jaw",blue?.12f:.19f);Add("up_chin",blue?.12f:.04f);}
    }

    // CharacterContent copies posture layers from the 30-bone simulation setup.
    // Recompile their packed key rows for the drawing rig only. Preserve masks,
    // slider times and overrides, including those supplied by animation mods.
    static readonly ConditionalWeakTable<LayerDef,LayerDef> Repacked=new();
    static void FixPostures(CharacterAppearance __0,object __result)
    {
        if(__result==null || __0.Race?.StringId!="1-Meitou Kitsune.mod")return;
        var type=__result.GetType();
        var rig=(SkeletonRig)AccessTools.Field(type,"Rig").GetValue(__result);
        if(rig.BoneCount!=Start+Count || rig.Handle(Marker+"0")!=Start)return;
        var fixedLayers=(List<(LayerDef Def,float Time)>)AccessTools.Field(type,"Fixed").GetValue(__result);
        for(int i=0;i<fixedLayers.Count;i++){
            var (layer,time)=fixedLayers[i];
            if(layer.Clip.Tracks.Length!=Start)continue;
            fixedLayers[i]=(Repacked.GetValue(layer,static source=>{
                var tracks=new BoneTrack[Start+Count];
                source.Clip.Tracks.CopyTo(tracks,0);
                var clip=new AnimationClip(source.Clip.Name,source.Clip.Length,tracks);
                bool[] excluded=null;
                if(source.Excluded!=null){
                    excluded=new bool[tracks.Length];
                    source.Excluded.CopyTo(excluded,0);
                }
                return new LayerDef(clip,excluded,source.Override,source.Label,source.RootMotionBone);
            }),time);
        }
    }

    static void BodyRig(CharacterAppearance __0,ref SkeletonRig __result)
    {
        if(__0.Race?.StringId=="1-Meitou Kitsune.mod" && __result?.BoneCount==Start)
            __result=Extend(__result);
    }
    public static SkeletonRig Extend(SkeletonRig rig)=>Extended.GetValue(rig,source=>{
        var links=new OgreBone[Count];
        for(int i=0;i<Count;i++)links[i]=new OgreBone{Name=Marker+i,Handle=(ushort)(Start+i),
            Parent=(ushort)(i==0?1:Start+i-1),Scale=Vector3.One,Orientation=Quaternion.Identity};
        return source.WithExtraBones(links);
    });

    // Leave the installed mesh bound to the pelvis for classic Kenshi.
    static void Skin(string __0,OgreMesh __result)
    {
        if(!string.Equals(Path.GetFileName(Path.GetDirectoryName(__0)),"Meitou Kitsune",StringComparison.OrdinalIgnoreCase))return;
        var name=Path.GetFileNameWithoutExtension(__0).ToLowerInvariant();
        if(name is not ("inaritail_1" or "inaritail_3" or "inaritail_6" or "inaritail_9" or "male30" or "female30" or "male32" or "female32" or "male24" or "female24" or "male26" or "female26" or "male28" or "female28" or "male22" or "female22" or "male16" or "male17" or "male18" or "male19" or "male20" or "female20" or "female16" or "female17" or "female18" or "female19"))return;
        foreach(var part in __result.SubMeshes){
            // Some releases delegate the one-argument overload to the two-argument one.
            if(part.BoneAssignments.Exists(w=>w.BoneIndex>=Start))continue;
            var pos=part.VertexData.ReadPositions();
            var weights=part.BoneAssignments;
            for(int i=weights.Count-1;i>=0;i--){
                var old=weights[i];
                if(old.BoneIndex!=1)continue;
                var p=pos[old.VertexIndex];
                float step=Math.Clamp((-p.Z-1.03f)/9.55f*Count,0,Count);
                int j=(int)step;
                float blend=step-j;
                weights[i]=new(old.VertexIndex,(ushort)(j==0?1:Start+j-1),1-blend);
                if(blend>0)weights.Add(new(old.VertexIndex,(ushort)(Start+j),blend));
            }
        }
    }

    sealed class Motion
    {
        public double Last=double.NaN;
        public Vector3 Position,Forward;
        public float Phase,Speed;
        public readonly Vector2[] Angle=new Vector2[Count], Velocity=new Vector2[Count];
    }
    static Vector3 Pivot(float t)=>new(-.06f+1.85f*t*t,10.18f-4.15f*Sin(2.48f*t)+.24f*Sin(2*PI*t),-1.03f-9.55f*t);
    public void ModifyPalette(in PoseModifierContext context,Span<Matrix4x4> palette)
    {
        if(context.Rig.BoneCount!=Start+Count || context.Rig.Handle(Marker+"0")!=Start || palette.Length<Start+Count)return;
        var key=context.CharacterKey;
        var m=states.GetOrAdd(key,static _=>new Motion());
        var world=context.World;
        var forward=new Vector3(world.M31,0,world.M33);
        if(forward.LengthSquared()<1e-8f)return;
        forward=Vector3.Normalize(forward);
        double now=context.MotionSeconds;
        lock(m){
            float elapsed=(float)(now-m.Last);
            var delta=world.Translation-m.Position;
            delta.Y=0;
            float scale=Max(.01f,Abs(context.Scale));
            if(context.Snap || context.IsPortrait || !float.IsFinite(elapsed) || elapsed<-.05f || elapsed>.4f || delta.Length()>50*scale){
                Array.Clear(m.Angle);Array.Clear(m.Velocity);
                m.Phase=(key%71)*.087f;m.Speed=0;elapsed=0;
            }
            if(elapsed>0){
                float speed=Min(145,delta.Length()/(scale*elapsed));
                float turn=Math.Clamp(Vector3.Cross(m.Forward,forward).Y/elapsed,-3,3);
                int steps=(int)Ceiling(elapsed*120);
                float dt=elapsed/steps;
                for(int k=0;k<steps;k++){
                    m.Speed+=(speed-m.Speed)*(1-Exp(-8*dt));
                    float walk=Math.Clamp(m.Speed/15,0,1);
                    float run=Math.Clamp((m.Speed-20)/53,0,1);
                    m.Phase+=dt*2*PI*(.24f+.61f*walk+.61f*run);
                    for(int j=0;j<Count;j++){
                        float phase=m.Phase-.24f*j;
                        float yaw=(.026f+.033f*walk+.022f*run)*Sin(phase)-turn*.022f;
                        float lift=.012f*Cos(phase)+.062f*run+(.018f*walk+.021f*run)*Sin(2*phase);
                        var target=new Vector2(yaw,lift);
                        float omega=17-j*1.18f;
                        m.Velocity[j]+=dt*(omega*omega*(target-m.Angle[j])-1.46f*omega*m.Velocity[j]);
                        m.Angle[j]+=dt*m.Velocity[j];
                    }
                }
            }
            if(elapsed>=0){m.Last=now;m.Position=world.Translation;m.Forward=forward;}
            Matrix4x4 parent=palette[1];
            for(int j=0;j<Count;j++){
                var pivot=Pivot((float)j/Count);
                var a=m.Angle[j];
                parent=Matrix4x4.CreateRotationX(a.Y,pivot)*Matrix4x4.CreateRotationY(a.X,pivot)*parent;
                palette[Start+j]=parent;
            }
        }
        if(states.Count>1024 && (key&31)==0)
            foreach(var pair in states)if(Math.Abs(now-pair.Value.Last)>30)states.TryRemove(pair.Key,out _);
    }
}
