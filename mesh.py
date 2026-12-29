from eyes import pupils
from pathlib import Path
import struct as s, numpy as np
root=Path.home()/'.local/share/Steam/steamapps/common/Kenshi'
def chunks(b,i,end):
 while i<end:
  t,n=s.unpack_from('<HI',b,i)
  assert n>=6 and i+n<=end,(t,n,i,end)
  yield t,i,i+n
  i+=n
def read(b):
 start=b.index(b'\n')+1
 sub=start+7
 p=b.index(b'\n',sub+6)+1
 shared,n,wide=s.unpack_from('<?I?',b,p)
 assert not shared and not wide
 g=p+6+n*2
 size,count=s.unpack_from('<II',b,g+2)
 buffers=[]
 for t,i,j in chunks(b,g+10,g+size):
  if t==0x5200:
   stride=s.unpack_from('<H',b,i+8)[0]
   buffers.append(np.frombuffer(b,'<f',count*stride//4,i+16).reshape(count,-1))
 return start,sub,p,g,g+size,buffers

out=Path('mod/Meitou Kitsune')
out.mkdir(parents=True,exist_ok=True)
def face(sex):
 b=bytearray((root/f'data/character/meshes/human/human_{sex}.mesh').read_bytes())
 xyz=read(b)[-1][0][:,:3]
 # Bake a neutral expression from original morphs, preserving every slider and skin weight.
 female=sex=='female'
 morphs=dict(big_eyes=.74 if female else .58,tiltup_eyes=.58 if female else .53,
             wide_nose=-.42 if female else -.33,long_nose=-.43 if female else -.31,
             wide_mouth=-.24 if female else -.17,narrow_jaw=.39,wide_chin=-.29,
             up_chin=.22,high_brows=.24,high_brow=.14,tiltup_nose=.14,
             shallow_eyes=.41 if female else .26,narrow_eyes=.13 if female else .12,close_eyes=-.12,wide_cheekbones=.13,arch_nose=-.24)
 for name,weight in morphs.items():
  i=b.find(name.encode()+b'\n')
  if i<0:continue
  assert b[i-6:i-4]==b'\x00\xc1'
  j=i+len(name)+4
  while b[j:j+2]==b'\x11\xc1':
   index,*delta=s.unpack_from('<I3f',b,j+6)
   xyz[index]+=np.array(delta)*weight
   j+=22
 x,y,z=xyz.T
 # Draw the ear rims close to the temples, taper the lower jaw.
 h=18.08 if sex=='male' else 17.89
 x-=np.sign(x)*np.maximum(abs(x)-.755,0)*.91*np.exp(-((y-h)/.43)**4-((z-.05)/.38)**4)
 x*=1-.065*np.exp(-((y-h+.7)/.38)**2)*np.clip(z+.1,0,1)
 if female:
  # Compress the lower face, leaving the hairline and neck unchanged.
  mask=np.clip((z-.12)*1.7,0,1)*np.exp(-((y-h+.54)/.64)**4)
  y+=.085*mask
  x*=1-.055*mask
 assert np.isfinite(xyz).all()
 (out/f'{sex}.mesh').write_bytes(pupils(b,sex,read,chunks,chunk))

def unit(v):return v/np.linalg.norm(v)
def model(sex,style,count=None):
 if count is None:count=9 if style in (22,24) else 1
 nine=count>1
 if style==22:style=18
 pos=[];uv=[];bones=[];faces=[]
 def loft(rings,bone,flip=False):

  for i,ring in enumerate(rings):
   n=len(ring)
   for j,(pt,tex) in enumerate(ring):
    pos.append(pt);uv.append(tex);bones.append(bone)
    if i and j:
     k=len(pos)-1
     for tri in [(k-n-1,k-n,k),(k-n-1,k,k-1)]:
      faces.append(tri[::-1] if flip else tri)
 def tuft(base,tip,r,bone):
  d=unit(tip-base);a=unit(np.cross(d,[1.,0,0]));c=np.cross(d,a)
  loft([[(base+(tip-base)*t+r*w*(a*np.cos(q)+c*np.sin(q)),(((.34+.003*q,.39+.035*t) if style%2==0 else (.948+.003*q,.218+.034*t)) if bone==21 else (.18+.108*q,.12+.46*t)))
         for q in np.linspace(0,2*np.pi,9)] for t,w in [(0,.65),(.32,1),(.72,.53),(1,.012)]],bone)
 for side in [-1,1]:
  rings=[]
  for t,w in [(0,.4),(.16,.56),(.32,.55),(.49,.47),(.7,.32),(.91,.13),(.985,.042),(1,.004)]:
   ring=[]
   for q in np.linspace(0,2*np.pi,33):
    u=np.cos(q);front=max(0,-np.sin(q))
    inset=front**5
    x=.58+.69*t+.06*np.sin(t*np.pi)+.87*w*u
    y=(18.42 if sex=='female' else 18.59)+1.75*t-.15*w*u
    z=.22-.18*t+w*(-.64*np.sin(q)-.53*inset-.28*u)
    ring.append(([side*x,y,z],(.1+.79*q/(2*np.pi),.14+.33*t-.22*inset*np.sin(t*np.pi))))
   rings.append(ring)
  loft(rings,21,side<0)
  for i in range(6):
   y=(18.96 if sex=='female' else 19.13)+i*.056
   tuft(np.array([side*(.76+.048*i),y,.39]),np.array([side*(1.16+.035*i),y+.21+i*.036,.42-i*.026]),.086,21)
 if style in (18,19,20):
  # Layered locks start underneath the original hair and fan over the back.
  for i in range(15):
   lane=(i-7)/7
   rings=[]
   for t in np.linspace(0,1,23):
    fall=6.75 if style in (18,20) else 5.45
    y=18.26-t*(fall-.97*lane**2+.25*np.cos(5*i))
    if style in (18,20):
     x=lane*(.76+.62*np.sin(t*2.44))+.12*np.sin(8*t+lane*3)
     z=-.85-.98*np.sin(t*1.85)+.42*lane**2+.11*np.sin(i*2+t*7)
    else:
     x=lane*(.81+.13*np.cos(t*7))+1.25*t**2+.32*np.sin(6*t)
     z=-.84-1.46*np.sin(2.65*t**1.18)+.38*lane**2+.12*np.sin(i*3+8*t)
    r=.235*np.interp(t,[0,.17,.64,.88,1],[.58,1,.94,.58,.009])
    rings.append([([x+r*np.cos(q),y,z+r*.8*np.sin(q)],(.12+.11*q,.1+.47*t)) for q in np.linspace(0,2*np.pi,11)])
   loft(rings,14)
 if style==20:
  # Loose, tapered waves falling forward from the temples over both shoulders.
  for side in (-1,1):
   for k in range(6):
    rings=[]
    for t in np.linspace(0,1,29):
     h=18.69-(4.12+.52*np.cos(k*2.3)+.14*side)*t
     x=.56+.06*k+.47*np.sin(t*2.6)+.102*np.sin(9*t+k*.43+side*.42)*np.sin(t*2.4)+.16*t
     z=.40-.145*k+.88*t+.095*np.sin(6*t+k*.31)+.68*t*t
     r=(.122+.024*np.cos(k))*np.interp(t,[0,.14,.54,.86,1],[.2,1,.93,.55,.015])
     rings.append([([side*x+r*np.cos(q),h,z+1.21*r*np.sin(q)],(.13+.095*q,.14+.43*t)) for q in np.linspace(0,2*np.pi,11)])
    loft(rings,14)
 if style in (24,26,28,30,32):
  # Elliptical strands swept along cubic curves. The moving frame keeps
  # the UVs parallel with the lock even where the ponytail doubles back.
  def lock(points,width,depth,bone=21,steps=14,axis=(1,0,0)):
   pts=np.array(points,dtype=float)
   pts[:,1]+=.18 if sex=='male' else 0
   def curve(t):
    v=1-t
    return np.array([v**3,3*t*v*v,3*t*t*v,t**3])@pts
   rings=[]
   a=np.array(axis,float)
   for t in np.linspace(0,1,steps):
    d=unit(curve(t+.001)-curve(t-.001))
    c=unit(np.cross(d,a));a=np.cross(c,d)
    r=np.interp(t,[0,.24,.57,.84,1],[.36,1,.93,.52,.022])
    rings.append([(curve(t)+r*(a*width*np.cos(q)+c*depth*np.sin(q)),(.16+.104*q,.12+.45*t)) for q in np.linspace(0,2*np.pi,11)])
   loft(rings,bone)
  if style==24:
   # Soft bob, turned-out ends at the jaw and an off-centre fringe.
   for sign in (-1,1):
    for k in range(10):
     q=.76+.244*k
     x,z=sign*np.sin(q),np.cos(q)
     h=16.75+.16*np.cos(2.4*k+.8*sign)
     lock([(.54*x,19.11,.63*z), (1.03*x,18.72,1.17*z),
           (1.08*x,17.08,1.22*z), (1.32*x,h,1.41*z+.16)],.215,.128,axis=(z,0,-x))
    for k in range(3):
     lock([(.42*sign,19,.6),(.87*sign,18.64,1.04),
           ((.82+.11*k)*sign,17.25,.9-.15*k),((.73+.12*k)*sign,16.96-.14*k,.69-.2*k)],.135,.082)
   for k in range(9):
    x=(k-4)*.17
    h=18.48+.102*np.cos(2.7*k)-.21*abs(x)+.19*x
    lock([(-.38+x*.54,19.22,.43),(-.21+x*.79,19.05,1.19-.3*x*x),
          (x-.14,18.71,1.37-.49*x*x),(x+.12,h,1.29-.67*x*x)],.159,.071)
  elif style==26:
   # Gathered at the crown; arch away from the ears, fall over the spine.
   for i in range(16):
    q=i*np.pi/8
    x,z=np.sin(q),np.cos(q)
    lock([(.12*x,18.86,-.97),(.75*x,20.02+.4*z,-2.44),
          (.41+.52*x,15.45,-2.14+.64*z),
          (-.45+.44*x,13.04+.54*z+.15*np.sin(i*2),-2.89+.48*z)],.198,.18,14,30)
   for sign in (-1,1):
    lock([(.39*sign,19,.64),(.88*sign,18.74,.94),
          (.97*sign,17.05,.68),(.80*sign,16.69,.97)],.103,.082)
    # Layers swept behind the temple meet the gathered base.
    for k in range(6):
     lock([(.64*sign,18.88,.61), (1.08*sign,18.16-.136*k,.57-.11*k),
           (1.08*sign,17.95-.127*k,-.91),(.17*sign,18.85,-1.13)],.148,.122,axis=(0,1,0))
  elif style in (30,32):
   # Gather from the temples, keeping the roots below the ears.
   for side in (-1,1):
    for i in range(7):
     f=i/6
     lock([(.44*side,19,.64-f), (1.23*side,18.58-.65*f,.55-f),
           (1.03*side,17.64-.37*f,-.82), ((.49 if style==30 else .94)*side,17.62,-.93)],.18,.14,axis=(0,1,0))
    for k in range(3):
     x=side*(.75+.09*k)
     lock([(.46*side,19,.62),(x,18.42,1.12-.13*k),
           (1.13*side,17.32,.85-.12*k),(side*(.83+.14*k),16.86-.21*k,1.11-.18*k)],.126,.083,14)
   for i in range(9):
    x=(i-4)*.165
    h=18.51+.14*abs(x)+.07*np.cos(i*2.1)
    lock([(.35+x*.5,19.2,.31),(.28+x*.86,19.08,1.03),
          (x+.06,18.72,1.39-.55*x*x),(x-.17,h,1.31-.55*(x-.17)**2)],.14,.082)
   if style==30:
    # Koharu: three woven strands draped over one shoulder.
    for i in range(9):
     k=(i-4)/4
     lock([(.58*k,18.94,-.54),(.88*k,18.57,-1.48),
           (1.34+.42*k,16.8,-1.65),(1.31+.25*k,16.41,.76)],.21,.19,14)
    for strand in range(3):
     rings=[]
     for t in np.linspace(0,1,82):
      a=4.5*np.pi*t+strand*2*np.pi/3
      w=np.interp(t,[0,.16,.76,.84,.91,1],[.56,1,.78,.38,.68,.01])
      x=1.31-.40*t+.26*w*np.cos(a)
      y=16.75-4.44*t+(.18 if sex=='male' else 0)
      z=.39+1.48*np.sin(1.74*t)+.13*w*np.sin(2*a)
      rings.append([([x+.225*w*np.cos(q),y,z+.195*w*np.sin(q)],(.16+.104*q,.12+.45*t)) for q in np.linspace(0,2*np.pi,11)])
     loft(rings,14)
   else:
    # Suzume: paired low tails curling outward below the shoulders.
    for side in (-1,1):
     for k in range(10):
      a=k*np.pi/5
      x,z=np.cos(a),np.sin(a)
      lock([(.77*side,17.97,-.74),((1.95+.54*x)*side,17.42,-1.29+.56*z),
            ((1.22+.59*x)*side,14.36,-1.98+.61*z),((2.12+.32*x)*side,13.91+.43*z,-1.12+.39*z)],.197,.178,14,23)
  else:
   # Broken outline around the nape, cropped sideburns and swept bangs.
   for k in range(21):
    q=1.02+k*.21
    x,z=np.sin(q),np.cos(q)
    lock([(.71*x,18.99,.82*z),(.94*x,18.42,1.1*z),
          (.99*x,18.04,1.15*z), (1.08*x,17.65+.21*np.sin(k*4),1.21*z)],.14,.095,axis=(z,0,-x))
   for k in range(7):
    x=(k-3)*.19
    lock([(.32+x*.55,19.29,.29),(.2+x,19.17,.89-.32*x*x),
          (x-.12,18.96,1.25-.48*x*x),(x-.27,18.67+.1*np.sin(k*2),1.23-.68*(x-.27)**2)],.14,.091)
 # Curved brush with an upswept tip and overlapping tapered guard locks.
 for lane in np.arange(count)-(count-1)/2:
  def path(t):
   if nine:
    # Spread from one root. Curl each tip at a slightly different angle.
    angle=lane*{3:.78,6:.66,9:.555}[count] + .18*np.sin(4*t+lane*.72)*t
    reach=(8.55-.32*abs(lane))*t*abs(t)**.14
    return np.array([-.06+reach*np.sin(angle),10.18+reach*np.cos(angle)-1.24*np.sin(np.pi*t),-1.03-9.55*t])
   return np.array([-.06+1.85*t*t,10.18-4.15*np.sin(2.48*t)+.24*np.sin(2*np.pi*t),-1.03-9.55*t])
  def frame(t):
   d=unit(path(t+.001)-path(t-.001));a=unit(np.cross(d,[0,1,0]))
   return a,np.cross(d,a)
  def radius(t):return np.interp(t,[0,.13,.32,.53,.72,.89,.98,1],[.32,.59,.94,1.18,1.09,.62,.15,.005])
  rings=[]
  for t in np.linspace(0,1,29 if nine else 41):
   a,c=frame(t);ring=[]
   for q in np.linspace(0,np.pi*2,17 if nine else 33):
    r=radius(t)*(.93 if nine else 1)*(1+.035*np.sin(8*q+6*t))
    ring.append((path(t)+r*(a*np.cos(q)+c*1.12*np.sin(q)),(.08+.84*q/(2*np.pi),.12+.39*np.sin(np.pi*t))))
   rings.append(ring)
  loft(rings,1)
  for i,t in enumerate(np.linspace(.32,.81,4 if nine else 7)):
   a,c=frame(t)
   for q in np.arange(6 if nine else 10)*(np.pi/3 if nine else .62831853)+i*1.73:
    v=a*np.cos(q)+1.12*c*np.sin(q)
    end=t+.139+.024*np.sin(q*3)
    tuft(path(t)+v*radius(t)*.75,path(end)+v*(radius(end)+(.035 if nine else .24)),(.24 if nine else .32)*radius(t),1)
 xyz=np.asarray(pos);f=np.asarray(faces);norm=np.zeros_like(xyz)
 l,m,r=xyz[f].transpose(1,0,2)
 for col in f.T:np.add.at(norm,col,np.cross(m-l,r-l))
 norm/=np.linalg.norm(norm,axis=1)[:,None]
 tangent=np.cross(norm,[0,1,0]);tangent/=np.linalg.norm(tangent,axis=1)[:,None]
 return np.c_[xyz,norm],np.c_[uv,uv,np.cross(norm,tangent),tangent],bones,f

def chunk(t,payload):return s.pack('<HI',t,len(payload)+6)+payload
def hair(sex,style,modeldata,name=None,bare=False):
 b=(root/f'data/character/hair/meshes/Haircut_{sex.title()}{16+style%2}.mesh').read_bytes()
 a,u,p,g,e,v=read(b)
 if style in (24,26,28,30,32):
  v[0]=v[0].copy()
  x,y,z=v[0][:,:3].T
  cut=18.63+(.18 if sex=='male' else 0)
  lower=np.maximum(0,cut-y)
  if style==24:
   y+=.34*lower
  else:
   # Shorten the vanilla curtain, leaving a fitted scalp beneath the locks.
   r=np.clip(lower/1.5,0,1)
   x*=1-.07*r
   z*=1-.10*r
   y+=lower*(.61 if style==28 else .52)
   if style==28:y+=r*.09*np.sin(12*x+4*z)
 if style==19:
  # Feather the blunt back edge of the original cut into the longer layers.
  v[0]=v[0].copy()
  x,y,z=v[0][:,:3].T
  blend=np.clip((18.6-y)/.9,0,1)*np.clip((-z-.34)/.56,0,1)
  y-=blend*(.54+.23*np.sin(19*x))
  z-=blend*.23
 end=u+s.unpack_from('<I',b,u+2)[0]
 xyz,tex,bones,f=modeldata
 if bare:v=[a[:0] for a in v]
 n=len(v[0]);total=n+len(bones)
 assert total<65536 and np.isfinite(tex).all()
 indices=(b"" if bare else b[p+6:g])+(f+n).astype('<u2').tobytes()
 geo=s.pack('<I',total)+b[g+10:g+112]
 for index,extra in enumerate((xyz,tex)):
  raw=np.vstack((v[index],extra)).astype('<f4')
  geo+=chunk(0x5200,s.pack('<HH',index,raw.strides[0])+chunk(0x5210,raw.tobytes()))
 weights=bytearray(b[e:e+8]) if bare else bytearray(b[e:end])
 for i,bone in enumerate(bones):
  influences=[(bone,1.)]
  if bone==14:
   h=xyz[i,1]
   head=np.clip((h-16.2)/1.55,0,1)
   spine=np.clip((14.6-h)/2.4,0,1)
   influences=[(21,head),(14,1-head-spine),(13,spine)]
  for joint,weight in influences:
   if weight>0:weights.extend(chunk(0x4100,s.pack('<IHf',i+n,joint,weight)))
 sub=chunk(0x4000,b[u+6:p]+s.pack('<?I?',False,len(indices)//2,False)+indices+chunk(0x5000,geo)+weights)
 points=np.vstack((v[0][:,:3],xyz[:,:3]))
 bounds=chunk(0x9000,s.pack('<7f',*points.min(0),*points.max(0),np.linalg.norm(points,axis=1).max()))
 assert b[-23:-21]==b'\x00\xa0'
 result=b[:a]+chunk(0x3000,b[a+6:u]+sub+bounds+b[-23:])
 a,u,p,g,e,v=read(result)
 assert len(v[0])==total and np.frombuffer(result[p+6:g],'<u2').max()<total
 assert all(t==0x4100 for t,i,j in chunks(result,e+8,u+s.unpack_from('<I',result,u+2)[0]))
 (out/((name or f'{sex}{style}')+'.mesh')).write_bytes(result)
if __name__=='__main__':
 for sex in ['male','female']:
  face(sex)
  for style in (*range(16,21),22,24,26,28,30,32):hair(sex,style,model(sex,style))
 import xml.etree.ElementTree as ET
 editor=ET.parse(root/'data/editor/editor_data_human.xml')
 # Ranges relative to the new neutral face.
 for row in editor.iter('Range'):
  limits={'big_eyes':(-55,17),'tiltup_eyes':(-44,48),'wide_nose':(-18,77),'long_nose':(-22,82),'narrow_eyes':(-67,60)}
  if row.get('target') in limits:
   low,high=limits[row.get('target')]
   row.set('min',str(low));row.set('max',str(high));row.set('mid','0')
 female=editor.find("./Config[@gender='Female']")
 group=next(g for g in female if g.find("Range[@target='wide_mouth']") is not None)
 width=group.find("Range[@target='wide_mouth']")
 slider=ET.Element('Range',name='Sonrisa',target='inari_smile',min='0',max='100',mid='0',random_variation='0')
 slider.tail=width.tail
 group.insert(list(group).index(width)+1,slider)
 editor.write(out/'kitsune.xml',encoding='utf-8',xml_declaration=True)
