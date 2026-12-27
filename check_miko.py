"""Check the actual BC3 data consumed by Meitou, including the distant mip levels."""
import struct
from PIL import Image

def check_coverage(folder):
    path=folder/'Miko_N.dds'
    data=path.read_bytes()
    height,width=struct.unpack_from('<II',data,12)
    levels=struct.unpack_from('<I',data,28)[0]
    if data[84:88]!=b'DXT5' or (height,width,levels)!=(1024,1024,11):
        raise ValueError(f'{path}: unexpected DDS layout')
    offset=128
    for level in range(levels):
        end=offset+((width+3)//4)*((height+3)//4)*16
        image=Image.frombytes('RGBA',(width,height),data[offset:end],'bcn',3)
        # Worn apparel clips at normal alpha < 0.6. Both robes are fully opaque.
        lo,hi=image.getchannel('A').getextrema()
        if lo!=255:
            raise ValueError(f'{path}: mip {level} has coverage {lo}..{hi}, expected 255')
        offset=end
        width,height=max(1,width//2),max(1,height//2)
    if offset!=len(data):
        raise ValueError(f'{path}: unexpected mip chain size')
    print(f'{path}: all {levels} mip levels opaque')

if __name__=='__main__':
    from pathlib import Path
    check_coverage(Path(__file__).resolve().parent/'mod/Meitou Kitsune')
