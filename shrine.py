"""Blender, Z up. A single static mesh with a tiled atlas and box colliders."""
import bpy,bmesh,os
from mathutils import Vector
from math import pi,cos,sin
from pathlib import Path
import xml.etree.ElementTree as ET
root=Path(__file__).resolve().parent
art=root/'artifacts'
art.mkdir(exist_ok=True)
out=root/'mod/Meitou Kitsune'
bpy.ops.wm.read_homefile(use_empty=True)
bpy.ops.preferences.addon_enable(module='bl_ext.user_default.kenshi_io_tools')
s=bpy.context.scene
bm=bmesh.new()
tiles=[]
def solid(a,b,t):
    v,w=[[bm.verts.new(p) for p in row] for row in (a,b)]
    for ring in [v,w]+[[v[i-1],v[i],w[i],w[i-1]] for i in range(len(v))]:
        f=bm.faces.new(ring)
        tiles.append((f,t))
def box(x,y,z,l,d,h,t):
    solid(*[[(x+i*l/2,y+j*d/2,Z) for i,j in ((-1,-1),(1,-1),(1,1),(-1,1))]
            for Z in (z-h/2,z+h/2)],t)
def rod(a,b,r,t,n=8,end=None):
    u=Vector(b)-Vector(a)
    v=u.orthogonal().normalized()
    w=u.cross(v).normalized()
    solid(*[[Vector(p)+R*(v*cos(i*2*pi/n)+w*sin(i*2*pi/n)) for i in range(n)]
          for p,R in [(a,r),(b,r if end is None else end)]],t)
def sign(points,y,t,depth=.4):
    solid(*[[(x,Y,z) for x,z in points] for Y in (y,y+depth)],t)
xml=ET.Element('NXUSTREAM2')
collection=ET.SubElement(xml,'NxuPhysicsCollection',id='Inari',sdkVersion='285',nxuVersion='103')
actor=ET.SubElement(ET.SubElement(collection,'NxSceneDesc',id='Inari'),'NxActorDesc',id='Inari',hasBody='false')
identity='1 0 0 0 1 0 0 0 1 '
ET.SubElement(actor,'globalPose').text=identity+'0 0 0'
def collision(x,y,z,l,d,h):
    h,z=z+h/2+26,(z+h/2-26)/2
    shape=ET.SubElement(actor,'NxBoxShapeDesc',dimensions=f'{l/2} {d/2} {h/2}')
    ET.SubElement(ET.SubElement(shape,'NxShapeDesc',name='Inari'),'localPose').text=identity+f'{x} {y} {z}'
# High stone altar, inset courses and fluted offering chest
collision(0,20,20,74,48,50)
# Buried retaining wall with staggered joints.
for row in range(6):
    cuts=[-38]+list(range(-28+row%2*5,35,11))+[38]
    for i,(left,right) in enumerate(zip(cuts,cuts[1:])):
        box((left+right)/2,20,-4-4*row,right-left-.06,48.8,3.99,int((row+i)%4==1))
for j in range(5):
    top=j*1.8-2
    box(0,-13+j*2.4,(top-26)/2,39.9,2.44,top+26,0)
def footing(x,y,r):
    rod((x,y,-26),(x,y,-1.8),r,0,12,r-.45)
    for z in (-4,-10,-16,-22):
        rod((x,y,z),(x,y,z+.65),r+.12,8,12)
collision(0,-9,2,40,10,8)
for j in range(3):
    for i in range(-3,4):
        box(i*(11-.5*j),20,j*3+(.5 if j==0 else 1.5),10.9-.5*j,49-2*j,5 if j==0 else 3,0 if j!=1 else 1)
for j in range(5):
    box(0,-13+j*2.4,j*1.8-.7,40,2.45,4.8,1)
    box(0,-14.25+j*2.4,j*1.8+.9,38,.18,.46,8)
box(0,6,13,24,10,8,10)
for z in (10,16.7): box(0,6,z,26,11,1.3,2)
for i in range(-7,8):
    box(i*1.55,6,17.5,.74,10,.7,12)
    box(i*1.55,.96,13.3,.3,.25,5.5,4)
box(0,39,27,60,3,36,2)
for i in range(-9,10): box(i*3.1,37,27,2.85,1,34,8)
for side in (-1,1):
    for y in (5,36):
        x=side*28
        rod((x,y,9),(x,y,44),2.65,3,12)
        for z,r,h,t in [(11,4,4,8),(14,3,2,4),(36,3,1,4),(40,3.4,4,2)]:
            rod((x,y,z-h/2),(x,y,z+h/2),r,t,12)
        for j in range(3): box(x,y,42+j*1.6,9+j*4,8+j*3,1.6,3 if j!=1 else 4)
    for z in (12,39,42): box(side*28,21,z,4,33,2.6,10)
    for j in range(8): box(side*28,10+j*3,26,1.4,1.4,26,8)
    for i in range(5):
        x=side*(17+i*1.8)
        box(x,34,27,1,3,30,4 if i%2 else 3)
        box(x,32.4,27,.38,.4,25-i*4,6)
    for z in (21,33):
        rod((side*14,28,z),(side*27,28,z),.75,4)
