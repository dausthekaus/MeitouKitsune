"""Add two concentric rings to the existing iris fans, carrying every facial pose."""
import numpy as np
import struct as s

def pupils(b,sex,read,chunks,chunk):
 a,u,p,g,e,buffers=read(b)
 center=np.array([.16419,.83615] if sex=='female' else [.11098,.74299])
 uv=buffers[1][:,1:3]%1
 faces=np.frombuffer(b[p+6:g],'<u2').reshape(-1,3)
 iris=(np.linalg.norm(uv-center,axis=1)[faces]<.0001).any(1)
 assert iris.sum()==(24 if sex=='female' else 36)
 n=len(uv)
 points=[];tri=[]
 for c,l,r in faces[iris].astype(int):
  assert np.linalg.norm(uv[c]-center)<.0001
  A=n+len(points)
  for ring in [0,1]:
   for outer in [l,r]:
    # Fit a slim vertical ellipse inside the original round iris.
    dx,dy=uv[outer]-uv[c]
    vertical=abs(dy)/np.hypot(dx,dy)
    t=.117/np.sqrt(1-.974*vertical**2)
    points.append((c,outer,t if ring==0 else .44+.54*t,.44 if ring==0 else .72))
  tri.extend([(c,A,A+1),(A,A+2,A+1),(A+1,A+2,A+3),(A+2,l,A+3),(A+3,l,r)])
 indices=np.vstack((faces[~iris],tri)).astype('<u2').tobytes()
 geo=s.pack('<I',n+len(points))+b[g+10:g+112]
 for index,v in enumerate(buffers):
  new=[]
  for c,o,t,texture in points:
   row=v[c].copy()
   if index==0:
    row+=t*(v[o]-v[c])
    row[3:]/=np.linalg.norm(row[3:])
   else:
    row[1:3]+=texture*(v[o,1:3]-v[c,1:3])
   new.append(row)
  raw=np.vstack((v,new)).astype('<f4')
  geo+=chunk(0x5200,s.pack('<HH',index,raw.strides[0])+chunk(0x5210,raw.tobytes()))
 end=b.index((sex+'_skeleton.skeleton').encode())-6
 weights=b[e:end]+b''.join(chunk(0x4100,s.pack('<IHf',n+i,21,1)) for i in range(len(points)))
 sub=chunk(0x4000,b[u+6:p]+s.pack('<?I?',False,len(indices)//2,False)+indices+chunk(0x5000,geo)+weights)
 start=b.index(b'wide_cheekbones')-12
 poses=bytearray()
 for tag,i,j in chunks(b,start+6,len(b)):
  assert tag==0xc100
  k=b.index(b'\n',i)+4
  values={idx:np.array(d) for idx,*d in s.iter_unpack('<6xI3f',b[k:j])}
  extra=bytearray()
  for m,(c,o,t,_) in enumerate(points,n):
   if c in values or o in values:
    delta=values.get(c,0)*(1-t)+values.get(o,0)*t
    extra.extend(chunk(0xc111,s.pack('<I3f',m,*delta)))
  poses.extend(chunk(tag,b[i+6:j]+extra))
 if sex=='female':
  # Separate the optional expression from the neutral facial details.
  x,y,z=buffers[0][:,:3].T
  dx=x+.034
  front=np.clip((z-.86)/.22,0,1)
  lip=np.exp(-((abs(dx)-.206)/.114)**2-((y-17.36)/.155)**2)*front
  cheek=np.exp(-((abs(dx)-.363)/.161)**2-((y-17.69)/.247)**2)*front
  brow=np.exp(-((dx-.423)/.195)**2-((y-18.265)/.087)**2)*front
  def pose(name,delta):
   payload=bytearray(name.encode()+b'\n\x01\x00\x00')
   for index in np.where(np.max(np.abs(delta),axis=1)>.00005)[0]:
    payload.extend(chunk(0xc111,s.pack('<I3f',index,*delta[index])))
   poses.extend(chunk(0xc100,payload))
  # Keep the original corners at rest. Emphasize the vermilion and the lip seam.
  mask=front*np.exp(-(dx/.166)**4)
  seam=17.385-.022*(dx/.20)**2
  relief=mask*(.014*np.exp(-((y-seam-.058)/.038)**2)
               +.013*np.exp(-((y-seam+.052)/.037)**2)
               -.012*np.exp(-((y-seam)/.019)**2))
  pose('inari_detail',np.c_[np.zeros_like(x),.022*cheek+.044*brow,cheek*.024+relief])
  pose('inari_smile',np.c_[np.sign(dx)*lip*.026,lip*(.101+.033*np.sign(dx)),-lip*.012])
 return b[:a]+chunk(0x3000,b[a+6:u]+sub+b[end:start]+chunk(0xc000,poses))
