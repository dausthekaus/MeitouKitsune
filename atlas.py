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
if __name__=='__main__':
    d,n=(Image.new('RGBA',(1024,1024)) for _ in range(2))
    y,x=np.indices((256,256))
    for i,color in enumerate(['615347','95816a','332f2e','763322','937043','c5ae85','57847d','dd9245','51483e','404842','582f24','241f1d','745038','928778','65604e','9e492c']):
        pos=(i%4*256,i//4*256)
        grain=noise(256)*6+noise(65)*5+noise(14)*6+noise(5)*7
        wear=np.clip((18-np.minimum.reduce([x,y,255-x,255-y]))/12+noise(90)*.35,0,1)
        light=i in (6,7)
        # Vertical wash, salt bloom and pits in the cast metal.
        streak=np.asarray(Image.fromarray(rng.normal(size=(9,123)).astype('f')).resize((256,256)))
        pits=np.maximum(0,noise(170)-1.25)
        grain+=streak*8-pits*45+noise(24)*6
        tone=grain*(.45 if light else 1)+wear*15
        rgb=np.array(list(bytes.fromhex(color)))+tone[:,:,None]
        if i in (3,4,8,9,10,15):
            bare=np.clip((noise(55)+noise(10)+wear*2-1.55)*1.7,0,1)[:,:,None]
            rgb=rgb*(1-bare)+bare*([102,87,66]+tone[:,:,None])
        # Match the local wall sandstone palette, with independent strata and erosion.
        if i in (0,1,13):
            source=Path.home()/'.local/share/Steam/steamapps/common/Kenshi/data/buildings/materials/wall_sandstone.dds'
            with Image.open(source) as wall:
                stone=np.asarray(wall.convert('RGB')).mean((0,1))
            strata=noise(12)*5+noise(37)*3+y+np.sin(x/57)*6
            beds=np.interp(strata%47,[0,2,5,36,45,47],[-17,-11,3,0,-8,-17])
            grain=grain*.68+beds+noise(6)*8-pits*9
            rgb=stone*{0:.73,1:.86,13:.81}[i]+(grain+wear*6)[:,:,None]
        else:
            rgb*=.84
        img=Image.fromarray(rgb.clip(0,255).astype('uint8'))
        img.putalpha(0 if i in (0,1,13) else 9)
        d.paste(img,pos)
        a,b=np.gradient(grain*(.79 if i in (0,1,13) else .36))
        normal=np.stack([128-b,128+a,254-a*a/255-b*b/255,np.zeros_like(a)],2)
        n.paste(Image.fromarray(normal.clip(0,255).astype('uint8')),pos)
    save(d,'Inari_D.dds')
    save(n,'Inari_N.dds')