for y in (5,36):
    box(0,y,42,75,5,5,3)
    box(0,y,44,78,6,1,4)
# Swept eaves, segmented metal roof standing seams
def sweep(width,y1,y2,height,thick,t):
    def row(x):
        return [(x,y,height(x,y)+offset) for y,offset in [(y1,0),(y2,0),(y2,thick),(y1,thick)]]
    for i in range(-8,8): solid(row(width*i/8),row(width*(i+1)/8),t)
for side in (-1,1):
    def roof(x,y): return 47+17*(1-abs(y-21)/32)**1.7+5*(x/47)**4
    for i in range(8):
        a=21+side*i*4
        b=a+side*4
        sweep(47,a,b,roof,2,2 if i%2==0 else 8)
        for j in range(-11,12):
            x=j*4.2
            rod((x,a,roof(x,a)+2),(x,b,roof(x,b)+2),.52,9,6)
    y=21+side*32
    for dz,t,h in [(-3,10,3),(-.7,4,.8),(0,2,2.2),(2.2,4,.45)]:
        sweep(47,y,y+side*1.5,lambda x,y:47+5*(x/47)**4+dz,h,t)
    for x in (-46,46):
        if side==1: continue
        rod((x,21,65),(x,21,74),2,4,8,.18)
        for j in (-1,1):
            rod((x,21,65),(x,21+j*7,74),.9,4)
sweep(48,19,23,lambda x,y:64+5*(x/47)**4,3,2)
sweep(48,19,23,lambda x,y:67+5*(x/47)**4,.65,4)
# Mirror and faceted white fox mask
def ring(r,y,rad,t):
    def p(i): return (r*cos(pi*i/16),y,28+r*sin(pi*i/16))
    for i in range(32): rod(p(i),p(i+1),rad,t,6)
rod((0,30,28),(0,33,28),15,2,32)
for r,y,w,t in [(15,29,1,4),(13.2,28,.7,6),(11,28,.32,4)]: ring(r,y,w,t)
for k in (-1,1):
    def facet(points,y,t): sign([(k*x,z) for x,z in points],y,t,.85)
    facet([(0,20),(8,27),(9,39),(3,34),(0,35)],25,5)
    facet([(5,33),(8,37),(7,31)],24.4,3)
    facet([(1,26),(6.8,29),(5,26)],24,2)
    facet([(3,25),(7,26),(5,24)],24,3)
    facet([(0,20),(3,23),(0,27)],23.8,13)
sign([(-1.5,22),(1.5,22),(0,20)],23,2)
sign([(0,33),(-1.1,31),(0,29),(1.1,31)],24,3)
# Torii, sleeve anchors and votive lanterns
for side in (-1,1):
    x=side*23
    footing(x,-40,4.9)
    collision(x,-40,20,8,8,46)
    rod((x,-40,-2),(x,-40,43),3.2,3,16,2.55)
    for z,h,r,t in [(1,7,4.6,0),(7,7,3.65,2),(10,1,3.7,4),(11,.6,3.35,6),(32,1,3,4),(41,3,3.7,2)]:
        rod((x,-40,z-h/2),(x,-40,z+h/2),r,t,12)
    for y in (-43.1,-36.9): box(x,y,6,.7,1.3,6,4)
    for x,y,z in [(side*33,-22,0),(side*21,3,9)]:
        if not z: footing(x,y,5.2); collision(x,y,8,8,8,20)
        for h,r,R,t in [(-2,5,5,0),(2,5,2,1),(4,2,1.4,0),(10,2,4,1),(12,4,4,2),(13,2.6,2.6,7),(18,5,1.5,8),(21,1.6,.1,4)]:
            H={-2:2,2:4,4:10,10:12,12:13,13:18,18:21,21:23}[h]
            rod((x,y,z+h),(x,y,z+H),r,t,8,R)
        for i in (-1,1):
            for j in (-1,1): box(x+i*2,y+j*2,z+15.5,.44,.44,5,2)
box(0,-40,34,66,3,3.4,3)
box(0,-40,38,4,3,6,3)
for z,w,d,h,t in [(41,37,5,2.8,3),(43.8,40,7,2.6,2),(46.4,40,7,.55,4),(44.4,39,7.2,.38,6)]:
    sweep(w,-40-d/2,-40+d/2,lambda x,y:z+4*(x/40)**4,h,t)
box(0,-42,38,7,1,10,4)
box(0,-42.6,38,6,.4,9,2)
for z in (37,40): sign([(-1.6,z),(0,z+1.5),(1.6,z),(0,z-1.5)],-43,6)
def rope(x): return 28+4*(x/23)**2
for i in range(-23,23): rod((i,-40,rope(i)),(i+1,-40,rope(i+1)),.71,12 if i%2 else 4)
for x in (-16,-8,0,8,16):
    sign([(x+a,rope(x)+b) for a,b in [(-1,0),(1,0),(.3,-2),(1.4,-2),(-.5,-6),(-.25,-3.3),(-1.8,-3.3)]],-40.6,5,.16)
