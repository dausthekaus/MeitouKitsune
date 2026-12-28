from mesh import *
from PIL import Image, ImageDraw, ImageFont
def view(sex,style,angle,scale,height,width=640,H=680,face=None,robe=None,profile=None):
 zbuf=np.full((H,width),-1000.)
 img=np.zeros((H,width,3))+np.linspace([36,43,50],[74,78,79],H)[:,None,:]
 co,si=np.cos(angle),np.sin(angle)
 rot=np.array([[co,0,si],[0,1,0],[-si,0,co]])
 for layer in ((False,True,"Hakama","Kosode","KitsuneMask") if robe else (False,True)):
  gear=isinstance(layer,str)
  hair=layer is True
  b=(out/(sex+(str(style) if hair else '')+'.mesh')).read_bytes()
  if gear:b=(out/(layer+('_F' if sex=='female' else '')+'.mesh')).read_bytes()
  b=bytearray(b)
  a,u,p,g,e,v=read(b)
  if face and not hair and not gear:
   blue=face=='Aoi'
   weights=dict(big_eyes=.18 if blue else .08,long_nose=-.12 if blue else -.05,
       wide_mouth=-.12 if blue else .05,tiltup_eyes=-.10 if blue else .19,
       narrow_eyes=-.23 if blue else .12,wide_cheekbones=-.08 if blue else .17,
       narrow_jaw=.12 if blue else .19,up_chin=.12 if blue else .04)
   if face in ("Sumire","Hotaru","Akane","Inari","Ran"):
    keyfile=("Christina" if robe=="Aoi" else face)
    weights={k:float(w) for k,w in (line.rsplit(' ',1) for line in Path(f"obj/{keyfile}.weights").read_text().splitlines()) if ' ' not in k}
   for key,w in weights.items():
    i=b.find(key.encode()+b'\n')
    if i<0:continue
    j=i+len(key)+4
    while b[j:j+2]==b'\x11\xc1':
     idx,*delta=s.unpack_from('<I3f',b,j+6)
     v[0][idx,:3]+=np.array(delta)*w
     j+=22
  tri=np.frombuffer(b[p+6:g],'<u2').reshape(-1,3)
  pts=v[0][:,:3]@rot;norm=v[0][:,3:]@rot
  pts[:,0]=(width*.32 if height<15 and not robe else width*(.64 if profile=="Pony" else .5))+scale*pts[:,0];pts[:,1]=H/2-scale*(pts[:,1]-height)
  uv=v[1][:,:2] if hair else v[1][:,1:3]
  tex=np.array(Image.open(root/'data/character'/('hair/textures/Texture HairMod_Female03_LO.dds' if hair else f'skins/human_{sex}/human_{sex}_head_diffuse_HI.dds')).convert('RGBA'))
  if face and not hair and not gear:
   path=out/f'{sex}-aoi.dds' if blue else root/f'data/character/skins/human_{sex}/human_{sex}_head_variant3_diffuse_HI.dds'
   if face in ("Sumire","Hotaru","Akane","Inari","Ran"):path=out/f"female-{face.lower()}.dds"
   tex=np.array(Image.open(path).convert('RGBA'))
  if gear:
   uv=v[1][:,-8:-6]
   tex=np.array(Image.open(out/((layer if layer=="KitsuneMask" else robe)+"_D.dds")))
  for ids in tri:
   xy=pts[ids,:2]
   x0,y0=np.maximum(0,np.floor(xy.min(0)).astype(int));x1,y1=np.minimum([width,H],np.ceil(xy.max(0)).astype(int))
   if x0>=x1 or y0>=y1:continue
   ab,ac=xy[1:]-xy[0];det=ab[0]*ac[1]-ab[1]*ac[0]
   if abs(det)<.001:continue
   y,x=np.mgrid[y0:y1,x0:x1];dx=x-xy[0,0];dy=y-xy[0,1]
   m=(dx*ac[1]-dy*ac[0])/det;n=(dy*ab[0]-dx*ab[1])/det
   w=np.stack([1-m-n,m,n],axis=-1);z=w@pts[ids,2]
   mask=(w.min(2)>=-1e-6)&(z>zbuf[y,x])
   if not mask.any():continue
   x,y,w,z=x[mask],y[mask],w[mask],z[mask]
   tx,ty=((w@uv[ids]%1)*tex.shape[1::-1]).astype(int).T
   colors=tex[ty,tx]
   if hair:
    i=0 if style%2==0 else 2
    keep=colors[:,i+1]>=(120 if i==0 else 20)
    rgb=np.array({"Pony":[144,63,39],"Short":[207,212,218],"Ran":[229,193,99],"Inari":[67,104,244] if robe=="Aoi" else [248,222,188],"Sumire":[225,212,239],"Hotaru":[206,203,200],"Akane":[134,68,47]}.get(profile or face,[228,125,66]))*(.32+.78*colors[:,i,None]/255)
   else:
    keep=np.ones(len(x),bool)
    rgb=colors[:,:3].astype(float)
    if not gear and (face=="Inari" or profile) and not robe:rgb[y>H/2+scale*(height-16.42)]=[61,81,101]
    if not gear and robe:rgb[y>H/2+scale*(height-16.42)]=[202,149,124]
    elif height<16 and not gear:rgb[:]=[100,111,123]
   light=np.clip((w@norm[ids])@[-.47,.65,.59],0,1)
   rgb*=.52+.64*light[:,None]
   zbuf[y[keep],x[keep]]=z[keep];img[y[keep],x[keep]]=rgb[keep]
 return Image.fromarray(img.clip(0,255).astype('uint8'))
if __name__=='__main__':

 font=ImageFont.truetype('/usr/share/fonts/google-noto/NotoSans-Regular.ttf',23)
 faces=Image.new('RGB',(1624,620),'#191e22')
 draw=ImageDraw.Draw(faces)
 for i,(sex,style,title) in enumerate([('female',16,'Aoi'),('female',17,'Kohaku'),('male',16,'Aoi'),('male',17,'Kohaku')]):
  faces.paste(view(sex,style,.08 if i%2==0 else -.14,126,18.55 if sex=='female' else 18.70,400,560,title),(408*i,0))
  draw.text((408*i+20,574),title,font=font,fill='#edc599')
 faces.save('faces.png')
 faces.resize((1080,412)).save('/tmp/kfaces.png')
 view('female',16,0,680,18.06,960,230,'Aoi').save('aoi.png')
 new=Image.new('RGB',(1516,704),'#191e22')
 draw=ImageDraw.Draw(new)
 for i,(style,title,angle) in enumerate([(18,'Sumire',.12),(19,'Hotaru',-.18),(16,'Akane',.2)]):
  new.paste(view('female',style,angle,144,18.48,500,636,title),(508*i,0))
  draw.text((508*i+24,650),str(i+7)+'    /    '+title,font=font,fill='#edc599')
 new.save('faces-0.5.png')
