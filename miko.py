"""Generate fitted kosode and split hakama with the local Kenshi skinning."""
from mesh import root,out,read,chunks,s,np
from atlas import save,Image

for female in (True,False):
    suffix='_F' if female else ''
    for source,name in [('Monk coat','Kosode'),('Samurai pants light','Hakama')]:
        b=bytearray((root/f'data/items/armour/meshes/{source}{suffix}.mesh').read_bytes())
        a,u,p,g,e,v=read(b)
        x,y,z=v[0][:,:3].T
        tri=np.frombuffer(b[p+6:g],'<H').reshape(-1,3)
        assert len(x)==len(np.unique(tri))==tri.size
        uv=v[1][:,-8:-6]
        uv[:,0]=.5+x/8
        uv[:,1]=(18-y)/16
        if name=='Kosode':
            # Isolate sleeve triangles for independent cuff embroidery.
            weight=np.zeros(len(x))
            for k,i,j in chunks(b,e,u+s.unpack_from('<I',b,u+2)[0]):
                if k==0x4100:
                    idx,bone,w=s.unpack_from('<IHf',b,i+6)
                    if bone in (16,17,24,25): weight[idx]+=w
            sleeve=tri[weight[tri].mean(1)>.5].ravel()
            uv[sleeve,0]=.06+.018*z[sleeve]
            flare=weight*np.clip((13-y)/3,0,1)
            x+=np.sign(x)*flare*(.24+.28*(abs(x)-1.5))
            z+=flare*(z+.66)*.35
            y-=flare*np.clip(-z,0,2)*.38
        else:
            pleat=np.clip((10-y)/5,0,1)
            x*=1+pleat*.095
            z+=pleat*(.08*np.sin(abs(x)*14)+.06*z)
            y-=pleat*.42
        # Update OGRE bounding box and sphere.
        for k,i,j in chunks(b,u+s.unpack_from('<I',b,u+2)[0],len(b)):
            if k==0x9000:
                pts=v[0][:,:3]
                s.pack_into('<7f',b,i+6,*pts.min(0),*pts.max(0),np.linalg.norm(pts,axis=1).max())
        (out/f'{name}{suffix}.mesh').write_bytes(b)

j,i=np.indices((1024,1024),dtype='f')
x=i/128-4
y=18-j/64
rng=np.random.default_rng(32)
grain=rng.normal(0,6,x.shape)+3*np.cos(i*2)+3*np.sin(j*2)
sleeve=x<-3.22
obi=(abs(y-11.25)<.68)&~sleeve
for variant,red,shade in [('Miko',[153,45,32],[78,24,21]),('Aoi',[39,79,153],[20,38,80])]:
    ivory=[219,207,176]
    gold=[221,171,85]
    silk=np.zeros((*x.shape,3))
    silk[:]=ivory
    skirt=np.where(sleeve,y<10.25,y<10.65)
    silk[skirt]=red
    # Crossed lapels and inner piping.
    edge=np.minimum(abs(y-13.35-2*x),abs(y-13.55+2*x)+(y<13.85)*10)
    collar=(y>11.85)&~sleeve
    silk[collar&(edge<.56)]=shade
    silk[collar&(edge<.46)]=red
    silk[collar&(abs(edge-.32)<.045)]=gold
    silk[obi]=shade
    for h in [3.5,3.66,10.64,11.85,11.25,11.36]:
        silk[np.where(sleeve,abs(y-h+.44)<.046,abs(y-h)<.046)]=gold
    diamond=abs(x)*1.3+abs(y-11.3)
    silk[diamond<.49]=gold
    silk[diamond<.39]=red
    silk[diamond<.2]=ivory
    # Rows of overlapping seigaiha arcs above the hem and on the cuffs.
    h=y-3.75
    for row in range(4):
        d=np.hypot((x+.24*row)%.48-.24,h-.23*row)
        silk[(d<.34)&(h>.23*row)&(d%.08<.021)&skirt]=gold
    for cx,cy,r in [(-1.27,6,.6),(-.85,6.9,.31),(1.64,5.8,.36),(-1.02,14.1,.31)]:
        d=np.hypot(x-cx,y-cy)/r
        petal=.72+.24*np.cos(5*np.arctan2(y-cy,x-cx))
        silk[(abs(d-petal)<.055)|(d<.15)]=gold
    silk[sleeve&(abs(y-9.65)<.08)]=gold
    silk[sleeve&(abs(y-9.50)<.035)]=gold
    folds=np.sin(14*abs(x)+.17*y)
    silk*=1-(.17*(1-folds)*skirt+.12*obi)[:,:,None]
    img=Image.fromarray((silk+grain[:,:,None]).clip(0,255).astype('uint8'))
    img.putalpha(22)
    save(img,variant+'_D.dds')
# Clothing uses normal alpha for coverage. Diffuse alpha controls gloss.
normal=np.stack([128+grain,128+np.sin(j*2)*6,254+0*x,np.full_like(x,255)],2)
save(Image.fromarray(normal.astype('uint8')),'Miko_N.dds')