ET.indent(xml)
ET.ElementTree(xml).write(out/'Inari.xml')
bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
# Eliminate coincident caps between adjoining solid sections.
caps={}
for face,t in tiles:
    key=tuple(sorted(tuple(round(c,4) for c in v.co) for v in face.verts))
    caps.setdefault(key,[]).append(face)
for faces in caps.values():
    if len(faces)==2 and faces[0].normal.dot(faces[1].normal)<-.999:
        for f in faces: bm.faces.remove(f)
tiles=[(f,t) for f,t in tiles if f.is_valid]
uv=bm.loops.layers.uv.new()
for face,t in tiles:
    axes=sorted(range(3),key=lambda i:abs(face.normal[i]))[:2]
    for j,i in enumerate(axes):
        vals=[v.co[i] for v in face.verts]
        for loop in face.loops:
            u=(loop.vert.co[i]-min(vals))/max(.00001,max(vals)-min(vals))
            loop[uv].uv[j]=((t%4 if not j else 3-t//4)+.035+.93*u)/4
mesh=bpy.data.meshes.new('Inari')
bm.to_mesh(mesh)
bm.free()
ob=bpy.data.objects.new('Inari',mesh)
s.collection.objects.link(ob)
bpy.context.view_layer.objects.active=ob
ob.select_set(True)
m=bpy.data.materials.new('Inari')
m.use_nodes=True
mesh.materials.append(m)
bs=m.node_tree.nodes.get('Principled BSDF')
for fname,socket in [('D','Base Color'),('N','Emission Strength')]:
    node=m.node_tree.nodes.new('ShaderNodeTexImage')
    node.image=bpy.data.images.load(str(out/f'Inari_{fname}.dds'))
    node.image.alpha_mode='CHANNEL_PACKED'
    node.image.pack()
    m.node_tree.links.new(node.outputs['Color' if fname=='D' else 'Alpha'],bs.inputs[socket])
    if fname=='D': m.node_tree.links.new(node.outputs['Color'],bs.inputs['Emission Color'])
mesh.calc_loop_triangles()
path=str(out/'Inari.mesh')
assert 'FINISHED' in getattr(bpy.ops,'export').kenshi_ogre_objects(filepath=path,export_colour=False,export_skeleton=False,export_animation=False,export_poses=False,apply_modifiers=False,tangent_format='TANGENT_4')
s.render.engine='CYCLES'
s.cycles.samples=6
s.cycles.use_denoising=True
s.world=bpy.data.worlds.new('Sky')
s.world.color=(.5,.58,.68)
if 'AgX' in s.view_settings.view_transform: s.view_settings.look='AgX - Medium High Contrast'
s.camera=bpy.data.objects.new('Camera',bpy.data.cameras.new('Camera'))
s.collection.objects.link(s.camera)
s.camera.data.type='ORTHO'
s.camera.data.ortho_scale=136
def aim(o,p):
    o.location=p
    o.rotation_euler=(Vector((0,0,32))-o.location).to_track_quat('-Z','Y').to_euler()
aim(s.camera,(108,-221,73))
for p,power,color in [((-80,-125,160),410000,(1,.81,.59)),((75,85,115),320000,(.66,.87,1))]:
    bpy.ops.object.light_add(type='AREA')
    light=bpy.context.object
    aim(light,p)
    light.data.energy=power
    light.data.size=72
    light.data.color=color
s.render.resolution_x=s.render.resolution_y=1200
s.render.resolution_percentage=100
s.render.film_transparent=True
s.render.filepath=str(art/'Santuario.png')
bpy.ops.wm.save_as_mainfile(filepath=str(art/'Inari.blend'))
ob.hide_render=True
before=set(s.objects)
assert 'FINISHED' in getattr(bpy.ops,'import').kenshi_ogre_objects(filepath=path,import_normals=True,cleanup_vertices='NONE',use_selected_skeleton=False,import_animations=False)
loaded,=[o for o in set(s.objects)-before if o.type=='MESH']
loaded.data.calc_loop_triangles()
assert len(loaded.data.loop_triangles)==len(mesh.loop_triangles) and loaded.data.uv_layers.active
assert (loaded.dimensions-ob.dimensions).length<.1
loaded.data.materials.clear()
loaded.data.materials.append(m)
print('ROUNDTRIP',loaded.dimensions[:],len(loaded.data.loop_triangles),flush=True)
# Clip the buried part for the generated inventory icon and previews only.
clip=bmesh.new()
clip.from_mesh(loaded.data)
bmesh.ops.bisect_plane(clip,geom=list(clip.verts)+list(clip.edges)+list(clip.faces),plane_co=(0,0,-5.65),plane_no=(0,0,1),clear_inner=True)
clip.to_mesh(loaded.data)
clip.free()
bpy.ops.render.render(write_still=True)
aim(s.camera,(0,-210,25))
s.camera.data.ortho_scale=114
s.render.filepath=str(art/'Frente.png')
bpy.ops.render.render(write_still=True)
aim(s.camera,(91,-221,99))
s.camera.data.ortho_scale=136
s.render.resolution_x=s.render.resolution_y=256
s.render.filepath=str(out/'Inari.png')
bpy.ops.render.render(write_still=True)
