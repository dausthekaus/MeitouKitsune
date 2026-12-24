"""Isolated tail preview driven by the matrices from the Meitou verification harness."""
from mesh import *
from PIL import Image, ImageDraw, ImageFont
import subprocess
b=(out/'female16.mesh').read_bytes()
a,u,p,g,e,v=read(b)
ids=np.frombuffer(b[p+6:g],'<u2').reshape(-1,3)
xyz=v[0][:,:3]
idx=np.where((xyz[:,1]<11.5)&(xyz[:,2]<-.5))[0]
ids=ids[np.isin(ids,idx).all(1)]-idx[0]
points=np.c_[xyz[idx],np.ones(len(idx))]
steps=np.clip((-points[:,2]-1.03)/9.55*6,0,6)
wt=np.maximum(0,1-np.abs(steps[:,None]-np.arange(7)))
mat=np.fromfile('/tmp/female.tail','<f4').reshape(-1,6,4,4)
font=ImageFont.truetype('/usr/share/fonts/google-noto/NotoSans-Regular.ttf',26)
small=ImageFont.truetype('/usr/share/fonts/google-noto/NotoSans-Regular.ttf',18)
W,H=800,440
pipe=subprocess.Popen(['ffmpeg','-v','error','-y','-f','rawvideo','-pix_fmt','rgb24','-s','800x440','-r','15','-i','-','-c:v','libopenh264','-b:v','3M','-pix_fmt','yuv420p','-movflags','+faststart','tail.mp4'],stdin=subprocess.PIPE)
base=Image.new('RGB',(W,H),'#182027')
draw=ImageDraw.Draw(base)
draw.text((36,24),'MEITOU    /    KITSUNE     0.4',font=small,fill='#dbad84')
draw.line((36,65,764,65),fill='#45515a')
draw.line((36,378,764,378),fill='#45515a')
for frame,m in enumerate(mat):
 im=base.copy();d=ImageDraw.Draw(im)
 d.text((36,390),['Reposo','Caminata','Carrera','Vuelta al reposo'][frame//60],font=font,fill='#ece7df')
 d.text((567,397),'Prueba de movimiento',font=small,fill='#adb7be')
 d.line((36,378,36+728*frame/239,378),fill='#f4b473',width=3)
 pt=np.einsum('ni,nij->nj',points,(wt@np.vstack([np.eye(4)[None],m]).reshape(7,16)).reshape(-1,4,4))[:,:3]
 angle=2.28
 co,si=np.cos(angle),np.sin(angle)
 pt=pt@np.array([[co,0,si],[0,1,0],[-si,0,co]])
 f=pt[ids]
 normals=np.cross(f[:,1]-f[:,0],f[:,2]-f[:,0])
 normals/=np.maximum(1e-8,np.linalg.norm(normals,axis=1)[:,None])
 light=np.clip(normals@[-.3,.72,.59],0,1)
 rgb=(np.array([224,131,74])*(.43+.64*light[:,None])).astype(int)
 coords=(f[:,:,:2]*[51,-48]+[175,607]).round().astype(int).reshape(-1,6).tolist()
 cols=rgb.tolist()
 for i in np.argsort(f[:,:,2].mean(1)):
  if normals[i,2]>0:d.polygon(coords[i],fill=tuple(cols[i]))
 if frame in [30,145,170]:im.save(f'/tmp/tail{frame}.png')
 pipe.stdin.write(im.tobytes())
pipe.stdin.close()
assert pipe.wait()==0
