"""Weathered stone, alloys, lacquer and light panels for the Inari shrine."""
from pathlib import Path
import io, struct
import numpy as np
from PIL import Image
out=Path(__file__).resolve().parent/'mod/Meitou Kitsune'
rng=np.random.default_rng(118)
def noise(n):
    return np.asarray(Image.fromarray(rng.normal(size=(n,n)).astype('f')).resize((256,256),Image.Resampling.BICUBIC))
def save(tex,name):
    data=bytearray()
    for level in range(11):
        stream=io.BytesIO()
        tex.resize((1024>>level,)*2).save(stream,format='DDS',pixel_format='DXT5')
        data.extend(stream.getvalue()[128 if level else 0:])
    assert data[84:88]==b'DXT5'
    struct.pack_into('<I',data,8,struct.unpack_from('<I',data,8)[0]|0x20000)
    struct.pack_into('<I',data,28,11)
    struct.pack_into('<I',data,108,0x401008)
    (out/name).write_bytes(data)
d,n=(Image.new('RGBA',(1024,1024)) for _ in range(2))
y,x=np.indices((256,256))
for i,color in enumerate(['696560','aba28c','252634','ac321d','bd863a','eee1bf','42ecff','ffb745','414447','285056','76221b','201f22','816044','bec3b9','5d7477','de5a29']):
    pos=(i%4*256,i//4*256)
    grain=noise(256)*6+noise(65)*5+noise(14)*6+noise(5)*7
    wear=np.clip((18-np.minimum.reduce([x,y,255-x,255-y]))/12+noise(90)*.35,0,1)
    light=i in (6,7)
    tone=grain*(.2 if light else 1)+wear*29
    rgb=np.array(list(bytes.fromhex(color)))+tone[:,:,None]
    img=Image.fromarray(rgb.clip(0,255).astype('uint8'))
    img.putalpha(24 if i in (0,1,5,6,7) else 106)
    d.paste(img,pos)
    a,b=np.gradient(grain*(1.7 if i<2 else .4))
    normal=np.stack([128-b,128+a,254-a*a/255-b*b/255,np.full_like(a,240 if light else 0)],2)
    n.paste(Image.fromarray(normal.clip(0,255).astype('uint8')),pos)
save(d,'Inari_D.dds')
save(n,'Inari_N.dds')
