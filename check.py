from pathlib import Path
import bpy
base=Path(__file__).resolve().parent
for gender in ('Female','Male'):
    source=base.parent/'Dorulak/src/C1/Game/Infantry/Source'/f'Infantry_{gender}.blend'
    bpy.ops.wm.open_mainfile(filepath=str(source),load_ui=False,use_scripts=False)
    bpy.ops.preferences.addon_enable(module='bl_ext.user_default.kenshi_io_tools')
    ctx=bpy.context
    rig=next(o for o in ctx.scene.objects if o.type=='ARMATURE')
    rig.hide_set(False)
    for suffix in ['16','17','18','19','20','22','24','26','28','30','32','','Kosode','Hakama','KitsuneMask']:
        garment=suffix in ('Kosode','Hakama','KitsuneMask')
        name=suffix+('_F' if gender=='Female' else '') if garment else gender.lower()+suffix
        path=base/'mod/Meitou Kitsune'/(name+'.mesh')
        bpy.ops.object.select_all(action='DESELECT')
        ctx.view_layer.objects.active=rig
        rig.select_set(True)
        before=set(ctx.scene.objects)
        res=getattr(bpy.ops,'import').kenshi_ogre_objects(filepath=str(path),import_normals=True,use_selected_skeleton=True,import_animations=False)
        assert 'FINISHED' in res
        obj,=[o for o in set(ctx.scene.objects)-before if o.type=='MESH']
        bones={obj.vertex_groups[g.group].name for v in obj.data.vertices for g in v.groups}
        print('READ',path.name,len(obj.data.polygons),bones,flush=True)
        if suffix=='KitsuneMask':assert bones=={'Bip01 Head'}
        elif garment:assert 'Bip01 Pelvis' in bones and len(bones)>=6
        else:assert {'Bip01 Pelvis','Bip01 Head'}<=bones
        assert obj.data.uv_layers.active
        if suffix:assert all(v.groups and abs(sum(g.weight for g in v.groups)-1)<.001 for v in obj.data.vertices)
