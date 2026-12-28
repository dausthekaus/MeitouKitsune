"""Lateral shrine mask. Local model axes are right, up and outward."""
from mesh import root,out,read,np,s,chunk
from atlas import Image,save
from PIL import ImageDraw

# Carved shell, curled rim and two high ear points
def contour(x):
    a=np.abs(x)
    top=.31-.12*a*a+.39*np.exp(-((a-.825)/.18)**2)-.27*a**19
    bottom=-.60+.52*a**1.7
    return bottom,top

P=[];UV=[];F=[]
def point(p,uv):
    P.append(p); UV.append(uv)
    return len(P)-1
def quad(a,b,c,d):
    F.extend([(a,b,c),(a,c,d)])
nx,ny=80,44
for back in (0,1):
    for j in range(ny+1):
        for i in range(nx+1):
            t=i*2/nx-1
            lo,hi=contour(t)
            y=lo+(hi-lo)*j/ny
            x=.53*t*(1-.23*(y+.02)**2-.11*max(y,0))
            z=.14-.155*t*t-.20*y*y+.175*np.exp(-((y+.32)/.20)**2-(x/.17)**2)
            z+=.045*np.exp(-((y-.04-.26*abs(x))/.055)**2)-.06*back
            k=point((x,y,z),(.5+.79*x,.52-.68*y) if not back else (.015,.015))
            if i and j:
                ids=(k-nx-2,k-nx-1,k,k-1)
                quad(*(ids[::-1] if back else ids))
stride=nx+1
N=stride*(ny+1)
rim=[*range(nx),*range(nx,N-1,stride),*range(N-1,N-nx-1,-1),*range(N-stride,0,-stride)]
for a,b in zip(rim,rim[1:]+rim[:1]):
    quad(*[point(P[k],(.015,.07)) for k in (b,a,a+N,b+N)])

# Braided tie, gilt beads and silk tassel at the outer temple
def lathe(rows):
    for j,(x,y,z,r,u) in enumerate(rows):
        for i in range(17):
            q=i*np.pi/8
            k=point((x+r*np.cos(q),y,z+r*np.sin(q)),(.015,u))
            if j and i:quad(k-18,k-17,k,k-1)
lathe([(.44,-.04,.02,.009,.12),(.45,-.11,.02,.028,.12),(.46,-.18,.01,.016,.12),
       (.46,-.19,.01,.016,.07),(.46,-.24,.01,.059,.07),(.46,-.28,.01,.045,.07),
       (.46,-.30,.01,.024,.07),(.46,-.31,.01,.025,.12),(.46,-.36,.01,.044,.12),
       (.46,-.37,.01,.046,.07),(.46,-.39,.01,.046,.07),(.46,-.40,.01,.046,.12),
       (.46,-.74,.01,.074,.12),(.46,-.75,.01,.001,.12)])

def write(female):
    # Use the vanilla armour declaration and skeleton binding only.
    suffix='_F' if female else ''
    b=(root/f'data/items/armour/meshes/ash_goggles{suffix}.mesh').read_bytes()
    a,u,p,g,e,v=read(b)
    xyz=np.array(P)
    x,y,z=xyz.T.copy()
    x,y=x*.975+y*.22,y*.975-x*.22
    xyz[:]=np.c_[1.04+.68*x+.733*z,18.16+y+(0 if female else .20),.99-.733*x+.68*z]
    tri=np.array(F,dtype='<u2')
    norm=np.zeros_like(xyz)
    A,B,C=xyz[tri].transpose(1,0,2)
    for ids in tri.T:np.add.at(norm,ids,np.cross(B-A,C-A))
    def unit(v):return v/np.linalg.norm(v,axis=1)[:,None]
    norm=unit(norm)
    bit=unit(np.cross(norm,[.68,0,-.733]))
    tan=np.cross(bit,norm)
    geo=s.pack('<I',len(P))+b[g+10:g+10+s.unpack_from('<I',b,g+12)[0]]
    tex=np.c_[UV,bit,tan]
    if v[1].shape[1]==9:tex=np.c_[tex,-np.ones(len(P))]
    for idx,array in enumerate((np.c_[xyz,norm],tex)):
        assert np.isfinite(array).all() and array.shape[1]==v[idx].shape[1]
        geo+=chunk(0x5200,s.pack('<HH',idx,4*array.shape[1])+chunk(0x5210,array.astype('<f4').tobytes()))
    weights=b[e:e+8]+b''.join(chunk(0x4100,s.pack('<IHf',i,21,1.)) for i in range(len(P)))
    sub=chunk(0x4000,b[u+6:p]+s.pack('<?I?',False,tri.size,False)+tri.tobytes()+chunk(0x5000,geo)+weights)
    bounds=chunk(0x9000,s.pack('<7f',*xyz.min(0),*xyz.max(0),np.linalg.norm(xyz,axis=1).max()))
    result=b[:a]+chunk(0x3000,b[a+6:u]+sub+bounds+b[-23:])
    assert len(read(result)[-1][0])==len(P)
    (out/f'KitsuneMask{suffix}.mesh').write_bytes(result)

if __name__=='__main__':
    write(True);write(False)
    # Hand-painted lacquer motifs in the shell's planar UV coordinates
    j,i=np.indices((1024,1024),dtype='f')
    x=abs(i/1024-.5)/.79;y=(.52-j/1024)/.68
    red=(166,39,25); black=(41,27,24); gold=(215,159,67)
    canvas=Image.new('RGB',(1024,1024),(231,218,186))
    draw=ImageDraw.Draw(canvas)
    def motif(color,*pts):
        for sign in (1,-1):
            draw.polygon([((.5+sign*.79*a)*1024,(.52-.68*b)*1024) for a,b in pts],fill=color)
    motif(red,(.19,.25),(.48,.74),(.51,.19),(.39,.30))
    motif(gold,(.27,.31),(.41,.59),(.43,.28),(.38,.38))
    motif(red,(.105,-.04),(.17,.06),(.33,.084),(.45,.17),(.36,.025),(.23,-.04))
    motif(black,(.09,-.075),(.163,.013),(.305,.031),(.427,.101),(.34,-.017),(.23,-.075))
    motif(gold,(.15,-.048),(.235,-.01),(.335,.004),(.225,-.041))
    motif(red,(.19,-.139),(.35,-.096),(.53,.045),(.47,-.09),(.32,-.153))
    motif(red,(.20,-.19),(.34,-.174),(.46,-.137),(.34,-.234))
    motif(red,(0,.065),(.075,.184),(0,.302))
    motif(gold,(0,.122),(.037,.18),(0,.244))
    motif(red,(.076,.128),(.165,.158),(.237,.234),(.13,.204))
    motif(black,(0,-.39),(.084,-.328),(.069,-.307),(0,-.303))
    motif(black,(0,-.442),(.091,-.425),(.17,-.368),(.10,-.446),(0,-.466))
    motif(red,(0,-.506),(.055,-.48),(0,-.57))
    for Y,c in [(0,black),(54,gold),(99,red)]:draw.rectangle((0,Y,52,Y+44),fill=c)
    rng=np.random.default_rng(91)
    rgb=np.asarray(canvas)+rng.normal(0,5,(*x.shape,1))+3*np.sin(150*y[:,:,None]+np.sin(34*x[:,:,None]))
    save(Image.fromarray(rgb.clip(0,255).astype('uint8')).convert('RGBA'),'KitsuneMask_D.dds')
    save(Image.new('RGBA',(1024,1024),(128,128,255,255)),'KitsuneMask_N.dds')
